using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Responsables.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Responsables.Queries;

public record GetResponsablesByAreaQuery(Guid AreaId) : IRequest<IReadOnlyList<ResponsableDto>>;

public class GetResponsablesByAreaQueryHandler : IRequestHandler<GetResponsablesByAreaQuery, IReadOnlyList<ResponsableDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetResponsablesByAreaQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ResponsableDto>> Handle(GetResponsablesByAreaQuery request, CancellationToken ct)
    {
        var responsables = await _uow.Responsables.FindAsync(r => r.AreaId == request.AreaId, ct);
        return _mapper.Map<IReadOnlyList<ResponsableDto>>(responsables);
    }
}
