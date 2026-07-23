using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Traslados.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Traslados.Commands;

/// <summary>Crea una solicitud de traslado en estado PendienteAprobacion. El área del bien
/// NO cambia todavía: solo se actualiza cuando el traslado es aprobado.</summary>
public record SolicitarTrasladoCommand(TrasladoCreateDto Data) : IRequest<Guid>;

public class SolicitarTrasladoCommandHandler : IRequestHandler<SolicitarTrasladoCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SolicitarTrasladoCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(SolicitarTrasladoCommand request, CancellationToken ct)
    {
        var bien = await _uow.Bienes.GetByIdAsync(request.Data.BienId, ct)
            ?? throw new NotFoundException(nameof(Bien), request.Data.BienId);

        var traslado = _mapper.Map<Traslado>(request.Data);
        traslado.AreaOrigenId = bien.AreaId;

        await _uow.Traslados.AddAsync(traslado, ct);
        await _uow.SaveChangesAsync(ct);
        return traslado.Id;
    }
}
