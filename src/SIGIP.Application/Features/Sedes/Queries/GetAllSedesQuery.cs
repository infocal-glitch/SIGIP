using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Sedes.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Sedes.Queries;

public record GetAllSedesQuery : IRequest<IReadOnlyList<SedeDto>>;

public class GetAllSedesQueryHandler : IRequestHandler<GetAllSedesQuery, IReadOnlyList<SedeDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetAllSedesQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<SedeDto>> Handle(GetAllSedesQuery request, CancellationToken ct)
    {
        var sedes = await _uow.Sedes.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<SedeDto>>(sedes);
    }
}
