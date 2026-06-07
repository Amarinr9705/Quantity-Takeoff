using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de materiales.
/// </summary>
public class MaterialService : IMaterialService
{
    private readonly IGenericRepository<Material> _repository;

    public MaterialService(IGenericRepository<Material> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Material>> GetAllAsync()
    {
        var materials = await _repository.GetAllAsync();
        return materials.OrderBy(m => m.Name).ToList();
    }

    public async Task<Material> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

    public async Task<Material> CreateAsync(Material material)
    {
        await _repository.AddAsync(material);
        await _repository.SaveChangesAsync();
        return material;
    }

    public async Task<Material> UpdateAsync(int id, Material material)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        existing.Name = material.Name;
        existing.Unit = material.Unit;
        existing.Category = material.Category;
        existing.UnitPrice = material.UnitPrice;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();
        return existing;
    }

    public async Task<Material> UpdatePriceAsync(int id, decimal unitPrice)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        existing.UnitPrice = unitPrice;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        _repository.Delete(existing);
        await _repository.SaveChangesAsync();
    }
}
