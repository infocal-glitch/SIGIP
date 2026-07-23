using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class TipoBien : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsDepreciable { get; set; } = true;
    public int? VidaUtilAnios { get; set; }
}
