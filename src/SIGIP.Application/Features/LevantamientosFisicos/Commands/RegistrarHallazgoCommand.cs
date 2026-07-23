using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.LevantamientosFisicos.Commands;

/// <summary>Marca el hallazgo de un bien dentro del checklist (Encontrado, No encontrado, Dañado, etc.).</summary>
public record RegistrarHallazgoCommand(RegistrarHallazgoDto Data) : IRequest<Unit>;

public class RegistrarHallazgoCommandHandler : IRequestHandler<RegistrarHallazgoCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public RegistrarHallazgoCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(RegistrarHallazgoCommand request, CancellationToken ct)
    {
        var detalle = await _uow.DetallesLevantamiento.GetByIdAsync(request.Data.DetalleId, ct)
            ?? throw new NotFoundException(nameof(DetalleLevantamiento), request.Data.DetalleId);

        detalle.Estado = request.Data.Estado;
        detalle.AreaEncontradaId = request.Data.AreaEncontradaId;
        detalle.Observaciones = request.Data.Observaciones;
        detalle.FechaRegistro = DateTime.UtcNow;

        _uow.DetallesLevantamiento.Update(detalle);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
