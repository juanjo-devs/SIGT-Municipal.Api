using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Core.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(Usuario user);
    string GenerateRefreshToken();
    int? ValidateTokenAndGetUserId(string token);
    string? GetUsernameFromToken(string token);
}
