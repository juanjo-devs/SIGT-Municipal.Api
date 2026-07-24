using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.Entities;

public class Tramite : AuditFields
{
    public int Id { get; set; }
    public int CiudadanoId { get; set; }
    public int? FuncionarioId { get; set; }
    public TipoTramite Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public EstadoTramite Estado { get; set; } = EstadoTramite.Registrado;
    public PrioridadTramite Prioridad { get; set; } = PrioridadTramite.Media;
    public string? Direccion { get; set; }
    public string? TelefonoContacto { get; set; }

    public Ciudadano? Ciudadano { get; set; }
    public ICollection<TramiteHistorial> Historial { get; set; } = new List<TramiteHistorial>();
}
