using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Responsable : AuditableEntity
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? CI { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }

    public Guid AreaId { get; set; }
    public Area? Area { get; set; }

    public Guid? CargoId { get; set; }
    public Cargo? Cargo { get; set; }
}
