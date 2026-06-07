using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Enums;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de proyectos (Capa 2 de validación). Las consultas
/// devuelven el proyecto con su detalle cargado para la respuesta.
/// </summary>
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<Client> _clientRepository;

    public ProjectService(
        IProjectRepository projectRepository,
        IGenericRepository<Client> clientRepository)
    {
        _projectRepository = projectRepository;
        _clientRepository = clientRepository;
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync()
        => await _projectRepository.GetAllWithClientAsync();

    public async Task<Project> GetByIdAsync(int id)
        => await _projectRepository.GetProjectDetailAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

    public async Task<Project> CreateProjectAsync(Project project)
    {
        // Regla: el cliente debe existir.
        _ = await _clientRepository.GetByIdAsync(project.ClientId)
            ?? throw new NotFoundException("Cliente", project.ClientId);

        // Regla: un proyecto no puede nacer completado; inicia en Draft o Active.
        if (project.Status == ProjectStatus.Completed)
            throw new DomainException(
                "Un proyecto no puede crearse en estado 'Completed'. Debe iniciar en 'Draft' o 'Active'.");

        // CreatedAt lo estampa AppDbContext automáticamente (auditoría centralizada).
        await _projectRepository.AddAsync(project);
        await _projectRepository.SaveChangesAsync();

        // Recarga con el detalle (cliente + cantidades de obra) para la respuesta.
        return await _projectRepository.GetProjectDetailAsync(project.Id) ?? project;
    }

    public async Task<Project> UpdateAsync(int id, Project project)
    {
        var existing = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

        // Regla: si cambia el cliente, debe existir.
        _ = await _clientRepository.GetByIdAsync(project.ClientId)
            ?? throw new NotFoundException("Cliente", project.ClientId);

        // Regla: el cambio de estado debe respetar el ciclo de vida del proyecto.
        ValidateStatusTransition(existing.Status, project.Status);

        existing.Name = project.Name;
        existing.Address = project.Address;
        existing.Status = project.Status;
        existing.ClientId = project.ClientId;

        _projectRepository.Update(existing);
        await _projectRepository.SaveChangesAsync();

        return await _projectRepository.GetProjectDetailAsync(id) ?? existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Proyecto", id);

        _projectRepository.Delete(existing);
        await _projectRepository.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ProjectActivity>> GetActivitiesAsync(int projectId)
    {
        _ = await _projectRepository.GetByIdAsync(projectId)
            ?? throw new NotFoundException("Proyecto", projectId);

        return await _projectRepository.GetProjectActivitiesAsync(projectId);
    }

    // Máquina de estados del proyecto. Transiciones válidas:
    // Draft → Active, Active → Completed, Completed → Active (corrección de errores).
    private static readonly IReadOnlyDictionary<ProjectStatus, ProjectStatus[]> AllowedTransitions =
        new Dictionary<ProjectStatus, ProjectStatus[]>
        {
            [ProjectStatus.Draft] = new[] { ProjectStatus.Active },
            [ProjectStatus.Active] = new[] { ProjectStatus.Completed },
            [ProjectStatus.Completed] = new[] { ProjectStatus.Active },
        };

    private static void ValidateStatusTransition(ProjectStatus current, ProjectStatus target)
    {
        if (current == target) return; // sin cambio de estado: permitido

        if (!AllowedTransitions[current].Contains(target))
            throw new DomainException(
                $"Transición de estado inválida: no se puede pasar de '{current}' a '{target}'.");
    }
}
