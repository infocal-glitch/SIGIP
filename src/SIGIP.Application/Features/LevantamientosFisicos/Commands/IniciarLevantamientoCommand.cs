using AutoMapper;
using MediatR;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.LevantamientosFisicos.Commands;

/// <summary>
/// Abre una jornada de levantamiento para un Área: crea la cabecera y genera
/// automáticamente un DetalleLevantamiento (estado Pendiente) por cada bien
/// activo registrado en esa área, formando el checklist a auditar.
/// </summary>
public record IniciarLevantamientoCommand(IniciarLevantamientoDto Data) : IRequest<Guid>;

public class IniciarLevantamientoCommandHandler : IRequestHandler<IniciarLevantamientoCommand, Guid>
{
    private readonly IUnitOfWork _uow;

    public IniciarLevantamientoCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Guid> Handle(IniciarLevantamientoCommand request, CancellationToken ct)
    {
        var bienesDelArea = await _uow.Bienes.FindAsync(b => b.AreaId == request.Data.AreaId && b.Activo, ct);

        var levantamiento = new LevantamientoFisico
        {
            AreaId = request.Data.AreaId,
            ResponsableAuditor = request.Data.ResponsableAuditor,
            TotalBienes = bienesDelArea.Count
        };
        await _uow.LevantamientosFisicos.AddAsync(levantamiento, ct);

        foreach (var bien in bienesDelArea)
        {
            await _uow.DetallesLevantamiento.AddAsync(new DetalleLevantamiento
            {
                LevantamientoFisicoId = levantamiento.Id,
                BienId = bien.Id
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return levantamiento.Id;
    }
}
