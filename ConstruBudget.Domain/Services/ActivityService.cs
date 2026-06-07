using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de actividades de construcción. Devuelve las actividades
/// con su capítulo cargado para que la API pueda exponer el nombre del capítulo.
/// </summary>
public class ActivityService : IActivityService
{
    private readonly IActivityRepository _activityRepository;
    private readonly IGenericRepository<Activity> _repository;

    public ActivityService(
        IActivityRepository activityRepository,
        IGenericRepository<Activity> repository)
    {
        _activityRepository = activityRepository;
        _repository = repository;
    }

    public async Task<IReadOnlyList<Activity>> GetAllAsync()
        => await _activityRepository.GetAllWithChapterAsync();

    public async Task<Activity> GetByIdAsync(int id)
        => await _activityRepository.GetWithChapterAsync(id)
            ?? throw new NotFoundException("Actividad", id);

    public async Task<Activity> CreateAsync(Activity activity)
    {
        await _repository.AddAsync(activity);
        await _repository.SaveChangesAsync();

        // Recarga con el capítulo para devolver su nombre.
        return await _activityRepository.GetWithChapterAsync(activity.Id) ?? activity;
    }

    public async Task<Activity> UpdateAsync(int id, Activity activity)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Actividad", id);

        existing.Name = activity.Name;
        existing.Unit = activity.Unit;
        existing.ChapterId = activity.ChapterId;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();

        return await _activityRepository.GetWithChapterAsync(existing.Id) ?? existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Actividad", id);

        _repository.Delete(existing);
        await _repository.SaveChangesAsync();
    }
}
