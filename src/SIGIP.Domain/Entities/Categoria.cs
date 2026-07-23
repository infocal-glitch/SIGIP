using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

public class Categoria : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? CodigoPrefijo { get; set; } // usado para generar códigos de bien, ej. "MOB-"
    public ICollection<Subcategoria> Subcategorias { get; set; } = new List<Subcategoria>();
}
