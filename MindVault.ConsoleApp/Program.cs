using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Npgsql;
using Pgvector;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// --- 1. AYARLAR ---
var builder = Kernel.CreateBuilder();

// HttpClient ile Ollama Bağlantısı
var ollamaClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11434/v1/"),
    Timeout = TimeSpan.FromMinutes(5)
};

builder.AddOpenAITextEmbeddingGeneration(
    modelId: "nomic-embed-text",
    apiKey: "ignore",
    httpClient: ollamaClient);

var kernel = builder.Build();
var embeddingGenerator = kernel.GetRequiredService<ITextEmbeddingGenerationService>();

// Veritabanı Bağlantısı (Port 5433)
string connectionString = "Host=localhost;Port=5433;Database=MindVaultDb;Username=admin;Password=password123";
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.UseVector(); // Vektör desteğini aç
var dataSource = dataSourceBuilder.Build();

Console.WriteLine("🧠 MindVault: Hafıza & Arama Sistemi");
Console.WriteLine("-----------------------------------");

while (true)
{
    Console.WriteLine("\nSeçim yap:");
    Console.WriteLine("1. Yeni Hafıza Ekle");
    Console.WriteLine("2. Arama Yap (Semantic Search)");
    Console.Write("Seçim (1/2): ");
    var choice = Console.ReadLine();

    // ÇIKIŞ KONTROLÜ
    if (choice?.ToLower() == "exit") break;

    // --- GÜVENLİK BLOĞU BAŞLANGIÇ (TRY) ---
    try
    {
        if (choice == "1")
        {
            Console.Write("Hafızaya ne eklemek istersin?: ");
            var text = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(text)) continue;

            // A. Vektör Oluştur
            Console.Write("1. Vektör hesaplanıyor... ");
            var embedding = await embeddingGenerator.GenerateEmbeddingAsync(text);
            var vectorForDb = new Vector(embedding.ToArray());
            Console.WriteLine("✅");

            // B. Veritabanına Kaydet (GÜÇLENDİRİLMİŞ KISIM)
            Console.Write("2. Veritabanına yazılıyor... ");

            using var conn = dataSource.OpenConnection();
            using var cmd = new NpgsqlCommand("INSERT INTO Memories (Id, Content, Embedding) VALUES (@p1, @p2, @p3)", conn);

            // 1. ID (Guid)
            cmd.Parameters.Add(new NpgsqlParameter("p1", Guid.NewGuid()));

            // 2. İÇERİK (Elle Tip Tanımlama - Hatayı Önler)
            string safeText = text.Replace("\0", "").Trim(); // Görünmez karakterleri temizle
            var contentParam = new NpgsqlParameter("p2", NpgsqlTypes.NpgsqlDbType.Text)
            {
                Value = safeText
            };
            cmd.Parameters.Add(contentParam);

            // 3. VEKTÖR (Elle Tip Tanımlama)
            var vectorParam = new NpgsqlParameter("p3", vectorForDb);
            cmd.Parameters.Add(vectorParam);

            await cmd.ExecuteNonQueryAsync();
            Console.WriteLine("✅ BAŞARIYLA KAYDEDİLDİ!");
        }
        else if (choice == "2")
        {
            Console.Write("Ne arıyorsun?: ");
            var query = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(query)) continue;

            // Arama sorusunun vektörünü çıkar
            Console.Write("Soru analiz ediliyor... ");
            var queryEmbedding = await embeddingGenerator.GenerateEmbeddingAsync(query);
            var queryVector = new Vector(queryEmbedding.ToArray());

            using var conn = dataSource.OpenConnection();

            // SİHİRLİ SQL SORGUSU (En benzerini bul)
            string sql = "SELECT Content, 1 - (Embedding <=> @q) as Similarity FROM Memories ORDER BY Embedding <=> @q LIMIT 1";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.Add(new NpgsqlParameter("q", queryVector));

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                string content = reader.GetString(0);
                double score = reader.GetDouble(1);

                Console.WriteLine("\n🔍 EN YAKIN SONUÇ BULUNDU:");
                Console.WriteLine($"📝 İçerik: {content}");
                Console.WriteLine($"📊 Benzerlik Skoru: %{score * 100:F2}");
            }
            else
            {
                Console.WriteLine("❌ Hiçbir şey bulunamadı.");
            }
        }
    }
    // --- HATA YAKALAMA BLOĞU (CATCH) ---
    catch (Exception ex)
    {
        Console.WriteLine($"\n💣 BİR HATA OLUŞTU:");
        Console.WriteLine($"Hata Mesajı: {ex.Message}");

        // Eğer veritabanı ile ilgili detay varsa göster
        if (ex.InnerException != null)
        {
            Console.WriteLine($"Detay: {ex.InnerException.Message}");
        }
        Console.WriteLine("Lütfen tekrar dene...");
    }
}