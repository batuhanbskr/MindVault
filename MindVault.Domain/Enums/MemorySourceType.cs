namespace MindVault.Domain.Enums;

public enum MemorySourceType
{
    ManualInput = 0, // Elle konsoldan/arayüzden girilen
    PdfDocument = 1, // Bir PDF dosyasından okunan
    WebPage = 2,     // Bir URL'den çekilen
    YoutubeVideo = 3 // Bir videonun transkripti
}