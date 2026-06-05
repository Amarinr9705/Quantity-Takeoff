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
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<Client> _clientRepository;
    private readonly IProjectService _projectService;
    private readonly IBudgetService _budgetService;
    private readonly IMapper _mapper;

    public ProjectsController(
        IProjectRepository projectRepository,
        IGenericRepository<Client> clientRepository,
        IProjectService projectService,
        IBudgetService budgetService,
        IMapper mapper)
    {
        _projectRepository = projectRepository;
        _clientRepository = clientRepository;
        _projectService = projectService;
        _budgetService = budgetService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAll()
    {
        var projects = await _projectRepository.GetAllWithClientAsync();
        return Ok(_mapper.Map<IEnumerable<ProjectResponse>>(projects));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> GetById(int id)
    {
        var project = await _projectRepository.GetProjectDetailAsync(id)
            ?? throw new NotFoundException("Proyecto", id);
        return Ok(_mapper.Map<ProjectResponse>(project));
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(CreateProjectRequest request)
    {
        var project = _mapper.Map<Project>(request);
        var created = await _projectService.CreateProjectAsync(project);

        var detail = await _projectRepository.GetProjectDetailAsync(created.Id);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            _mapper.Map<ProjectResponse>(detail));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> Update(int id, UpdateProjectRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

        // Regla: si cambia el cliente, debe existir.
        _ = await _clientRepository.GetByIdAsync(request.ClientId)
            ?? throw new NotFoundException("Cliente", request.ClientId);

        _mapper.Map(request, project);
        _projectRepository.Update(project);
        await _projectRepository.SaveChangesAsync();

        var detail = await _projectRepository.GetProjectDetailAsync(id);
        return Ok(_mapper.Map<ProjectResponse>(detail));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

        _projectRepository.Delete(project);
        await _projectRepository.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Lista las cantidades de obra (ProjectActivity) de un proyecto.</summary>
    [HttpGet("{id:int}/activities")]
    public async Task<ActionResult<IEnumerable<ProjectActivityResponse>>> GetActivities(int id)
    {
        _ = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

        var activities = await _projectRepository.GetProjectActivitiesAsync(id);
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
