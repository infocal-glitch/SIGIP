using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Sedes.Commands;

public record DeleteSedeCommand(Guid Id) : IRequest<Unit>;

/// <summary>Baja lógica de una sede. No elimina las Áreas asociadas: quedan
/// huérfanas de sede activa pero conservan su historial de bienes.</summary>
public class DeleteSedeCommandHandler : IRequestHandler<DeleteSedeCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public DeleteSedeCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(DeleteSedeCommand request, CancellationToken ct)
    {
        var entity = await _uow.Sedes.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Sede), request.Id);

        _uow.Sedes.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
