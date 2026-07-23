using SIGIP.Domain.Enums;

namespace SIGIP.Application.Features.Bajas.Dtos;

public class BajaDto
{
    public Guid Id { get; set; }
    public Guid BienId { get; set; }
    public MotivoBaja Motivo { get; set; }
    public string? Justificacion { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;
    public EstadoBaja Estado { get; set; }
    public string? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class BajaCreateDto
{
    public Guid BienId { get; set; }
    public MotivoBaja Motivo { get; set; }
    public string? Justificacion { get; set; }
    public string SolicitadoPor { get; set; } = string.Empty;
}

public class BajaResolucionDto
{
    public Guid Id { get; set; }
    public bool Aprobar { get; set; }
    public string AprobadoPor { get; set; } = string.Empty;
}
