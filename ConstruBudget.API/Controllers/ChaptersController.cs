using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChaptersController : ControllerBase
{
    private readonly IGenericRepository<Chapter> _repository;
    private readonly IMapper _mapper;

    public ChaptersController(IGenericRepository<Chapter> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChapterResponse>>> GetAll()
    {
        var chapters = await _repository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ChapterResponse>>(
            chapters.OrderBy(c => c.Order)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChapterResponse>> GetById(int id)
    {
        var chapter = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);
        return Ok(_mapper.Map<ChapterResponse>(chapter));
    }

    [HttpPost]
    public async Task<ActionResult<ChapterResponse>> Create(CreateChapterRequest request)
    {
        var chapter = _mapper.Map<Chapter>(request);
        await _repository.AddAsync(chapter);
        await _repository.SaveChangesAsync();

        var response = _mapper.Map<ChapterResponse>(chapter);
        return CreatedAtAction(nameof(GetById), new { id = chapter.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ChapterResponse>> Update(int id, UpdateChapterRequest request)
    {
        var chapter = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);

        _mapper.Map(request, chapter);
        _repository.Update(chapter);
        await _repository.SaveChangesAsync();

        return Ok(_mapper.Map<ChapterResponse>(chapter));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var chapter = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);

        _repository.Delete(chapter);
        await _repository.SaveChangesAsync();
        return NoContent();
    }
}
