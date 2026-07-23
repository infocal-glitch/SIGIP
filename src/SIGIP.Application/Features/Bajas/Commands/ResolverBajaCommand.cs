using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Bajas.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bajas.Commands;

/// <summary>Al aprobarse la baja, el Bien se marca como inactivo (Activo = false)
/// pero permanece en el historial — nunca se elimina físicamente.</summary>
public record ResolverBajaCommand(BajaResolucionDto Data) : IRequest<Unit>;

public class ResolverBajaCommandHandler : IRequestHandler<ResolverBajaCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public ResolverBajaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(ResolverBajaCommand request, CancellationToken ct)
    {
        var baja = await _uow.Bajas.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Baja), request.Data.Id);

        if (baja.Estado != EstadoBaja.PendienteAprobacion)
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure(nameof(baja.Estado), "Esta baja ya fue resuelta anteriormente.")
            });

        baja.Estado = request.Data.Aprobar ? EstadoBaja.Aprobada : EstadoBaja.Rechazada;
        baja.AprobadoPor = request.Data.AprobadoPor;
        baja.FechaAprobacion = DateTime.UtcNow;

        if (request.Data.Aprobar)
        {
            var bien = await _uow.Bienes.GetByIdAsync(baja.BienId, ct)
                ?? throw new NotFoundException(nameof(Bien), baja.BienId);
            bien.Activo = false;
            _uow.Bienes.Update(bien);
        }

        _uow.Bajas.Update(baja);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
