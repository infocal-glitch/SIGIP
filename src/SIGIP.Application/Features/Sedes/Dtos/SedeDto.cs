namespace SIGIP.Application.Features.Sedes.Dtos;

public class SedeDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public Guid InstitucionId { get; set; }
    public bool Activo { get; set; }
}

public class SedeCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public Guid InstitucionId { get; set; }
}

public class SedeUpdateDto : SedeCreateDto
{
    public Guid Id { get; set; }
}
