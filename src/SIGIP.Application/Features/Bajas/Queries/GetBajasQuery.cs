using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Bajas.Dtos;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bajas.Queries;

public record GetBajasQuery(EstadoBaja? Estado = null) : IRequest<IReadOnlyList<BajaDto>>;

public class GetBajasQueryHandler : IRequestHandler<GetBajasQuery, IReadOnlyList<BajaDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetBajasQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BajaDto>> Handle(GetBajasQuery request, CancellationToken ct)
    {
        var bajas = request.Estado.HasValue
            ? await _uow.Bajas.FindAsync(b => b.Estado == request.Estado.Value, ct)
            : await _uow.Bajas.GetAllAsync(ct);

        return _mapper.Map<IReadOnlyList<BajaDto>>(bajas);
    }
}
