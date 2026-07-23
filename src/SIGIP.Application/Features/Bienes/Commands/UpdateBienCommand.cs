using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bienes.Commands;

public record UpdateBienCommand(BienUpdateDto Data) : IRequest<Unit>;

public class UpdateBienCommandHandler : IRequestHandler<UpdateBienCommand, Unit>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateBienCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateBienCommand request, CancellationToken ct)
    {
        var entity = await _uow.Bienes.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Bien), request.Data.Id);

        _mapper.Map(request.Data, entity);
        entity.FechaModificacion = DateTime.UtcNow;

        _uow.Bienes.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
