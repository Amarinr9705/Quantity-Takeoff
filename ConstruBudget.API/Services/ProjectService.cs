using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.API.Services;

/// <summary>
/// Reglas de negocio de proyectos y de sus cantidades de obra (Capa 2 de validación).
/// </summary>
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<Client> _clientRepository;
    private readonly IGenericRepository<Activity> _activityRepository;
    private readonly IGenericRepository<ProjectActivity> _projectActivityRepository;

    public ProjectService(
        IProjectRepository projectRepository,
        IGenericRepository<Client> clientRepository,
        IGenericRepository<Activity> activityRepository,
        IGenericRepository<ProjectActivity> projectActivityRepository)
    {
        _projectRepository = projectRepository;
        _clientRepository = clientRepository;
        _activityRepository = activityRepository;
        _projectActivityRepository = projectActivityRepository;
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        // Regla: el cliente debe existir.
        var client = await _clientRepository.GetByIdAsync(project.ClientId)
            ?? throw new NotFoundException("Cliente", project.ClientId);

        project.CreatedAt = DateTime.UtcNow;

        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveChangesAsync();

        return project;
    }

    public async Task<ProjectActivity> AddActivityAsync(ProjectActivity projectActivity)
    {
        // Regla: el proyecto debe existir.
        _ = await _projectRepository.GetByIdAsync(projectActivity.ProjectId)
            ?? throw new NotFoundException("Proyecto", projectActivity.ProjectId);

        // Regla: la actividad debe existir.
        _ = await _activityRepository.GetByIdAsync(projectActivity.ActivityId)
            ?? throw new NotFoundException("Actividad", projectActivity.ActivityId);

        // Regla: no agregar la misma actividad dos veces (complementa el índice único).
        if (await _projectRepository.ProjectActivityExistsAsync(
                projectActivity.ProjectId, projectActivity.ActivityId))
            throw new DomainException("La actividad ya está agregada a este proyecto.");

        await _projectActivityRepository.AddAsync(projectActivity);
        await _projectActivityRepository.SaveChangesAsync();

        return projectActivity;
    }
}
