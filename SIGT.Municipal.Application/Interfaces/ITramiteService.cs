using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Core.Entities.CustomEntities;
using SIGT.Municipal.Core.Interfaces;

namespace SIGT.Municipal.Application.Interfaces;

public interface ITramiteService
{
    Task<ResponseGetPagination<IEnumerable<TramiteTableDto>>> GetPagedAsync(TramiteQueryFilterRequest filter);
    Task<ResponseGet<TramiteResponseDto>> GetByIdAsync(int id);
    Task<ResponsePost<TramiteResponseDto>> CreateAsync(TramiteCreateDto dto, string? currentUser);
    Task<ResponsePost<TramiteResponseDto>> UpdateAsync(int id, TramiteUpdateDto dto, string? currentUser);
    Task<ResponsePost<object>> SoftDeleteAsync(int id, string? currentUser);
    Task<ResponsePost<TramiteResponseDto>> ChangeStatusAsync(int id, TramiteChangeStatusDto dto, string? currentUser);
    Task<ResponsePost<TramiteResponseDto>> AssignFuncionarioAsync(int id, TramiteAssignDto dto);
    Task<ResponseGet<IEnumerable<TramiteHistorialDto>>> GetHistorialAsync(int id);
    Task<ResponseGet<TramiteEstadisticas>> GetEstadisticasAsync();
    Task<ResponseGet<IEnumerable<TramiteHistorialDto>>> GetHistorialSimplifiedAsync(int id);
    Task<ResponseGet<IEnumerable<object>>> GetEstadosPermitidosAsync(int id);
}

public class TramiteQueryFilterRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; } = "desc";
    public string? Search { get; set; }
    public int? Estado { get; set; }
    public int? Prioridad { get; set; }
    public int? Tipo { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public int? FuncionarioId { get; set; }
    public int? CiudadanoId { get; set; }
    public bool IncludeInactive { get; set; } = false;
}
