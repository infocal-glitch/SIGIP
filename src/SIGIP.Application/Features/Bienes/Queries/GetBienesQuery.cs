using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bienes.Queries;

/// <summary>Lista bienes, opcionalmente filtrados por Área (soporta la vista "Inventario por área").</summary>
public record GetBienesQuery(Guid? AreaId = null) : IRequest<IReadOnlyList<BienDto>>;

public class GetBienesQueryHandler : IRequestHandler<GetBienesQuery, IReadOnlyList<BienDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetBienesQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BienDto>> Handle(GetBienesQuery request, CancellationToken ct)
    {
        var bienes = request.AreaId.HasValue
            ? await _uow.Bienes.FindAsync(b => b.AreaId == request.AreaId.Value, ct)
            : await _uow.Bienes.GetAllAsync(ct);

        return _mapper.Map<IReadOnlyList<BienDto>>(bienes);
    }
}
