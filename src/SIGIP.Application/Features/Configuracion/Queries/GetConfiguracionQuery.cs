using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Configuracion.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Configuracion.Queries;

public record GetConfiguracionQuery : IRequest<ConfiguracionDto>;

/// <summary>La configuración es un singleton: si no existe fila todavía,
/// se devuelven los valores por defecto sin necesidad de sembrar datos.</summary>
public class GetConfiguracionQueryHandler : IRequestHandler<GetConfiguracionQuery, ConfiguracionDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetConfiguracionQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ConfiguracionDto> Handle(GetConfiguracionQuery request, CancellationToken ct)
    {
        var todas = await _uow.ConfiguracionesSistema.GetAllAsync(ct);
        var config = todas.FirstOrDefault();
        return config is null ? new ConfiguracionDto() : _mapper.Map<ConfiguracionDto>(config);
    }
}
