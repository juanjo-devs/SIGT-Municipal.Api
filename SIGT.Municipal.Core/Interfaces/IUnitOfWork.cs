namespace SIGT.Municipal.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ITramiteRepository Tramites { get; }
    ITramiteHistorialRepository TramitesHistorial { get; }
    ICiudadanoRepository Ciudadanos { get; }
    IUsuarioRepository Usuarios { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
