using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.QueryFilters;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Core.Interfaces;

public interface ITramiteRepository : IGenericRepository<Tramite>
{
    Task<Tramite?> GetByIdWithDetailsAsync(int id);
    Task<Tramite?> GetByIdWithHistorialAsync(int id);
    Task<TramiteEstadisticas> GetEstadisticasAsync();
}

public class TramiteEstadisticas
{
    public int Total { get; set; }
    public int TotalActivos { get; set; }
    public Dictionary<string, int> PorEstado { get; set; } = new();
    public Dictionary<string, int> PorPrioridad { get; set; } = new();
    public Dictionary<string, int> PorTipo { get; set; } = new();
}
