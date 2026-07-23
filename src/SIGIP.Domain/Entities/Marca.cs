using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Marca : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Modelo> Modelos { get; set; } = new List<Modelo>();
}
