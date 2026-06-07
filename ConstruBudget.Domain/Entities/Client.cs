namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Cliente dueño de uno o más proyectos.
/// </summary>
public class Client : AuditBase
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }

    // Navegación
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
