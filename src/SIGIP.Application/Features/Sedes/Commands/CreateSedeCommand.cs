using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Sedes.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Sedes.Commands;

public record CreateSedeCommand(SedeCreateDto Data) : IRequest<Guid>;

public class CreateSedeCommandHandler : IRequestHandler<CreateSedeCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateSedeCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateSedeCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Sede>(request.Data);
        await _uow.Sedes.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
