using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Areas.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Areas.Queries;

public record GetAllAreasQuery : IRequest<IReadOnlyList<AreaDto>>;

public class GetAllAreasQueryHandler : IRequestHandler<GetAllAreasQuery, IReadOnlyList<AreaDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetAllAreasQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AreaDto>> Handle(GetAllAreasQuery request, CancellationToken ct)
    {
        var areas = await _uow.Areas.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<AreaDto>>(areas);
    }
}
