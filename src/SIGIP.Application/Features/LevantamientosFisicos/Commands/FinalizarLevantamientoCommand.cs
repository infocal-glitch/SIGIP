using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.LevantamientosFisicos.Commands;

/// <summary>
/// Cierra el levantamiento y calcula el resumen final (encontrados, no encontrados,
/// dañados, en otra área). Los bienes no encontrados quedan como insumo para
/// que el usuario evalúe abrir una Baja por pérdida (proceso manual, no automático).
/// </summary>
public record FinalizarLevantamientoCommand(Guid Id) : IRequest<Unit>;

public class FinalizarLevantamientoCommandHandler : IRequestHandler<FinalizarLevantamientoCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public FinalizarLevantamientoCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(FinalizarLevantamientoCommand request, CancellationToken ct)
    {
        var levantamiento = await _uow.LevantamientosFisicos.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(LevantamientoFisico), request.Id);

        var detalles = await _uow.DetallesLevantamiento.FindAsync(d => d.LevantamientoFisicoId == request.Id, ct);

        levantamiento.TotalEncontrados = detalles.Count(d => d.Estado == EstadoHallazgo.Encontrado);
        levantamiento.TotalNoEncontrados = detalles.Count(d => d.Estado == EstadoHallazgo.NoEncontrado);
        levantamiento.TotalDanados = detalles.Count(d => d.Estado == EstadoHallazgo.Danado);
        levantamiento.TotalEnOtraArea = detalles.Count(d => d.Estado == EstadoHallazgo.EncontradoEnOtraArea);
        levantamiento.Estado = EstadoLevantamiento.Finalizado;
        levantamiento.FechaFinalizacion = DateTime.UtcNow;

        _uow.LevantamientosFisicos.Update(levantamiento);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
