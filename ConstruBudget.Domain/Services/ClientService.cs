using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Reglas de negocio de clientes.
/// </summary>
public class ClientService : IClientService
{
    private readonly IGenericRepository<Client> _repository;

    public ClientService(IGenericRepository<Client> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Client>> GetAllAsync()
    {
        var clients = await _repository.GetAllAsync();
        return clients.OrderBy(c => c.Name).ToList();
    }

    public async Task<Client> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);

    public async Task<Client> CreateAsync(Client client)
    {
        await _repository.AddAsync(client);
        await _repository.SaveChangesAsync();
        return client;
    }

    public async Task<Client> UpdateAsync(int id, Client client)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);

        existing.Name = client.Name;
        existing.Phone = client.Phone;
        existing.Email = client.Email;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);

        _repository.Delete(existing);
        await _repository.SaveChangesAsync();
    }
}
