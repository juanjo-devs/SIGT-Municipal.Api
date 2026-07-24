using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Core.QueryFilters;
using SIGT.Municipal.Infrastructure.Context;
using SIGT.Municipal.Infrastructure.Context.Core;

namespace SIGT.Municipal.Infrastructure.Repositories;

public class TramiteRepository : GenericRepository<Tramite>, ITramiteRepository
{
    public TramiteRepository(AppDbContext context) : base(context) { }

    public async Task<Tramite?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Ciudadano)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tramite?> GetByIdWithHistorialAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Ciudadano)
            .Include(t => t.Historial.OrderByDescending(h => h.FechaCambio))
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(IEnumerable<Tramite> Items, int Total)> GetPagedAsync(
        PaginationQueryFilter filter,
        System.Linq.Expressions.Expression<Func<Tramite, bool>>? predicate = null,
        Func<IQueryable<Tramite>, IOrderedQueryable<Tramite>>? orderBy = null,
        params System.Linq.Expressions.Expression<Func<Tramite, object?>>[] includes)
    {
        var tFilter = filter as TramiteQueryFilter ?? new TramiteQueryFilter();
        IQueryable<Tramite> query = _dbSet.Include(t => t.Ciudadano);

        if (!tFilter.IncludeInactive)
            query = query.Where(t => t.IsActive);

        if (predicate != null) query = query.Where(predicate);

        if (!string.IsNullOrWhiteSpace(tFilter.Search))
        {
            var s = tFilter.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Descripcion.ToLower().Contains(s) ||
                (t.Ciudadano != null && t.Ciudadano.NombreCompleto.ToLower().Contains(s)) ||
                (t.Ciudadano != null && t.Ciudadano.Ci.Contains(s)));
        }

        if (tFilter.Estado.HasValue)
            query = query.Where(t => t.Estado == tFilter.Estado.Value);

        if (tFilter.Prioridad.HasValue)
            query = query.Where(t => t.Prioridad == tFilter.Prioridad.Value);

        if (tFilter.Tipo.HasValue)
            query = query.Where(t => t.Tipo == tFilter.Tipo.Value);

        if (tFilter.FechaDesde.HasValue)
            query = query.Where(t => t.FechaRegistro >= tFilter.FechaDesde.Value);

        if (tFilter.FechaHasta.HasValue)
            query = query.Where(t => t.FechaRegistro <= tFilter.FechaHasta.Value);

        if (tFilter.FuncionarioId.HasValue)
            query = query.Where(t => t.FuncionarioId == tFilter.FuncionarioId.Value);

        if (tFilter.CiudadanoId.HasValue)
            query = query.Where(t => t.CiudadanoId == tFilter.CiudadanoId.Value);

        var total = await query.CountAsync();

        var page = tFilter.PageNumber <= 0 ? 1 : tFilter.PageNumber;
        var size = tFilter.PageSize <= 0 ? 10 : tFilter.PageSize;

        var dir = (tFilter.SortDirection ?? "asc").ToLower();
        query = (tFilter.SortBy ?? "fechaRegistro").ToLower() switch
        {
            "id" => dir == "desc" ? query.OrderByDescending(t => t.Id) : query.OrderBy(t => t.Id),
            "tipo" => dir == "desc" ? query.OrderByDescending(t => t.Tipo) : query.OrderBy(t => t.Tipo),
            "estado" => dir == "desc" ? query.OrderByDescending(t => t.Estado) : query.OrderBy(t => t.Estado),
            "prioridad" => dir == "desc" ? query.OrderByDescending(t => t.Prioridad) : query.OrderBy(t => t.Prioridad),
            "fecharesolucion" => dir == "desc" ? query.OrderByDescending(t => t.FechaResolucion) : query.OrderBy(t => t.FechaResolucion),
            _ => dir == "desc" ? query.OrderByDescending(t => t.FechaRegistro) : query.OrderBy(t => t.FechaRegistro)
        };

        var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }

    public async Task<TramiteEstadisticas> GetEstadisticasAsync()
    {
        var all = await _dbSet.ToListAsync();
        var result = new TramiteEstadisticas
        {
            Total = all.Count,
            TotalActivos = all.Count(t => t.IsActive)
        };

        foreach (var e in Enum.GetValues<EstadoTramite>())
            result.PorEstado[e.ToString()] = all.Count(t => t.Estado == e);

        foreach (var p in Enum.GetValues<PrioridadTramite>())
            result.PorPrioridad[p.ToString()] = all.Count(t => t.Prioridad == p);

        foreach (var tp in Enum.GetValues<TipoTramite>())
            result.PorTipo[tp.ToString()] = all.Count(t => t.Tipo == tp);

        return result;
    }
}
