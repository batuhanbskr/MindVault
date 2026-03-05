#pragma warning disable SKEXP0010 // Semantic Kernel deneysel özellik uyarýsýný sustur
#pragma warning disable SKEXP0070 // Chat servisi için olasý uyarýyý sustur
#pragma warning disable CS0618  // "Bu metod eskidi" þeklindeki sarý uyarýlarý sustur

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using MindVault.Application;
using MindVault.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var kernelBuilder = Kernel.CreateBuilder();

var modelId = builder.Configuration["AI:ModelId"] ?? "nomic-embed-text";
var chatModelId = builder.Configuration["AI:ChatModelId"] ?? "qwen2.5";
var endpoint = builder.Configuration["AI:Endpoint"] ?? "http://localhost:11434/v1";

var httpClient = new HttpClient { BaseAddress = new Uri(endpoint), Timeout = TimeSpan.FromMinutes(5) };

kernelBuilder.AddOpenAITextEmbeddingGeneration(
    modelId: modelId,
    apiKey: "ignore",
    httpClient: httpClient
);

kernelBuilder.AddOpenAIChatCompletion(
    modelId: chatModelId,
    apiKey: "ignore",
    httpClient: httpClient
);

var kernel = kernelBuilder.Build();

builder.Services.AddSingleton<ITextEmbeddingGenerationService>(kernel.GetRequiredService<ITextEmbeddingGenerationService>());
builder.Services.AddSingleton<IChatCompletionService>(kernel.GetRequiredService<IChatCompletionService>());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();