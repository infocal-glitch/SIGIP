namespace SIGIP.Application.Features.Bienes.Dtos;

public class BienDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? NumeroSerie { get; set; }
    public decimal? ValorAdquisicion { get; set; }
    public DateTime? FechaAdquisicion { get; set; }
    public string? Observaciones { get; set; }
    public string? FotoUrl { get; set; }
    public string? CodigoQrUrl { get; set; }

    public Guid CategoriaId { get; set; }
    public Guid? SubcategoriaId { get; set; }
    public Guid? MarcaId { get; set; }
    public Guid? ModeloId { get; set; }
    public Guid TipoBienId { get; set; }
    public Guid EstadoId { get; set; }
    public Guid AreaId { get; set; }
    public Guid? ResponsableId { get; set; }
    public Guid InstitucionId { get; set; }

    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

/// <summary>
/// DTO de alta de un bien. FotoUrl llega ya resuelta: el cliente primero sube la
/// imagen a POST /api/archivos/foto-bien (multipart/form-data) y obtiene la URL,
/// luego la incluye aquí junto con el resto de los datos del bien.
/// </summary>
public class BienCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? NumeroSerie { get; set; }
    public decimal? ValorAdquisicion { get; set; }
    public DateTime? FechaAdquisicion { get; set; }
    public string? Observaciones { get; set; }
    public string? FotoUrl { get; set; }

    public Guid CategoriaId { get; set; }
    public Guid? SubcategoriaId { get; set; }
    public Guid? MarcaId { get; set; }
    public Guid? ModeloId { get; set; }
    public Guid TipoBienId { get; set; }
    public Guid EstadoId { get; set; }
    public Guid AreaId { get; set; }
    public Guid? ResponsableId { get; set; }
    public Guid InstitucionId { get; set; }
}

public class BienUpdateDto : BienCreateDto
{
    public Guid Id { get; set; }
}
