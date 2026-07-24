using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGT.Municipal.Application.Dtos.Auth;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Interfaces;
using AppValidationException = SIGT.Municipal.Core.Exceptions.ValidationException;

namespace SIGT.Municipal.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IValidator<LoginRequestDto> _loginVal;
    private readonly IValidator<RegisterRequestDto> _regVal;
    private readonly ICurrentUserService _current;

    public AuthController(IAuthService auth,
        IValidator<LoginRequestDto> loginVal,
        IValidator<RegisterRequestDto> regVal,
        ICurrentUserService current)
    {
        _auth = auth;
        _loginVal = loginVal;
        _regVal = regVal;
        _current = current;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var v = await _loginVal.ValidateAsync(dto);
        if (!v.IsValid) throw new AppValidationException(
            v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
        return Ok(await _auth.LoginAsync(dto, ip));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var v = await _regVal.ValidateAsync(dto);
        if (!v.IsValid) throw new AppValidationException(
            v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));

        return Ok(await _auth.RegisterAsync(dto));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
        return Ok(await _auth.RefreshTokenAsync(dto, ip));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        if (_current.UserId == null) throw new UnauthorizedAccessException("Sesión inválida");
        return Ok(await _auth.LogoutAsync(_current.UserId.Value));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        if (_current.UserId == null) throw new UnauthorizedAccessException("Sesión inválida");
        return Ok(await _auth.MeAsync(_current.UserId.Value));
    }
}
