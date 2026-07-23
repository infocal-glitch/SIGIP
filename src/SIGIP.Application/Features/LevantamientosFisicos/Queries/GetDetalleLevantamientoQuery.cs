using AutoMapper;
using MediatR;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.LevantamientosFisicos.Queries;

/// <summary>Devuelve el checklist completo (con datos del Bien) de un levantamiento específico.</summary>
public record GetDetalleLevantamientoQuery(Guid LevantamientoFisicoId) : IRequest<IReadOnlyList<DetalleLevantamientoDto>>;

public class GetDetalleLevantamientoQueryHandler : IRequestHandler<GetDetalleLevantamientoQuery, IReadOnlyList<DetalleLevantamientoDto>>
{
    private readonly IUnitOfWork _uow;

    public GetDetalleLevantamientoQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<DetalleLevantamientoDto>> Handle(GetDetalleLevantamientoQuery request, CancellationToken ct)
    {
        var detalles = await _uow.DetallesLevantamiento.FindAsync(d => d.LevantamientoFisicoId == request.LevantamientoFisicoId, ct);

        var resultado = new List<DetalleLevantamientoDto>();
        foreach (var d in detalles)
        {
            var bien = await _uow.Bienes.GetByIdAsync(d.BienId, ct);
            resultado.Add(new DetalleLevantamientoDto
            {
                Id = d.Id,
                LevantamientoFisicoId = d.LevantamientoFisicoId,
                BienId = d.BienId,
                BienCodigo = bien?.Codigo ?? "—",
                BienNombre = bien?.Nombre ?? "(bien no encontrado)",
                Estado = d.Estado,
                AreaEncontradaId = d.AreaEncontradaId,
                Observaciones = d.Observaciones
            });
        }
        return resultado;
    }
}
