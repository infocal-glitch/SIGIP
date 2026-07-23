using SIGIP.Domain.Common;

namespace SIGIP.Domain.Entities;

/// <summary>
/// Entidad central del sistema: un bien patrimonial. Conecta con todas las tablas
/// de configuración, permitiendo trazabilidad total del ciclo de vida del activo.
/// </summary>
public class Bien : AuditableEntity
{
    public string Codigo { get; set; } = string.Empty;      // código patrimonial único, autogenerado
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }                 // puede generarse con IA
    public string? NumeroSerie { get; set; }
    public decimal? ValorAdquisicion { get; set; }
    public DateTime? FechaAdquisicion { get; set; }
    public decimal? ValorActual { get; set; }                // calculado por depreciación
    public string? Observaciones { get; set; }
    public string? FotoUrl { get; set; }
    public string? CodigoQrUrl { get; set; }

    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public Guid? SubcategoriaId { get; set; }
    public Subcategoria? Subcategoria { get; set; }

    public Guid? MarcaId { get; set; }
    public Marca? Marca { get; set; }

    public Guid? ModeloId { get; set; }
    public Modelo? Modelo { get; set; }

    public Guid TipoBienId { get; set; }
    public TipoBien? TipoBien { get; set; }

    public Guid EstadoId { get; set; }
    public Estado? Estado { get; set; }

    public Guid AreaId { get; set; }
    public Area? Area { get; set; }

    public Guid? ResponsableId { get; set; }
    public Responsable? Responsable { get; set; }

    public Guid InstitucionId { get; set; }
    public Institucion? Institucion { get; set; }
}
