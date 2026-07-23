using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Bajas.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bajas.Commands;

public record SolicitarBajaCommand(BajaCreateDto Data) : IRequest<Guid>;

public class SolicitarBajaCommandHandler : IRequestHandler<SolicitarBajaCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SolicitarBajaCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(SolicitarBajaCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Baja>(request.Data);
        await _uow.Bajas.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
