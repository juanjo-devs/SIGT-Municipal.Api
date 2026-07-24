using SIGT.Municipal.Application.Dtos.Auth;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Application.Interfaces;

public interface IAuthService
{
    Task<ResponsePost<AuthResponseDto>> LoginAsync(LoginRequestDto dto, string ip);
    Task<ResponsePost<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto);
    Task<ResponsePost<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto dto, string ip);
    Task<ResponsePost<object>> LogoutAsync(int userId);
    Task<ResponseGet<AuthResponseDto>> MeAsync(int userId);
}
