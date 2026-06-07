using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de clientes. Trabaja con entidades de dominio;
/// la capa API mapea desde/hacia DTOs.
/// </summary>
public interface IClientService
{
    /// <summary>Lista los clientes ordenados por nombre.</summary>
    Task<IReadOnlyList<Client>> GetAllAsync();

    /// <summary>Trae un cliente por id. Lanza NotFoundException si no existe.</summary>
    Task<Client> GetByIdAsync(int id);

    Task<Client> CreateAsync(Client client);

    /// <summary>Actualiza un cliente. Lanza NotFoundException si no existe.</summary>
    Task<Client> UpdateAsync(int id, Client client);

    /// <summary>Elimina un cliente. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);
}
