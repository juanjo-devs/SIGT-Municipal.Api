using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Application.Services;
using System.Reflection;

namespace SIGT.Municipal.Application.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddScoped<ITramiteService, TramiteService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICiudadanoService, CiudadanoService>();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}
