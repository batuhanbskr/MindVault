using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings; // Semantic Kernel burada devreye giriyor
using MindVault.Application.DTOs;
using MindVault.Domain.Entities;
using MindVault.Domain.Enums;
using MindVault.Domain.Interfaces;
using System.Text;

namespace MindVault.Application.Services;

public class MemoryService : IMemoryService
{
    private readonly IMemoryRepository _repository;
    private readonly ITextEmbeddingGenerationService _embeddingService;
    private readonly IChatCompletionService _chatService;

    // Constructor Injection: İhtiyacımız olan aletleri istiyoruz
    public MemoryService(IMemoryRepository repository, ITextEmbeddingGenerationService embeddingService, IChatCompletionService chatService)
    {
        _repository = repository;
        _embeddingService = embeddingService;
        _chatService = chatService;
    }

    public async Task<Guid> SaveMemoryAsync(CreateMemoryDto input)
    {
        // 1. ADIM: Metni Yapay Zekaya gönder ve Vektörünü (Sayısal Karşılığını) al
        // Semantic Kernel bu işi bizim için yapıyor (Ollama veya OpenAI fark etmez)
        var embedding = await _embeddingService.GenerateEmbeddingAsync(input.Content);

        // 2. ADIM: Entity oluştur (Domain Nesnesi)
        var memoryItem = new MemoryItem(input.Content, MemorySourceType.ManualInput, input.ReferenceUrl);

        // Vektörü entity'e ekle (Float dizisini gönderiyoruz, Entity içinde Vector'e dönüşüyor)
        memoryItem.SetEmbedding(embedding.ToArray());

        // 3. ADIM: Veritabanına kaydet
        await _repository.AddAsync(memoryItem);

        return memoryItem.Id;
    }

    public async Task<List<MemoryResultDto>> SearchAsync(SearchQueryDto query)
    {
        // 1. ADIM: Soruyu da vektöre çevirmemiz lazım ki karşılaştırma yapabilelim
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(query.Text);

        // 2. ADIM: Veritabanında matematiksel arama yap (Vektör vs Vektör)
        var results = await _repository.SearchAsync(queryEmbedding.ToArray(), query.MinRelevance);

        // 3. ADIM: Sonuçları DTO'ya çevirip kullanıcıya dön
        return results.Select(r => new MemoryResultDto(
            r.Item.Id,
            r.Item.Content,
            r.Similarity,
            r.Item.ReferenceUrl
        )).ToList();
    }

    public async Task<string> AskQuestionAsync(AskQueryDto query)
    {
        // 1. Önce veritabanında sorulan soruya en yakın notları bul (Eşiği düşük tuttuk ki bir şeyler bulabilsin)
        var searchResults = await SearchAsync(new SearchQueryDto(query.Question, 0.3));

        // 2. Bulunan notları tek bir metin haline getir (Context oluşturma)
        var contextBuilder = new StringBuilder();
        foreach (var result in searchResults)
        {
            contextBuilder.AppendLine($"- {result.Content}");
        }

        var contextText = contextBuilder.ToString();

        // 3. Yapay Zekaya vereceğimiz emri (Prompt) hazırlıyoruz
        var prompt = $@"Sen zeki ve yardımcı bir kişisel asistansın.
            Aşağıda verilen 'Hafıza' bilgilerini kullanarak kullanıcının sorusuna net ve Türkçe cevap ver.
            Eğer hafızada sorunun cevabı yoksa, 'Üzgünüm, notlarım arasında bu konuyla ilgili bir bilgi bulamadım' de. Kendi kendine bilgi uydurma.

            Hafıza:
            {contextText}

         Soru: {query.Question}";

        var response = await _chatService.GetChatMessageContentAsync(prompt);

        return response.Content ?? "Cevap üretilemedi.";
    }
}