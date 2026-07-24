using AutoMapper;
using SIGT.Municipal.Application.Dtos.Ciudadano;
using SIGT.Municipal.Application.Interfaces;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Entities.CustomEntities;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Interfaces;

namespace SIGT.Municipal.Application.Services;

public class CiudadanoService : ICiudadanoService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CiudadanoService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ResponseGetPagination<IEnumerable<CiudadanoResponseDto>>> GetPagedAsync(int page = 1, int size = 50, string? search = null)
    {
        var filter = new Core.QueryFilters.PaginationQueryFilter { PageNumber = page, PageSize = size };
        System.Linq.Expressions.Expression<Func<Ciudadano, bool>>? pred = null;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            pred = c => c.NombreCompleto.ToLower().Contains(s) || c.Ci.Contains(s);
        }
        var (items, total) = await _uow.Ciudadanos.GetPagedAsync(filter, pred);
        var dtos = _mapper.Map<IEnumerable<CiudadanoResponseDto>>(items);
        var pagination = Pagination.Create(page, size, total);
        return ResponseGetPagination<IEnumerable<CiudadanoResponseDto>>.Ok(dtos, pagination, "Listado de ciudadanos");
    }

    public async Task<ResponseGet<CiudadanoResponseDto>> GetByIdAsync(int id)
    {
        var c = await _uow.Ciudadanos.GetByIdAsync(id) ?? throw new NotFoundException("Ciudadano", id);
        return new ResponseGet<CiudadanoResponseDto>(_mapper.Map<CiudadanoResponseDto>(c), "OK");
    }

    public async Task<ResponsePost<CiudadanoResponseDto>> CreateAsync(CiudadanoCreateDto dto, string? currentUser)
    {
        var existing = await _uow.Ciudadanos.GetByCiAsync(dto.Ci);
        if (existing != null)
            throw new BusinessException($"Ya existe un ciudadano con CI '{dto.Ci}'.");

        var entity = new Ciudadano
        {
            NombreCompleto = dto.NombreCompleto.Trim(),
            Ci = dto.Ci.Trim(),
            Telefono = dto.Telefono?.Trim(),
            Email = dto.Email?.Trim(),
            Direccion = dto.Direccion?.Trim(),
            CreatedBy = currentUser
        };
        await _uow.Ciudadanos.AddAsync(entity);
        await _uow.SaveChangesAsync();

        var created = await _uow.Ciudadanos.GetByIdAsync(entity.Id);
        return new ResponsePost<CiudadanoResponseDto>(_mapper.Map<CiudadanoResponseDto>(created), "Ciudadano creado");
    }

    public async Task<ResponsePost<CiudadanoResponseDto>> UpdateAsync(int id, CiudadanoCreateDto dto, string? currentUser)
    {
        var c = await _uow.Ciudadanos.GetByIdAsync(id) ?? throw new NotFoundException("Ciudadano", id);
        c.NombreCompleto = dto.NombreCompleto.Trim();
        c.Ci = dto.Ci.Trim();
        c.Telefono = dto.Telefono?.Trim();
        c.Email = dto.Email?.Trim();
        c.Direccion = dto.Direccion?.Trim();
        c.UpdatedAt = DateTime.UtcNow;
        c.UpdatedBy = currentUser;
        _uow.Ciudadanos.Update(c);
        await _uow.SaveChangesAsync();
        return new ResponsePost<CiudadanoResponseDto>(_mapper.Map<CiudadanoResponseDto>(c), "Ciudadano actualizado");
    }

    public async Task<ResponsePost<object>> SoftDeleteAsync(int id, string? currentUser)
    {
        var c = await _uow.Ciudadanos.GetByIdAsync(id) ?? throw new NotFoundException("Ciudadano", id);
        c.IsActive = false;
        c.UpdatedAt = DateTime.UtcNow;
        c.UpdatedBy = currentUser;
        _uow.Ciudadanos.Update(c);
        await _uow.SaveChangesAsync();
        return new ResponsePost<object>(new { id, isActive = false }, "Ciudadano eliminado");
    }

    public async Task<ResponseGet<CiudadanoResponseDto>> GetByCiAsync(string ci)
    {
        var c = await _uow.Ciudadanos.GetByCiAsync(ci) ?? throw new NotFoundException("Ciudadano", ci);
        return new ResponseGet<CiudadanoResponseDto>(_mapper.Map<CiudadanoResponseDto>(c), "OK");
    }
}
