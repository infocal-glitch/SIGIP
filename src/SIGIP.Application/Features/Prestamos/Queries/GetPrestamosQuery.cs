using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Prestamos.Dtos;
using SIGIP.Domain.Enums;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Prestamos.Queries;

public record GetPrestamosQuery(EstadoPrestamo? Estado = null) : IRequest<IReadOnlyList<PrestamoDto>>;

public class GetPrestamosQueryHandler : IRequestHandler<GetPrestamosQuery, IReadOnlyList<PrestamoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetPrestamosQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PrestamoDto>> Handle(GetPrestamosQuery request, CancellationToken ct)
    {
        var prestamos = request.Estado.HasValue
            ? await _uow.Prestamos.FindAsync(p => p.Estado == request.Estado.Value, ct)
            : await _uow.Prestamos.GetAllAsync(ct);

        return _mapper.Map<IReadOnlyList<PrestamoDto>>(prestamos);
    }
}
