using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Interfaces;

namespace SIGT.Municipal.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TramitesController : ControllerBase
{
    private readonly ITramiteService _service;
    private readonly ICurrentUserService _current;

    public TramitesController(ITramiteService service, ICurrentUserService current)
    {
        _service = service;
        _current = current;
    }

    /// <summary>Listado paginado con filtros (search, estado, prioridad, tipo, fechas, funcionario, ciudadano).</summary>
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] TramiteQueryFilterRequest filter)
        => Ok(await _service.GetPagedAsync(filter));

    /// <summary>Obtener un trámite por id (incluye historial).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    /// <summary>Crear un nuevo trámite (estado inicial: Registrado).</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TramiteCreateDto dto)
        => Ok(await _service.CreateAsync(dto, _current.Username));

    /// <summary>Actualizar un trámite. No permitido en estados finales.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TramiteUpdateDto dto)
        => Ok(await _service.UpdateAsync(id, dto, _current.Username));

    /// <summary>Eliminar lógicamente (soft delete).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id)
        => Ok(await _service.SoftDeleteAsync(id, _current.Username));

    /// <summary>Cambiar estado respetando la máquina de estados.</summary>
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] TramiteChangeStatusDto dto)
        => Ok(await _service.ChangeStatusAsync(id, dto, _current.Username));

    /// <summary>Asignar un funcionario responsable al trámite.</summary>
    [HttpPatch("{id:int}/assign")]
    public async Task<IActionResult> Assign(int id, [FromBody] TramiteAssignDto dto)
        => Ok(await _service.AssignFuncionarioAsync(id, dto));

    /// <summary>Obtener historial completo de cambios de estado.</summary>
    [HttpGet("{id:int}/historial")]
    public async Task<IActionResult> GetHistorial(int id)
        => Ok(await _service.GetHistorialAsync(id));

    /// <summary>Estados permitidos desde el estado actual del trámite.</summary>
    [HttpGet("{id:int}/estados-permitidos")]
    public async Task<IActionResult> GetEstadosPermitidos(int id)
        => Ok(await _service.GetEstadosPermitidosAsync(id));

    /// <summary>Estadísticas globales para dashboard.</summary>
    [HttpGet("estadisticas")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEstadisticas()
        => Ok(await _service.GetEstadisticasAsync());
}
