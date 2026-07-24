using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities.CustomEntities;
using SIGT.Municipal.Core.Exceptions;

namespace SIGT.Municipal.Web.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;
    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) => _logger = logger;

    public void OnException(ExceptionContext context)
    {
        var (status, response) = context.Exception switch
        {
            NotFoundException ex => (404, Build(false, 404, Message.Error(ex.Message))),
            ValidationException ex => (400, BuildValidation(ex)),
            BusinessException ex => (400, Build(false, 400, Message.Error(ex.Message))),
            UnauthorizedAccessException ex => (401, Build(false, 401, Message.Error(ex.Message))),
            DbUpdateConcurrencyException ex => (409, Build(false, 409, Message.Error("Conflicto de concurrencia al actualizar el recurso."))),
            DbUpdateException ex => (400, Build(false, 400, Message.Error($"Error de persistencia: {ex.InnerException?.Message ?? ex.Message}"))),
            _ => (500, Build(false, 500, Message.Error("Error interno del servidor.")))
        };

        if (status == 500)
            _logger.LogError(context.Exception, "Error no controlado");

        context.Result = new ObjectResult(response) { StatusCode = status };
        context.ExceptionHandled = true;
    }

    private static ApiResponse<object> Build(bool ok, int code, Message msg) => new()
    {
        Succeeded = ok,
        StatusCode = code,
        Messages = new List<Message> { msg }
    };

    private static ApiResponse<object> BuildValidation(ValidationException ex) => new()
    {
        Succeeded = false,
        StatusCode = 400,
        Messages = ex.Errors
            .SelectMany(e => e.Value.Select(msg => Message.Error($"{e.Key}: {msg}")))
            .ToList()
    };
}
