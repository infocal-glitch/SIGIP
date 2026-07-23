using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

/// <summary>
/// Entidad raíz de configuración. SIGIP es multi-institución: no existen nombres
/// fijos en el código, todo se administra desde aquí (requisito de configurabilidad total).
/// </summary>
public class Institucion : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string NombreCorto { get; set; } = string.Empty;
    public string? NIT { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? SitioWeb { get; set; }
    public string? LogoUrl { get; set; }
    public string? ColorPrimario { get; set; }
    public string? ColorSecundario { get; set; }
    public string? Pais { get; set; }
    public string? Ciudad { get; set; }

    // Navegación
    public ICollection<Sede> Sedes { get; set; } = new List<Sede>();
}
