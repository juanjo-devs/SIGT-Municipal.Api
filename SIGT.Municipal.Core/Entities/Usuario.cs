using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.Entities;

public class Usuario : AuditFields
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public UserRole Rol { get; set; } = UserRole.Funcionario;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}

public enum UserRole
{
    Admin = 1,
    Funcionario = 2
}
