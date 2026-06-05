namespace ConstruBudget.Domain.Exceptions;

/// <summary>
/// Excepción para recursos no encontrados.
/// El middleware global la traduce a HTTP 404 (Not Found).
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    /// <summary>Helper: "{entity} con id {id} no encontrado/a."</summary>
    public NotFoundException(string entity, object id)
        : base($"{entity} con id {id} no encontrado/a.") { }
}
