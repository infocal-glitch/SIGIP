using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Modelo : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public Guid MarcaId { get; set; }
    public Marca? Marca { get; set; }
}
