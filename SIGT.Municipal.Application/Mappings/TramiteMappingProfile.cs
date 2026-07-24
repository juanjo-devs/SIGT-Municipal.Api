using AutoMapper;
using SIGT.Municipal.Application.Dtos.Ciudadano;
using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Application.Mappings;

public class TramiteMappingProfile : Profile
{
    public TramiteMappingProfile()
    {
        CreateMap<Tramite, TramiteResponseDto>()
            .ForMember(d => d.CiudadanoNombre, o => o.MapFrom(s => s.Ciudadano != null ? s.Ciudadano.NombreCompleto : null))
            .ForMember(d => d.CiudadanoCi, o => o.MapFrom(s => s.Ciudadano != null ? s.Ciudadano.Ci : null))
            .ForMember(d => d.TipoNombre, o => o.MapFrom(s => ((TipoTramite)s.Tipo).ToString()))
            .ForMember(d => d.EstadoNombre, o => o.MapFrom(s => ((EstadoTramite)s.Estado).ToString()))
            .ForMember(d => d.PrioridadNombre, o => o.MapFrom(s => ((PrioridadTramite)s.Prioridad).ToString()))
            .ForMember(d => d.Historial, o => o.MapFrom(s => s.Historial));

        CreateMap<Tramite, TramiteTableDto>()
            .ForMember(d => d.CiudadanoNombre, o => o.MapFrom(s => s.Ciudadano != null ? s.Ciudadano.NombreCompleto : null))
            .ForMember(d => d.CiudadanoCi, o => o.MapFrom(s => s.Ciudadano != null ? s.Ciudadano.Ci : null))
            .ForMember(d => d.TipoNombre, o => o.MapFrom(s => ((TipoTramite)s.Tipo).ToString()))
            .ForMember(d => d.EstadoNombre, o => o.MapFrom(s => ((EstadoTramite)s.Estado).ToString()))
            .ForMember(d => d.PrioridadNombre, o => o.MapFrom(s => ((PrioridadTramite)s.Prioridad).ToString()));

        CreateMap<TramiteHistorial, TramiteHistorialDto>()
            .ForMember(d => d.EstadoAnteriorNombre, o => o.MapFrom(s => s.EstadoAnterior.HasValue ? ((EstadoTramite)s.EstadoAnterior.Value).ToString() : null))
            .ForMember(d => d.EstadoNuevoNombre, o => o.MapFrom(s => ((EstadoTramite)s.EstadoNuevo).ToString()));

        CreateMap<Ciudadano, CiudadanoResponseDto>();
    }
}
