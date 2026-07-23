using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bienes.Commands;

public record DeleteBienCommand(Guid Id) : IRequest<Unit>;

public class DeleteBienCommandHandler : IRequestHandler<DeleteBienCommand, Unit>
{
    private readonly IUnitOfWork _uow;

    public DeleteBienCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Unit> Handle(DeleteBienCommand request, CancellationToken ct)
    {
        var entity = await _uow.Bienes.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Bien), request.Id);

        _uow.Bienes.Remove(entity);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
