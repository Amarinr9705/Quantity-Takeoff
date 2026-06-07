namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Base de auditoría para entidades de negocio: marca de creación y de última
/// modificación. El estampado es automático en AppDbContext.SaveChanges; las
/// entidades solo declaran que son auditables heredando de esta clase.
/// </summary>
public abstract class AuditBase
{
    /// <summary>Fecha de creación (UTC). Se estampa una sola vez al insertar.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Fecha de última modificación (UTC). Null si nunca se modificó.</summary>
    public DateTime? UpdatedAt { get; set; }
}
