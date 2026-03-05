using Microsoft.AspNetCore.Mvc;
using MindVault.Application.DTOs;
using MindVault.Application.Services;

namespace MindVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MemoriesController : ControllerBase
{
    private readonly IMemoryService _memoryService;

    // Dependency Injection: Bize servisi getir
    public MemoriesController(IMemoryService memoryService)
    {
        _memoryService = memoryService;
    }

    // POST api/memories
    // Yeni hafıza ekler
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMemoryDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Content))
            return BadRequest("İçerik boş olamaz.");

        var id = await _memoryService.SaveMemoryAsync(input);

        // 201 Created döner ve oluşturulan ID'yi verir
        return CreatedAtAction(nameof(Create), new { id }, id);
    }

    // POST api/memories/search
    // Arama yapar (Post tercih ediyoruz çünkü query text uzun olabilir)
    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] SearchQueryDto query)
    {
        var results = await _memoryService.SearchAsync(query);
        return Ok(results);
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskQueryDto query)
    {
        if (string.IsNullOrWhiteSpace(query.Question))
            return BadRequest("Soru boş olamaz.");

        var answer = await _memoryService.AskQuestionAsync(query);

        return Ok(new { Answer = answer });
    }
}