using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGT.Municipal.Application.Dtos.Ciudadano;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Entities.CustomEntities;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Interfaces;
using AppValidationException = SIGT.Municipal.Core.Exceptions.ValidationException;

namespace SIGT.Municipal.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CiudadanosController : ControllerBase
{
    private readonly ICiudadanoService _service;
    private readonly ICurrentUserService _current;
    private readonly IValidator<CiudadanoCreateDto> _validator;

    public CiudadanosController(ICiudadanoService service, ICurrentUserService current, IValidator<CiudadanoCreateDto> validator)
    {
        _service = service;
        _current = current;
        _validator = validator;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int size = 50, [FromQuery] string? search = null)
        => Ok(await _service.GetPagedAsync(page, size, search));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpGet("by-ci/{ci}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCi(string ci)
        => Ok(await _service.GetByCiAsync(ci));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CiudadanoCreateDto dto)
    {
        var v = await _validator.ValidateAsync(dto);
        if (!v.IsValid) throw new AppValidationException(
            v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        return Ok(await _service.CreateAsync(dto, _current.Username));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CiudadanoCreateDto dto)
    {
        var v = await _validator.ValidateAsync(dto);
        if (!v.IsValid) throw new AppValidationException(
            v.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        return Ok(await _service.UpdateAsync(id, dto, _current.Username));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id)
        => Ok(await _service.SoftDeleteAsync(id, _current.Username));
}
