namespace SIGIP.Domain.Common;

/// <summary>
/// Entidad base con auditoría automática. Todas las entidades del dominio heredan de aquí
/// para garantizar trazabilidad completa (requisito de Bitácora/Historial).
/// </summary>
public abstract class AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public string? CreadoPor { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public string? ModificadoPor { get; set; }
    public bool Activo { get; set; } = true;

    // Soft delete: nunca se borra información patrimonial físicamente
    public bool Eliminado { get; set; } = false;
    public DateTime? FechaEliminacion { get; set; }
    public string? EliminadoPor { get; set; }
}
