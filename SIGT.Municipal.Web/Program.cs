using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SIGT.Municipal.Application.DependencyInjection;
using SIGT.Municipal.Core.Security;
using SIGT.Municipal.Infrastructure.DependencyInjection;
using SIGT.Municipal.Web.Filters;
using SIGT.Municipal.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddHttpContextAccessor();

// JWT
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtOptions = jwtSection.Get<JwtOptions>() ?? new JwtOptions();

if (string.IsNullOrEmpty(jwtOptions.Secret) || jwtOptions.Secret.Length < 32)
    throw new InvalidOperationException(
        "JWT Secret faltante o demasiado corto. Configure 'Jwt:Secret' con al menos 32 caracteres.");

builder.Services.Configure<JwtOptions>(jwtSection);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(60),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();

// CORS
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
var devOrigins = new[] { "http://localhost:4200", "https://localhost:4200", "http://localhost:3000" };
var allOrigins = origins.Union(devOrigins).Distinct().ToArray();
builder.Services.AddCors(o => o.AddPolicy("Frontends",
    p => p.WithOrigins(allOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

// MVC
builder.Services.AddControllers(o =>
    {
        o.Filters.Add<ValidationFilter>();
        o.Filters.Add<ApiExceptionFilter>();
    })
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.Configure<ApiBehaviorOptions>(o => o.SuppressModelStateInvalidFilter = true);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SIGT-Municipal API",
        Version = "v1",
        Description = "API REST para gestión de trámites municipales. Clean Architecture + JWT + EF Core (PostgreSQL)."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Bearer scheme. Ejemplo: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Test")
    app.UseDeveloperExceptionPage();
else
    app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SIGT-Municipal API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "SIGT-Municipal · API";
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontends");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Seeder + health
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<SIGT.Municipal.Infrastructure.Services.IDataSeeder>();
    try { await seeder.SeedAsync(); }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error en seeder");
    }
}

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "SIGT-Municipal.Api",
    timestamp = DateTime.UtcNow
}));

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Test")
{
    app.MapPost("/api/_dev/reset-seed", async (SIGT.Municipal.Infrastructure.Services.IDataSeeder s) =>
    {
        await s.SeedAsync();
        return Results.Ok(new { message = "Seed ejecutado" });
    });
}

app.Run();
