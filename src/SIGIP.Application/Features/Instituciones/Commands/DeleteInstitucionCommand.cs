using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Instituciones.Commands;

public record DeleteInstitucionCommand(Guid Id) : IRequest<Unit>;

public class DeleteInstitucionCommandHandler : IRequestHandler<DeleteInstitucionCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public DeleteInstitucionCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(DeleteInstitucionCommand request, CancellationToken ct)
    {
        var entity = await _uow.Instituciones.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Institucion), request.Id);

        _uow.Instituciones.Remove(entity); // soft-delete
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
