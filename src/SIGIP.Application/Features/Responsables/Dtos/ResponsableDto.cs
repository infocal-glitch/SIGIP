namespace SIGIP.Application.Features.Responsables.Dtos;

public class ResponsableDto
{
    public Guid Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public Guid AreaId { get; set; }
    public Guid? CargoId { get; set; }
}

/// <summary>
/// Alta rápida de un encargado desde la propia pantalla de Área.
/// El Cargo formal es opcional: permite registrar al encargado de inmediato
/// y asignarle un cargo tipificado más adelante si se requiere.
/// </summary>
public class ResponsableCreateDto
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public Guid AreaId { get; set; }
    public Guid? CargoId { get; set; }
}
