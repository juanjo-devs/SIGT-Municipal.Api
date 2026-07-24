using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Context;
using SIGT.Municipal.Infrastructure.Context.Core;

namespace SIGT.Municipal.Infrastructure.Repositories;

public class TramiteHistorialRepository : GenericRepository<TramiteHistorial>, ITramiteHistorialRepository
{
    public TramiteHistorialRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<TramiteHistorial>> GetByTramiteIdAsync(int tramiteId)
    {
        return await _dbSet
            .Where(h => h.TramiteId == tramiteId)
            .OrderByDescending(h => h.FechaCambio)
            .ToListAsync();
    }
}
