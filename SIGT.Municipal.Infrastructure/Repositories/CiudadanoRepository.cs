using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Context;
using SIGT.Municipal.Infrastructure.Context.Core;

namespace SIGT.Municipal.Infrastructure.Repositories;

public class CiudadanoRepository : GenericRepository<Ciudadano>, ICiudadanoRepository
{
    public CiudadanoRepository(AppDbContext context) : base(context) { }

    public async Task<Ciudadano?> GetByCiAsync(string ci)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Ci == ci);
    }
}
