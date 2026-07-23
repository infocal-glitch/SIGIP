using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Sedes.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Sedes.Commands;

public record UpdateSedeCommand(SedeUpdateDto Data) : IRequest<Unit>;

public class UpdateSedeCommandHandler : IRequestHandler<UpdateSedeCommand, Unit>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateSedeCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateSedeCommand request, CancellationToken ct)
    {
        var entity = await _uow.Sedes.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Sede), request.Data.Id);

        _mapper.Map(request.Data, entity);
        entity.FechaModificacion = DateTime.UtcNow;

        _uow.Sedes.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
