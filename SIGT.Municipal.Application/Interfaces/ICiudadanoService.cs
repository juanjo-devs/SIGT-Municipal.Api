using SIGT.Municipal.Application.Dtos.Ciudadano;
using SIGT.Municipal.Core.Entities.CustomEntities;

namespace SIGT.Municipal.Application.Interfaces;

public interface ICiudadanoService
{
    Task<ResponseGetPagination<IEnumerable<CiudadanoResponseDto>>> GetPagedAsync(int page = 1, int size = 50, string? search = null);
    Task<ResponseGet<CiudadanoResponseDto>> GetByIdAsync(int id);
    Task<ResponsePost<CiudadanoResponseDto>> CreateAsync(CiudadanoCreateDto dto, string? currentUser);
    Task<ResponsePost<CiudadanoResponseDto>> UpdateAsync(int id, CiudadanoCreateDto dto, string? currentUser);
    Task<ResponsePost<object>> SoftDeleteAsync(int id, string? currentUser);
    Task<ResponseGet<CiudadanoResponseDto>> GetByCiAsync(string ci);
}
