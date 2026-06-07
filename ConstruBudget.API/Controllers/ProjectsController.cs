using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IBudgetService _budgetService;
    private readonly IMapper _mapper;

    public ProjectsController(
        IProjectService projectService,
        IBudgetService budgetService,
        IMapper mapper)
    {
        _projectService = projectService;
        _budgetService = budgetService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAll()
    {
        var projects = await _projectService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ProjectResponse>>(projects));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);
        return Ok(_mapper.Map<ProjectResponse>(project));
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(CreateProjectRequest request)
    {
        var project = await _projectService.CreateProjectAsync(_mapper.Map<Project>(request));
        return CreatedAtAction(nameof(GetById), new { id = project.Id },
            _mapper.Map<ProjectResponse>(project));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> Update(int id, UpdateProjectRequest request)
    {
        var project = await _projectService.UpdateAsync(id, _mapper.Map<Project>(request));
        return Ok(_mapper.Map<ProjectResponse>(project));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _projectService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Lista las cantidades de obra (ProjectActivity) de un proyecto.</summary>
    [HttpGet("{id:int}/activities")]
    public async Task<ActionResult<IEnumerable<ProjectActivityResponse>>> GetActivities(int id)
    {
        var activities = await _projectService.GetActivitiesAsync(id);
        return Ok(_mapper.Map<IEnumerable<ProjectActivityResponse>>(activities));
    }

    /// <summary>Genera y guarda el presupuesto del proyecto; devuelve el desglose.</summary>
    [HttpPost("{id:int}/budget")]
    public async Task<ActionResult<BudgetResultDto>> GenerateBudget(int id)
    {
        var result = await _budgetService.GenerateBudgetAsync(id);
        return Ok(_mapper.Map<BudgetResultDto>(result));
    }

    /// <summary>Devuelve el último presupuesto recalculado del proyecto.</summary>
    [HttpGet("{id:int}/budget")]
    public async Task<ActionResult<BudgetResultDto>> GetBudget(int id)
    {
        var result = await _budgetService.GetLatestBudgetAsync(id);
        return Ok(_mapper.Map<BudgetResultDto>(result));
    }
}
