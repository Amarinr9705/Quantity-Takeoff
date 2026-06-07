using ConstruBudget.Domain.Entities;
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
}
