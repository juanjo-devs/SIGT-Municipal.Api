using AutoMapper;
using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Helpers;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Core.QueryFilters;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Application.Services;

public class TramiteService : ITramiteService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;

    public TramiteService(IUnitOfWork uow, IMapper mapper, ICurrentUserService currentUser)
    {
        _uow = uow;
        _mapper = mapper;
        _currentUser = currentUser;
    }

    public async Task<ResponseGetPagination<IEnumerable<TramiteTableDto>>> GetPagedAsync(TramiteQueryFilterRequest f)
    {
        var filter = new TramiteQueryFilter
        {
            PageNumber = f.PageNumber,
            PageSize = f.PageSize,
            SortBy = f.SortBy,
            SortDirection = f.SortDirection,
            Search = f.Search,
            Estado = f.Estado.HasValue ? (EstadoTramite)f.Estado.Value : null,
            Prioridad = f.Prioridad.HasValue ? (PrioridadTramite)f.Prioridad.Value : null,
            Tipo = f.Tipo.HasValue ? (TipoTramite)f.Tipo.Value : null,
            FechaDesde = f.FechaDesde,
            FechaHasta = f.FechaHasta,
            FuncionarioId = f.FuncionarioId,
            CiudadanoId = f.CiudadanoId,
            IncludeInactive = f.IncludeInactive
        };

        var (items, total) = await _uow.Tramites.GetPagedAsync(filter);
        var dtos = _mapper.Map<IEnumerable<TramiteTableDto>>(items);
        var pagination = Pagination.Create(filter.PageNumber, filter.PageSize, total);
        return ResponseGetPagination<IEnumerable<TramiteTableDto>>.Ok(dtos, pagination, "Listado obtenido correctamente");
    }

    public async Task<ResponseGet<TramiteResponseDto>> GetByIdAsync(int id)
    {
        var entity = await _uow.Tramites.GetByIdWithHistorialAsync(id)
            ?? throw new NotFoundException("Trámite", id);
        var dto = _mapper.Map<TramiteResponseDto>(entity);
        return new ResponseGet<TramiteResponseDto>(dto, "Trámite encontrado");
    }

    public async Task<ResponsePost<TramiteResponseDto>> CreateAsync(TramiteCreateDto dto, string? currentUser)
    {
        var ciudadano = await _uow.Ciudadanos.GetByIdAsync(dto.CiudadanoId)
            ?? throw new BusinessException($"El ciudadano con id {dto.CiudadanoId} no existe.");

        if (!ciudadano.IsActive)
            throw new BusinessException("El ciudadano está inactivo. No se pueden crear trámites para él.");

        var entity = new Tramite
        {
            CiudadanoId = dto.CiudadanoId,
            Tipo = (TipoTramite)dto.Tipo,
            Descripcion = dto.Descripcion.Trim(),
            Prioridad = (PrioridadTramite)dto.Prioridad,
            Direccion = dto.Direccion?.Trim(),
            TelefonoContacto = dto.TelefonoContacto?.Trim(),
            Estado = EstadoTramite.Registrado,
            FechaRegistro = DateTime.UtcNow,
            CreatedBy = currentUser ?? "system",
            Historial = new List<TramiteHistorial>
            {
                new()
                {
                    EstadoAnterior = null,
                    EstadoNuevo = EstadoTramite.Registrado,
                    Comentario = "Trámite creado",
                    UsuarioCambio = currentUser ?? "system",
                    FechaCambio = DateTime.UtcNow,
                    CreatedBy = currentUser ?? "system"
                }
            }
        };

        await _uow.Tramites.AddAsync(entity);
        await _uow.SaveChangesAsync();

        var created = await _uow.Tramites.GetByIdWithHistorialAsync(entity.Id);
        var dtoOut = _mapper.Map<TramiteResponseDto>(created);
        return new ResponsePost<TramiteResponseDto>(dtoOut, "Trámite creado correctamente");
    }

    public async Task<ResponsePost<TramiteResponseDto>> UpdateAsync(int id, TramiteUpdateDto dto, string? currentUser)
    {
        var entity = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        if (TramiteStateMachine.EsEstadoFinal(entity.Estado))
            throw new BusinessException(
                $"No se puede editar un trámite en estado '{entity.Estado}' (estado final).");

        entity.Tipo = (TipoTramite)dto.Tipo;
        entity.Descripcion = dto.Descripcion.Trim();
        entity.Prioridad = (PrioridadTramite)dto.Prioridad;
        entity.Direccion = dto.Direccion?.Trim();
        entity.TelefonoContacto = dto.TelefonoContacto?.Trim();
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = currentUser;

        _uow.Tramites.Update(entity);
        await _uow.SaveChangesAsync();

        var updated = await _uow.Tramites.GetByIdWithHistorialAsync(entity.Id);
        return new ResponsePost<TramiteResponseDto>(_mapper.Map<TramiteResponseDto>(updated), "Trámite actualizado correctamente");
    }

    public async Task<ResponsePost<object>> SoftDeleteAsync(int id, string? currentUser)
    {
        var entity = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = currentUser;

        _uow.Tramites.Update(entity);
        await _uow.SaveChangesAsync();

        return new ResponsePost<object>(new { id, isActive = false },
            "Trámite eliminado lógicamente");
    }

    public async Task<ResponsePost<TramiteResponseDto>> ChangeStatusAsync(int id, TramiteChangeStatusDto dto, string? currentUser)
    {
        var entity = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        var nuevo = (EstadoTramite)dto.NuevoEstado;
        TramiteStateMachine.ValidarTransicion(entity.Estado, nuevo);

        var estadoAnterior = entity.Estado;
        entity.Estado = nuevo;
        if (nuevo == EstadoTramite.Resuelto || nuevo == EstadoTramite.Rechazado)
            entity.FechaResolucion = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = currentUser;

        _uow.Tramites.Update(entity);

        var historial = new TramiteHistorial
        {
            TramiteId = entity.Id,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = nuevo,
            Comentario = dto.Comentario?.Trim(),
            UsuarioCambio = currentUser ?? "system",
            FechaCambio = DateTime.UtcNow,
            CreatedBy = currentUser ?? "system"
        };
        await _uow.TramitesHistorial.AddAsync(historial);

        await _uow.SaveChangesAsync();

        var updated = await _uow.Tramites.GetByIdWithHistorialAsync(entity.Id);
        return new ResponsePost<TramiteResponseDto>(
            _mapper.Map<TramiteResponseDto>(updated),
            $"Estado cambiado a '{nuevo}' correctamente");
    }

    public async Task<ResponsePost<TramiteResponseDto>> AssignFuncionarioAsync(int id, TramiteAssignDto dto)
    {
        var entity = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        var func = await _uow.Usuarios.GetByIdAsync(dto.FuncionarioId)
            ?? throw new BusinessException($"El usuario con id {dto.FuncionarioId} no existe.");

        entity.FuncionarioId = dto.FuncionarioId;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _currentUser.Username;

        _uow.Tramites.Update(entity);
        await _uow.SaveChangesAsync();

        var updated = await _uow.Tramites.GetByIdWithHistorialAsync(entity.Id);
        return new ResponsePost<TramiteResponseDto>(
            _mapper.Map<TramiteResponseDto>(updated),
            $"Trámite asignado a '{func.NombreCompleto}'");
    }

    public async Task<ResponseGet<IEnumerable<TramiteHistorialDto>>> GetHistorialAsync(int id)
    {
        var exists = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        var entries = await _uow.TramitesHistorial.GetByTramiteIdAsync(id);
        return new ResponseGet<IEnumerable<TramiteHistorialDto>>(
            _mapper.Map<IEnumerable<TramiteHistorialDto>>(entries),
            "Historial obtenido");
    }

    public Task<ResponseGet<IEnumerable<TramiteHistorialDto>>> GetHistorialSimplifiedAsync(int id)
        => throw new NotImplementedException();

    public async Task<ResponseGet<IEnumerable<object>>> GetEstadosPermitidosAsync(int id)
    {
        var entity = await _uow.Tramites.GetByIdAsync(id)
            ?? throw new NotFoundException("Trámite", id);

        var permitidos = TramiteStateMachine.SiguientesPermitidos(entity.Estado)
            .Select(e => new { id = (int)e, nombre = e.ToString() });
        return new ResponseGet<IEnumerable<object>>(permitidos, "Estados permitidos");
    }

    public async Task<ResponseGet<TramiteEstadisticas>> GetEstadisticasAsync()
    {
        var data = await _uow.Tramites.GetEstadisticasAsync();
        return new ResponseGet<TramiteEstadisticas>(data, "Estadísticas obtenidas");
    }
}
