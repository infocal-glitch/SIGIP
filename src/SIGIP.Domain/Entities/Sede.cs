using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Sede : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }

    public Guid InstitucionId { get; set; }
    public Institucion? Institucion { get; set; }

    public ICollection<Area> Areas { get; set; } = new List<Area>();
}
