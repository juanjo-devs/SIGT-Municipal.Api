using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Infrastructure.Mapping;

namespace SIGT.Municipal.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tramite> Tramites => Set<Tramite>();
    public DbSet<TramiteHistorial> TramitesHistorial => Set<TramiteHistorial>();
    public DbSet<Ciudadano> Ciudadanos => Set<Ciudadano>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TramiteConfiguration());
        modelBuilder.ApplyConfiguration(new TramiteHistorialConfiguration());
        modelBuilder.ApplyConfiguration(new CiudadanoConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
    }
}
