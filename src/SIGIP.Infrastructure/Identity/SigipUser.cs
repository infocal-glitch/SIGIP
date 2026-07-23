using Microsoft.AspNetCore.Identity;

namespace SIGIP.Infrastructure.Identity;

/// <summary>
/// Extiende IdentityUser con los campos propios de SIGIP (nombre completo, área
/// de referencia). Mantener esto en Infrastructure es correcto en Clean
/// Architecture: Identity es un detalle de infraestructura, no del dominio.
/// </summary>
public class SigipUser : IdentityUser<Guid>
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
