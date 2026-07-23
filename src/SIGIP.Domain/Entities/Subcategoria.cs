using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Subcategoria : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
