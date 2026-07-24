using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Core.Interfaces;

public interface ICiudadanoRepository : IGenericRepository<Ciudadano>
{
    Task<Ciudadano?> GetByCiAsync(string ci);
}
