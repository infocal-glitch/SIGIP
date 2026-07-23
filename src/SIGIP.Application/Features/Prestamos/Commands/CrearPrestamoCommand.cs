using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Prestamos.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Prestamos.Commands;

public record CrearPrestamoCommand(PrestamoCreateDto Data) : IRequest<Guid>;

public class CrearPrestamoCommandHandler : IRequestHandler<CrearPrestamoCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CrearPrestamoCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CrearPrestamoCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Prestamo>(request.Data);
        await _uow.Prestamos.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
