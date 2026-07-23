namespace SIGIP.Application.Features.Areas.Dtos;

public class AreaDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public Guid SedeId { get; set; }
    public bool Activo { get; set; }
}

public class AreaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public Guid SedeId { get; set; }
}
