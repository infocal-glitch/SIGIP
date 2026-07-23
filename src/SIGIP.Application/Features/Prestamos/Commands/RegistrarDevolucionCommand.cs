using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Prestamos.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Prestamos.Commands;

public record RegistrarDevolucionCommand(PrestamoDevolucionDto Data) : IRequest<Unit>;

public class RegistrarDevolucionCommandHandler : IRequestHandler<RegistrarDevolucionCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public RegistrarDevolucionCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(RegistrarDevolucionCommand request, CancellationToken ct)
    {
        var prestamo = await _uow.Prestamos.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Prestamo), request.Data.Id);

        prestamo.Estado = EstadoPrestamo.Devuelto;
        prestamo.FechaDevolucionReal = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Data.Observaciones))
            prestamo.Observaciones = request.Data.Observaciones;

        _uow.Prestamos.Update(prestamo);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
