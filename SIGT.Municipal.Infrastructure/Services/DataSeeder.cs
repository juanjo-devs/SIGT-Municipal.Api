using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Context;

namespace SIGT.Municipal.Infrastructure.Services;

public interface IDataSeeder
{
    Task SeedAsync();
}

public class DataSeeder : IDataSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _hasher;

    public DataSeeder(AppDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        // Usuarios base
        if (!await _context.Usuarios.AnyAsync(u => u.Username == "admin"))
        {
            _context.Usuarios.Add(new Usuario
            {
                Username = "admin",
                Email = "admin@sigt.bo",
                PasswordHash = _hasher.Hash("Admin123!"),
                NombreCompleto = "Administrador General",
                Rol = UserRole.Admin
            });
        }

        if (!await _context.Usuarios.AnyAsync(u => u.Username == "funcionario"))
        {
            _context.Usuarios.Add(new Usuario
            {
                Username = "funcionario",
                Email = "funcionario@sigt.bo",
                PasswordHash = _hasher.Hash("Func123!"),
                NombreCompleto = "Funcionario Municipal",
                Rol = UserRole.Funcionario
            });
        }

        // Ciudadanos de ejemplo
        if (!await _context.Ciudadanos.AnyAsync())
        {
            _context.Ciudadanos.AddRange(
                new Ciudadano { NombreCompleto = "Juan Pérez Mamani", Ci = "1234567", Telefono = "70123456", Email = "juan@example.com", Direccion = "Av. Principal #123" },
                new Ciudadano { NombreCompleto = "María López Quispe", Ci = "2345678", Telefono = "70234567", Email = "maria@example.com", Direccion = "Calle 2 #456" },
                new Ciudadano { NombreCompleto = "Carlos Rojas Vargas", Ci = "3456789", Telefono = "70345678", Email = "carlos@example.com", Direccion = "Av. Las Flores #789" });
        }

        await _context.SaveChangesAsync();

        // Trámites de ejemplo
        if (!await _context.Tramites.AnyAsync())
        {
            var juan = await _context.Ciudadanos.FirstOrDefaultAsync(c => c.Ci == "1234567");
            var maria = await _context.Ciudadanos.FirstOrDefaultAsync(c => c.Ci == "2345678");
            var carlos = await _context.Ciudadanos.FirstOrDefaultAsync(c => c.Ci == "3456789");

            if (juan != null && maria != null && carlos != null)
            {
                _context.Tramites.AddRange(
                    new Tramite
                    {
                        CiudadanoId = juan.Id,
                        Tipo = TipoTramite.CertificadoResidencia,
                        Descripcion = "Solicito certificado de residencia para trámites bancarios.",
                        Direccion = "Av. Principal #123",
                        Prioridad = PrioridadTramite.Media,
                        Estado = EstadoTramite.Registrado,
                        FechaRegistro = DateTime.UtcNow.AddDays(-5)
                    },
                    new Tramite
                    {
                        CiudadanoId = maria.Id,
                        Tipo = TipoTramite.PermisoConstruccion,
                        Descripcion = "Solicito permiso para ampliación de vivienda (planta alta, 40m²).",
                        Direccion = "Calle 2 #456",
                        Prioridad = PrioridadTramite.Alta,
                        Estado = EstadoTramite.EnRevision,
                        FechaRegistro = DateTime.UtcNow.AddDays(-3)
                    },
                    new Tramite
                    {
                        CiudadanoId = carlos.Id,
                        Tipo = TipoTramite.ReporteBache,
                        Descripcion = "Bache profundo en Av. Las Flores altura #789, peligroso para vehículos.",
                        Direccion = "Av. Las Flores #789",
                        TelefonoContacto = "70345678",
                        Prioridad = PrioridadTramite.Alta,
                        Estado = EstadoTramite.EnProceso,
                        FechaRegistro = DateTime.UtcNow.AddDays(-10)
                    });
                await _context.SaveChangesAsync();
            }
        }
    }
}
