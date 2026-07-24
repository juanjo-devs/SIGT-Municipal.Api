using Microsoft.EntityFrameworkCore;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Interfaces;
using SIGT.Municipal.Infrastructure.Context;
using SIGT.Municipal.Infrastructure.Context.Core;

namespace SIGT.Municipal.Infrastructure.Repositories;

public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context) { }

    public async Task<Usuario?> GetByUsernameAsync(string username)
        => await _dbSet.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<Usuario?> GetByEmailAsync(string email)
        => await _dbSet.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<Usuario?> GetByRefreshTokenAsync(string refreshToken)
        => await _dbSet.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
}
