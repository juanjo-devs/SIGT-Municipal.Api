using Microsoft.Extensions.Options;
using SIGT.Municipal.Application.Dtos.Auth;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Entities.CustomEntities;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Core.Security;

namespace SIGT.Municipal.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;
    private readonly JwtOptions _options;

    public AuthService(IUnitOfWork uow, IPasswordHasher hasher, IJwtService jwt, IOptions<JwtOptions> options)
    {
        _uow = uow;
        _hasher = hasher;
        _jwt = jwt;
        _options = options.Value;
    }

    public async Task<ResponsePost<AuthResponseDto>> LoginAsync(LoginRequestDto dto, string ip)
    {
        var user = await _uow.Usuarios.GetByUsernameAsync(dto.Username)
            ?? throw new BusinessException("Usuario o contraseña incorrectos.");

        if (!user.IsActive)
            throw new BusinessException("El usuario está inactivo.");

        if (!_hasher.Verify(dto.Password, user.PasswordHash))
            throw new BusinessException("Usuario o contraseña incorrectos.");

        return await BuildAuthResponse(user);
    }

    public async Task<ResponsePost<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto)
    {
        if (await _uow.Usuarios.GetByUsernameAsync(dto.Username) != null)
            throw new BusinessException($"El username '{dto.Username}' ya está en uso.");

        if (await _uow.Usuarios.GetByEmailAsync(dto.Email) != null)
            throw new BusinessException($"El email '{dto.Email}' ya está registrado.");

        var user = new Usuario
        {
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim(),
            NombreCompleto = dto.NombreCompleto.Trim(),
            PasswordHash = _hasher.Hash(dto.Password),
            Rol = UserRole.Funcionario
        };
        await _uow.Usuarios.AddAsync(user);
        await _uow.SaveChangesAsync();

        return await BuildAuthResponse(user);
    }

    public async Task<ResponsePost<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto dto, string ip)
    {
        var user = await _uow.Usuarios.GetByRefreshTokenAsync(dto.RefreshToken)
            ?? throw new BusinessException("Refresh token inválido.");

        if (user.RefreshTokenExpiry == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new BusinessException("Refresh token expirado.");

        return await BuildAuthResponse(user);
    }

    public async Task<ResponsePost<object>> LogoutAsync(int userId)
    {
        var user = await _uow.Usuarios.GetByIdAsync(userId)
            ?? throw new NotFoundException("Usuario", userId);
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Usuarios.Update(user);
        await _uow.SaveChangesAsync();
        return new ResponsePost<object>(new { userId }, "Sesión cerrada");
    }

    public async Task<ResponseGet<AuthResponseDto>> MeAsync(int userId)
    {
        var user = await _uow.Usuarios.GetByIdAsync(userId)
            ?? throw new NotFoundException("Usuario", userId);
        var dto = new AuthResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            NombreCompleto = user.NombreCompleto,
            Rol = user.Rol.ToString()
        };
        return new ResponseGet<AuthResponseDto>(dto, "Usuario actual");
    }

    private async Task<ResponsePost<AuthResponseDto>> BuildAuthResponse(Usuario user)
    {
        var access = _jwt.GenerateAccessToken(user);
        var refresh = _jwt.GenerateRefreshToken();
        var refreshExp = DateTime.UtcNow.AddDays(_options.RefreshTokenExpirationDays);

        user.RefreshToken = refresh;
        user.RefreshTokenExpiry = refreshExp;
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Usuarios.Update(user);
        await _uow.SaveChangesAsync();

        var dto = new AuthResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            NombreCompleto = user.NombreCompleto,
            Rol = user.Rol.ToString(),
            AccessToken = access,
            RefreshToken = refresh,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_options.AccessTokenExpirationMinutes),
            RefreshTokenExpiresAt = refreshExp
        };
        return new ResponsePost<AuthResponseDto>(dto, "Autenticación exitosa");
    }
}
