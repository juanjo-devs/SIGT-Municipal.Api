using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SIGT.Municipal.Core.Interfaces;

namespace SIGT.Municipal.Infrastructure.Security;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public int? UserId
    {
        get
        {
            var v = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(v, out var id) ? id : null;
        }
    }

    public string? Username => User?.FindFirst(ClaimTypes.Name)?.Value;
    public string? Role => User?.FindFirst(ClaimTypes.Role)?.Value;

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
}
