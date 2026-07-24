using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Repositories;

namespace SIGT.Municipal.Infrastructure.Context.Core;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Lazy<ITramiteRepository> _tramites;
    private readonly Lazy<ITramiteHistorialRepository> _tramitesHistorial;
    private readonly Lazy<ICiudadanoRepository> _ciudadanos;
    private readonly Lazy<IUsuarioRepository> _usuarios;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        _tramites = new Lazy<ITramiteRepository>(() => new TramiteRepository(_context));
        _tramitesHistorial = new Lazy<ITramiteHistorialRepository>(() => new TramiteHistorialRepository(_context));
        _ciudadanos = new Lazy<ICiudadanoRepository>(() => new CiudadanoRepository(_context));
        _usuarios = new Lazy<IUsuarioRepository>(() => new UsuarioRepository(_context));
    }

    public ITramiteRepository Tramites => _tramites.Value;
    public ITramiteHistorialRepository TramitesHistorial => _tramitesHistorial.Value;
    public ICiudadanoRepository Ciudadanos => _ciudadanos.Value;
    public IUsuarioRepository Usuarios => _usuarios.Value;

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    public async Task BeginTransactionAsync() => await _context.Database.BeginTransactionAsync();
    public async Task CommitTransactionAsync() => await _context.Database.CurrentTransaction?.CommitAsync()!;
    public async Task RollbackTransactionAsync() => await _context.Database.CurrentTransaction?.RollbackAsync()!;

    public void Dispose()
    {
        if (_context.Database.CurrentTransaction != null)
            _context.Database.CurrentTransaction.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
