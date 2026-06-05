using ConstruBudget.DataAccess.Context;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstruBudget.DataAccess.Repositories;

/// <summary>
/// Repositorio específico de Project con las cargas profundas necesarias
/// para el cálculo del presupuesto.
/// </summary>
public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<Project?> GetProjectWithActivitiesAndMaterialsAsync(int projectId)
    {
        return await Context.Projects
            .Include(p => p.Client)
            .Include(p => p.ProjectActivities)
                .ThenInclude(pa => pa.Activity)
                    .ThenInclude(a => a.Chapter)
            .Include(p => p.ProjectActivities)
                .ThenInclude(pa => pa.Activity)
                    .ThenInclude(a => a.ActivityMaterials)
                        .ThenInclude(am => am.Material)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<Project?> GetProjectDetailAsync(int projectId)
    {
        return await Context.Projects
            .Include(p => p.Client)
            .Include(p => p.ProjectActivities)
                .ThenInclude(pa => pa.Activity)
                    .ThenInclude(a => a.Chapter)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<IReadOnlyList<Project>> GetAllWithClientAsync()
    {
        return await Context.Projects
            .Include(p => p.Client)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Budget?> GetLatestBudgetAsync(int projectId)
    {
        return await Context.Budgets
            .AsNoTracking()
            .Where(b => b.ProjectId == projectId)
            .OrderByDescending(b => b.GeneratedAt)
            .ThenByDescending(b => b.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<ProjectActivity>> GetProjectActivitiesAsync(int projectId)
    {
        return await Context.ProjectActivities
            .Include(pa => pa.Activity)
                .ThenInclude(a => a.Chapter)
            .AsNoTracking()
            .Where(pa => pa.ProjectId == projectId)
            .OrderBy(pa => pa.Activity.Chapter.Order)
            .ThenBy(pa => pa.Activity.Name)
            .ToListAsync();
    }

    public async Task<ProjectActivity?> GetProjectActivityAsync(int projectActivityId)
    {
        return await Context.ProjectActivities
            .Include(pa => pa.Activity)
                .ThenInclude(a => a.Chapter)
            .AsNoTracking()
            .FirstOrDefaultAsync(pa => pa.Id == projectActivityId);
    }

    public async Task<bool> ProjectActivityExistsAsync(int projectId, int activityId)
    {
        return await Context.ProjectActivities
            .AnyAsync(pa => pa.ProjectId == projectId && pa.ActivityId == activityId);
    }
}
