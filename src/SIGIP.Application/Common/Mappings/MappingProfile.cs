using AutoMapper;
using SIGIP.Application.Features.Areas.Dtos;
using SIGIP.Application.Features.Bajas.Dtos;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Application.Features.Configuracion.Dtos;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;
using SIGIP.Application.Features.Prestamos.Dtos;
using SIGIP.Application.Features.Responsables.Dtos;
using SIGIP.Application.Features.Sedes.Dtos;
using SIGIP.Application.Features.Traslados.Dtos;
using SIGIP.Domain.Entities;

namespace SIGIP.Application.Common.Mappings;

/// <summary>
/// Perfil central de AutoMapper. Cada nuevo módulo agrega aquí sus CreateMap,
/// manteniendo una única fuente de verdad de las conversiones Entidad <-> DTO.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Institucion, InstitucionDto>();
        CreateMap<InstitucionCreateDto, Institucion>();
        CreateMap<InstitucionUpdateDto, Institucion>();

        CreateMap<Area, AreaDto>();
        CreateMap<AreaCreateDto, Area>();

        CreateMap<Sede, SedeDto>();
        CreateMap<SedeCreateDto, Sede>();
        CreateMap<SedeUpdateDto, Sede>();

        CreateMap<Bien, BienDto>();
        CreateMap<BienCreateDto, Bien>()
            .ForMember(dest => dest.Codigo, opt => opt.Ignore()); // se autogenera en el Handler
        CreateMap<BienUpdateDto, Bien>()
            .ForMember(dest => dest.Codigo, opt => opt.Ignore());

        CreateMap<Responsable, ResponsableDto>();
        CreateMap<ResponsableCreateDto, Responsable>();

        CreateMap<Traslado, TrasladoDto>();
        CreateMap<TrasladoCreateDto, Traslado>()
            .ForMember(dest => dest.AreaOrigenId, opt => opt.Ignore()); // se resuelve en el Handler a partir del Bien

        CreateMap<Prestamo, PrestamoDto>();
        CreateMap<PrestamoCreateDto, Prestamo>();

        CreateMap<Baja, BajaDto>();
        CreateMap<BajaCreateDto, Baja>();

        CreateMap<LevantamientoFisico, LevantamientoDto>();

        CreateMap<ConfiguracionSistema, ConfiguracionDto>();
        CreateMap<ConfiguracionDto, ConfiguracionSistema>();
    }
}
