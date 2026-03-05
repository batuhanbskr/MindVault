namespace MindVault.Application.DTOs;

public record CreateMemoryDto(string Content, string? ReferenceUrl = null);

public record SearchQueryDto(string Text, double MinRelevance = 0.7);

public record MemoryResultDto(Guid Id, string Content, double Similarity, string? ReferenceUrl);

public record AskQueryDto(string Question);