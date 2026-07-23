using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Area : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public Guid SedeId { get; set; }
    public Sede? Sede { get; set; }
    public ICollection<Responsable> Responsables { get; set; } = new List<Responsable>();
}
