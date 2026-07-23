using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

/// <summary>Estado configurable del bien: Nuevo, Bueno, Regular, Malo, Baja, etc. (definido por el usuario)</summary>
public class Estado : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? ColorHex { get; set; } // para chips de UI
    public bool PermiteUso { get; set; } = true;
}
