using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Areas.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Areas.Commands;

public record CreateAreaCommand(AreaCreateDto Data) : IRequest<Guid>;

public class CreateAreaCommandHandler : IRequestHandler<CreateAreaCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateAreaCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateAreaCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Area>(request.Data);
        await _uow.Areas.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
