using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Context;
using SIGT.Municipal.Infrastructure.Context.Core;
using SIGT.Municipal.Infrastructure.Repositories;
using SIGT.Municipal.Infrastructure.Security;
using SIGT.Municipal.Infrastructure.Services;

namespace SIGT.Municipal.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var conn = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' no configurada.");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(conn, npg => npg.MigrationsAssembly("SIGT.Municipal.Infrastructure")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDataSeeder, DataSeeder>();

        return services;
    }
}
