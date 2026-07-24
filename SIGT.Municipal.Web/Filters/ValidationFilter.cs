using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Web.Filters;

/// <summary>
/// Filtro global que traduce errores de validación en una respuesta ApiResponse estándar.
/// Complementa el trabajo de los validators de FluentValidation ejecutados en el Service.
/// </summary>
public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => string.IsNullOrEmpty(kvp.Key) ? "_global" : kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            var response = new ApiResponse<object>
            {
                Succeeded = false,
                StatusCode = 400,
                Data = null,
                Messages = errors
                    .SelectMany(e => e.Value.Select(msg => Message.Error($"{e.Key}: {msg}")))
                    .ToList()
            };

            context.Result = new BadRequestObjectResult(response);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
