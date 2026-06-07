using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChaptersController : ControllerBase
{
    private readonly IChapterService _chapterService;
    private readonly IMapper _mapper;

    public ChaptersController(IChapterService chapterService, IMapper mapper)
    {
        _chapterService = chapterService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChapterResponse>>> GetAll()
    {
        var chapters = await _chapterService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ChapterResponse>>(chapters));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChapterResponse>> GetById(int id)
    {
        var chapter = await _chapterService.GetByIdAsync(id);
        return Ok(_mapper.Map<ChapterResponse>(chapter));
    }

    [HttpPost]
    public async Task<ActionResult<ChapterResponse>> Create(CreateChapterRequest request)
    {
        var chapter = await _chapterService.CreateAsync(_mapper.Map<Chapter>(request));
        var response = _mapper.Map<ChapterResponse>(chapter);
        return CreatedAtAction(nameof(GetById), new { id = chapter.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ChapterResponse>> Update(int id, UpdateChapterRequest request)
    {
        var chapter = await _chapterService.UpdateAsync(id, _mapper.Map<Chapter>(request));
        return Ok(_mapper.Map<ChapterResponse>(chapter));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _chapterService.DeleteAsync(id);
        return NoContent();
    }
}
