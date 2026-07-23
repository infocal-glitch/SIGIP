using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

/// <summary>Registro inmutable de auditoría de todo el sistema (quién hizo qué y cuándo).</summary>
public class BitacoraEvento : AuditableEntity
{
    public string Usuario { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;       // Crear, Editar, Eliminar, Trasladar, etc.
    public string Entidad { get; set; } = string.Empty;      // "Bien", "Institucion", etc.
    public Guid? EntidadId { get; set; }
    public string? DetalleAnterior { get; set; }              // JSON snapshot
    public string? DetalleNuevo { get; set; }                 // JSON snapshot
    public string? DireccionIp { get; set; }
}
