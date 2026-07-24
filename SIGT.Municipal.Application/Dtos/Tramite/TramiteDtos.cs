namespace SIGT.Municipal.Application.Dtos.Tramite;

public class TramiteCreateDto
{
    public int CiudadanoId { get; set; }
    public int Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Prioridad { get; set; } = 2;
    public string? Direccion { get; set; }
    public string? TelefonoContacto { get; set; }
}

public class TramiteUpdateDto
{
    public int Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public string? Direccion { get; set; }
    public string? TelefonoContacto { get; set; }
}

public class TramiteChangeStatusDto
{
    public int NuevoEstado { get; set; }
    public string? Comentario { get; set; }
}

public class TramiteAssignDto
{
    public int FuncionarioId { get; set; }
}

public class TramiteResponseDto
{
    public int Id { get; set; }
    public int CiudadanoId { get; set; }
    public string? CiudadanoNombre { get; set; }
    public string? CiudadanoCi { get; set; }
    public int? FuncionarioId { get; set; }
    public string? FuncionarioNombre { get; set; }
    public int Tipo { get; set; }
    public string? TipoNombre { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public int Estado { get; set; }
    public string? EstadoNombre { get; set; }
    public int Prioridad { get; set; }
    public string? PrioridadNombre { get; set; }
    public string? Direccion { get; set; }
    public string? TelefonoContacto { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<TramiteHistorialDto> Historial { get; set; } = Array.Empty<TramiteHistorialDto>();
}

public class TramiteTableDto
{
    public int Id { get; set; }
    public string? CiudadanoNombre { get; set; }
    public string? CiudadanoCi { get; set; }
    public int Tipo { get; set; }
    public string? TipoNombre { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public int Estado { get; set; }
    public string? EstadoNombre { get; set; }
    public int Prioridad { get; set; }
    public string? PrioridadNombre { get; set; }
    public bool IsActive { get; set; }
}

public class TramiteHistorialDto
{
    public int Id { get; set; }
    public int? EstadoAnterior { get; set; }
    public string? EstadoAnteriorNombre { get; set; }
    public int EstadoNuevo { get; set; }
    public string? EstadoNuevoNombre { get; set; }
    public string? Comentario { get; set; }
    public string? UsuarioCambio { get; set; }
    public DateTime FechaCambio { get; set; }
}
