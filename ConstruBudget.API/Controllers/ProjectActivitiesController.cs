using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectActivitiesController : ControllerBase
{
    private readonly IProjectActivityService _projectActivityService;
    private readonly IMapper _mapper;

    public ProjectActivitiesController(
        IProjectActivityService projectActivityService,
        IMapper mapper)
    {
        _projectActivityService = projectActivityService;
        _mapper = mapper;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectActivityResponse>> GetById(int id)
    {
        var pa = await _projectActivityService.GetByIdAsync(id);
        return Ok(_mapper.Map<ProjectActivityResponse>(pa));
    }

    /// <summary>Agrega una actividad (cantidad de obra) a un proyecto.</summary>
    [HttpPost]
    public async Task<ActionResult<ProjectActivityResponse>> Create(CreateProjectActivityRequest request)
    {
        var created = await _projectActivityService.AddAsync(_mapper.Map<ProjectActivity>(request));
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            _mapper.Map<ProjectActivityResponse>(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectActivityResponse>> Update(int id, UpdateProjectActivityRequest request)
    {
        var pa = await _projectActivityService.UpdateAsync(id, _mapper.Map<ProjectActivity>(request));
        return Ok(_mapper.Map<ProjectActivityResponse>(pa));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _projectActivityService.DeleteAsync(id);
        return NoContent();
    }
}
