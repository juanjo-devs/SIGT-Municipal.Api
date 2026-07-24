using SIGT.Municipal.Core.Entities;

namespace SIGT.Municipal.Core.Interfaces;

public interface IUsuarioRepository : IGenericRepository<Usuario>
{
    Task<Usuario?> GetByUsernameAsync(string username);
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario?> GetByRefreshTokenAsync(string refreshToken);
}
