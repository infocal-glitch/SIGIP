using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Responsables.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Responsables.Commands;

public record CreateResponsableCommand(ResponsableCreateDto Data) : IRequest<Guid>;

/// <summary>
/// Registra un encargado dentro de un área. Regla de negocio: máximo 3 encargados
/// por área (configurable a futuro), evitando que el módulo de Áreas se sature
/// de responsables sin una asignación clara de funciones.
/// </summary>
public class CreateResponsableCommandHandler : IRequestHandler<CreateResponsableCommand, Guid>
{
    private const int MaximoEncargadosPorArea = 3;

    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateResponsableCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateResponsableCommand request, CancellationToken ct)
    {
        var existentes = await _uow.Responsables.FindAsync(r => r.AreaId == request.Data.AreaId, ct);
        if (existentes.Count >= MaximoEncargadosPorArea)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure(
                    nameof(request.Data.AreaId),
                    $"Esta área ya tiene el máximo de {MaximoEncargadosPorArea} encargados permitidos.")
            });
        }

        var entity = _mapper.Map<Responsable>(request.Data);
        await _uow.Responsables.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
