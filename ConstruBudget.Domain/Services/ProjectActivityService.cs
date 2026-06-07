using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de las cantidades de obra (ProjectActivity) dentro de un
/// proyecto. Devuelve las entidades con su actividad y capítulo cargados.
/// </summary>
public class ProjectActivityService : IProjectActivityService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<Activity> _activityRepository;
    private readonly IGenericRepository<ProjectActivity> _repository;

    public ProjectActivityService(
        IProjectRepository projectRepository,
        IGenericRepository<Activity> activityRepository,
        IGenericRepository<ProjectActivity> repository)
    {
        _projectRepository = projectRepository;
        _activityRepository = activityRepository;
        _repository = repository;
    }

    public async Task<ProjectActivity> GetByIdAsync(int id)
        => await _projectRepository.GetProjectActivityAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);

    public async Task<ProjectActivity> AddAsync(ProjectActivity projectActivity)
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

        await _repository.AddAsync(projectActivity);
        await _repository.SaveChangesAsync();

        // Recarga con actividad + capítulo para devolver los nombres.
        return await _projectRepository.GetProjectActivityAsync(projectActivity.Id)
            ?? projectActivity;
    }

    public async Task<ProjectActivity> UpdateAsync(int id, ProjectActivity changes)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);

        existing.Quantity = changes.Quantity;
        existing.Notes = changes.Notes;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();

        return await _projectRepository.GetProjectActivityAsync(id) ?? existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cantidad de obra", id);

        _repository.Delete(existing);
        await _repository.SaveChangesAsync();
    }
}
