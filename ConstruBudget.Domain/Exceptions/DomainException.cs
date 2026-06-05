namespace ConstruBudget.Domain.Exceptions;

/// <summary>
/// Excepción para violaciones de reglas de negocio del dominio.
/// El middleware global la traduce a HTTP 400 (Bad Request).
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
