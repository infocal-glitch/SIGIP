using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Instituciones.Queries;

public record GetAllInstitucionesQuery : IRequest<IReadOnlyList<InstitucionDto>>;

public class GetAllInstitucionesQueryHandler : IRequestHandler<GetAllInstitucionesQuery, IReadOnlyList<InstitucionDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetAllInstitucionesQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<InstitucionDto>> Handle(GetAllInstitucionesQuery request, CancellationToken ct)
    {
        var instituciones = await _uow.Instituciones.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<InstitucionDto>>(instituciones);
    }
}
