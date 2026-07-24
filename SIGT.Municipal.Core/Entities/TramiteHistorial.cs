using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.Entities;

public class TramiteHistorial : AuditFields
{
    public int Id { get; set; }
    public int TramiteId { get; set; }
    public EstadoTramite? EstadoAnterior { get; set; }
    public EstadoTramite EstadoNuevo { get; set; }
    public string? Comentario { get; set; }
    public string? UsuarioCambio { get; set; }
    public DateTime FechaCambio { get; set; }

    public Tramite? Tramite { get; set; }
}
