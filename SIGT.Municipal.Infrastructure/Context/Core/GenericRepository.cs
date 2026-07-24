using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Core.QueryFilters;
using System.Linq.Expressions;

namespace SIGT.Municipal.Infrastructure.Context.Core;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        query = ApplyIncludes(query, includes);
        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(
        Expression<Func<T, bool>>? predicate = null,
        params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        query = ApplyIncludes(query, includes);
        if (predicate != null) query = query.Where(predicate);
        return await query.ToListAsync();
    }

    public virtual async Task<(IEnumerable<T> Items, int Total)> GetPagedAsync(
        PaginationQueryFilter filter,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        query = ApplyIncludes(query, includes);
        if (predicate != null) query = query.Where(predicate);

        var total = await query.CountAsync();

        var page = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
        var size = filter.PageSize <= 0 ? 10 : filter.PageSize;

        if (orderBy != null)
            query = orderBy(query);
        else
            query = query.OrderByDescending(e => EF.Property<DateTime>(e, "CreatedAt"));

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return (items, total);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    private static IQueryable<T> ApplyIncludes(IQueryable<T> query, Expression<Func<T, object?>>[] includes)
    {
        if (includes == null) return query;
        foreach (var include in includes)
            query = query.Include(include);
        return query;
    }
}
