using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Cargo : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
