namespace SIGT.Municipal.Application.Dtos.Ciudadano;

public class CiudadanoCreateDto
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
}

public class CiudadanoResponseDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Ci { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
}
