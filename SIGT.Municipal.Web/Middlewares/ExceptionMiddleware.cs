using System.Text.Json;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Web.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción no controlada en {Path}", ctx.Request.Path);
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = 500;
            var body = new ApiResponse<object>
            {
                Succeeded = false,
                StatusCode = 500,
                Messages = new List<Message> { Message.Error("Error interno del servidor.") }
            };
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
