using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Configuracion.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Configuracion.Commands;

public record ActualizarConfiguracionCommand(ConfiguracionDto Data) : IRequest<Unit>;

/// <summary>Upsert: crea la fila de configuración si no existe, o actualiza la única existente.</summary>
public class ActualizarConfiguracionCommandHandler : IRequestHandler<ActualizarConfiguracionCommand, Unit>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ActualizarConfiguracionCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(ActualizarConfiguracionCommand request, CancellationToken ct)
    {
        var todas = await _uow.ConfiguracionesSistema.GetAllAsync(ct);
        var config = todas.FirstOrDefault();

        if (config is null)
        {
            config = _mapper.Map<ConfiguracionSistema>(request.Data);
            await _uow.ConfiguracionesSistema.AddAsync(config, ct);
        }
        else
        {
            _mapper.Map(request.Data, config);
            config.FechaModificacion = DateTime.UtcNow;
            _uow.ConfiguracionesSistema.Update(config);
        }

        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
