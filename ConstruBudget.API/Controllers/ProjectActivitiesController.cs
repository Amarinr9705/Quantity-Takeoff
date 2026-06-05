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
public class ProjectActivitiesController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<ProjectActivity> _repository;
    private readonly IMapper _mapper;

    public ProjectActivitiesController(
        IProjectService projectService,
        IProjectRepository projectRepository,
        IGenericRepository<ProjectActivity> repository,
        IMapper mapper)
    {
        _projectService = projectService;
        _projectRepository = projectRepository;
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectActivityResponse>> GetById(int id)
    {
        var pa = await _projectRepository.GetProjectActivityAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);
        return Ok(_mapper.Map<ProjectActivityResponse>(pa));
    }

    /// <summary>Agrega una actividad (cantidad de obra) a un proyecto.</summary>
    [HttpPost]
    public async Task<ActionResult<ProjectActivityResponse>> Create(CreateProjectActivityRequest request)
    {
        var entity = _mapper.Map<ProjectActivity>(request);
        var created = await _projectService.AddActivityAsync(entity);

        // Recarga con actividad + capítulo para devolver los nombres.
        var detail = await _projectRepository.GetProjectActivityAsync(created.Id);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            _mapper.Map<ProjectActivityResponse>(detail));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectActivityResponse>> Update(int id, UpdateProjectActivityRequest request)
    {
        var pa = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);

        pa.Quantity = request.Quantity;
        pa.Notes = request.Notes;
        _repository.Update(pa);
        await _repository.SaveChangesAsync();

        var detail = await _projectRepository.GetProjectActivityAsync(id);
        return Ok(_mapper.Map<ProjectActivityResponse>(detail));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pa = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);

        _repository.Delete(pa);
        await _repository.SaveChangesAsync();
        return NoContent();
    }
}
