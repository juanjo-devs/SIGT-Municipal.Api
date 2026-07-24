using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.QueryFilters;

public class TramiteQueryFilter : PaginationQueryFilter
{
    public string? Search { get; set; }
    public EstadoTramite? Estado { get; set; }
    public PrioridadTramite? Prioridad { get; set; }
    public TipoTramite? Tipo { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public int? FuncionarioId { get; set; }
    public int? CiudadanoId { get; set; }
    public bool IncludeInactive { get; set; } = false;
}
