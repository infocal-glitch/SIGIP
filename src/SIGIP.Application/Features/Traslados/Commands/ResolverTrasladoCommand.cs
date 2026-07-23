using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Traslados.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Traslados.Commands;

/// <summary>
/// Aprueba o rechaza un traslado. Solo al aprobarse se actualiza el AreaId
/// del Bien — este es el punto donde se hace efectivo el cambio de área.
/// </summary>
public record ResolverTrasladoCommand(TrasladoAprobacionDto Data) : IRequest<Unit>;

public class ResolverTrasladoCommandHandler : IRequestHandler<ResolverTrasladoCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public ResolverTrasladoCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(ResolverTrasladoCommand request, CancellationToken ct)
    {
        var traslado = await _uow.Traslados.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Traslado), request.Data.Id);

        if (traslado.Estado != EstadoTraslado.PendienteAprobacion)
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure(nameof(traslado.Estado), "Este traslado ya fue resuelto anteriormente.")
            });

        traslado.Estado = request.Data.Aprobar ? EstadoTraslado.Aprobado : EstadoTraslado.Rechazado;
        traslado.AprobadoPor = request.Data.AprobadoPor;
        traslado.FechaAprobacion = DateTime.UtcNow;
        traslado.ComentarioAprobacion = request.Data.Comentario;

        if (request.Data.Aprobar)
        {
            var bien = await _uow.Bienes.GetByIdAsync(traslado.BienId, ct)
                ?? throw new NotFoundException(nameof(Bien), traslado.BienId);
            bien.AreaId = traslado.AreaDestinoId;
            _uow.Bienes.Update(bien);
        }

        _uow.Traslados.Update(traslado);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
