using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Traslados.Dtos;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Traslados.Queries;

public record GetTrasladosQuery(EstadoTraslado? Estado = null) : IRequest<IReadOnlyList<TrasladoDto>>;

public class GetTrasladosQueryHandler : IRequestHandler<GetTrasladosQuery, IReadOnlyList<TrasladoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetTrasladosQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TrasladoDto>> Handle(GetTrasladosQuery request, CancellationToken ct)
    {
        var traslados = request.Estado.HasValue
            ? await _uow.Traslados.FindAsync(t => t.Estado == request.Estado.Value, ct)
            : await _uow.Traslados.GetAllAsync(ct);

        return _mapper.Map<IReadOnlyList<TrasladoDto>>(traslados);
    }
}
