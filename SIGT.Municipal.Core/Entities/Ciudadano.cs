using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.Entities;

public class Ciudadano : AuditFields
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }

    public ICollection<Tramite> Tramites { get; set; } = new List<Tramite>();
}
