using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de capítulos de obra.
/// </summary>
public class ChapterService : IChapterService
{
    private readonly IGenericRepository<Chapter> _repository;

    public ChapterService(IGenericRepository<Chapter> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Chapter>> GetAllAsync()
    {
        var chapters = await _repository.GetAllAsync();
        return chapters.OrderBy(c => c.Order).ToList();
    }

    public async Task<Chapter> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);

    public async Task<Chapter> CreateAsync(Chapter chapter)
    {
        await _repository.AddAsync(chapter);
        await _repository.SaveChangesAsync();
        return chapter;
    }

    public async Task<Chapter> UpdateAsync(int id, Chapter chapter)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);

        existing.Name = chapter.Name;
        existing.Order = chapter.Order;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Capítulo", id);

        _repository.Delete(existing);
        await _repository.SaveChangesAsync();
    }
}
