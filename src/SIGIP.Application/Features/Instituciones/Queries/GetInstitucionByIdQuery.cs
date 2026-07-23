using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Instituciones.Queries;

public record GetInstitucionByIdQuery(Guid Id) : IRequest<InstitucionDto>;

public class GetInstitucionByIdQueryHandler : IRequestHandler<GetInstitucionByIdQuery, InstitucionDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetInstitucionByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<InstitucionDto> Handle(GetInstitucionByIdQuery request, CancellationToken ct)
    {
        var institucion = await _uow.Instituciones.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Institucion), request.Id);

        return _mapper.Map<InstitucionDto>(institucion);
    }
}
