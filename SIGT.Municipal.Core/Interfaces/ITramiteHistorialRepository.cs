using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Core.Interfaces;

public interface ITramiteHistorialRepository : IGenericRepository<TramiteHistorial>
{
    Task<IEnumerable<TramiteHistorial>> GetByTramiteIdAsync(int tramiteId);
}
