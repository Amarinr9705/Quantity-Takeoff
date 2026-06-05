using ConstruBudget.DataAccess.Context;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstruBudget.DataAccess.Repositories;

public class ActivityRepository : GenericRepository<Activity>, IActivityRepository
{
    public ActivityRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Activity>> GetAllWithChapterAsync()
    {
        return await Context.Activities
            .Include(a => a.Chapter)
            .AsNoTracking()
            .OrderBy(a => a.Chapter.Order)
            .ThenBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<Activity?> GetWithChapterAsync(int id)
    {
        return await Context.Activities
            .Include(a => a.Chapter)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }
}
