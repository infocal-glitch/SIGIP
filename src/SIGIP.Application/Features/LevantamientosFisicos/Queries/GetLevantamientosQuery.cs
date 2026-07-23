using AutoMapper;
using MediatR;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.LevantamientosFisicos.Queries;

public record GetLevantamientosQuery : IRequest<IReadOnlyList<LevantamientoDto>>;

public class GetLevantamientosQueryHandler : IRequestHandler<GetLevantamientosQuery, IReadOnlyList<LevantamientoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetLevantamientosQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<LevantamientoDto>> Handle(GetLevantamientosQuery request, CancellationToken ct)
    {
        var levantamientos = await _uow.LevantamientosFisicos.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<LevantamientoDto>>(levantamientos);
    }
}
