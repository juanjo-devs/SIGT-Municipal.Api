using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Exceptions;

namespace SIGT.Municipal.Core.Helpers;

/// <summary>
/// Define y valida las transiciones permitidas entre estados de un trámite.
/// Reglas de negocio clave para la prueba técnica.
/// </summary>
public static class TramiteStateMachine
{
    private static readonly Dictionary<EstadoTramite, HashSet<EstadoTramite>> Transitions = new()
    {
        [EstadoTramite.Registrado] = new() { EstadoTramite.EnRevision, EstadoTramite.Rechazado },
        [EstadoTramite.EnRevision] = new() { EstadoTramite.EnProceso, EstadoTramite.Rechazado },
        [EstadoTramite.EnProceso] = new() { EstadoTramite.Resuelto, EstadoTramite.Rechazado },
        [EstadoTramite.Resuelto] = new(),
        [EstadoTramite.Rechazado] = new()
    };

    public static IReadOnlyCollection<EstadoTramite> EstadosFinales { get; } =
        new[] { EstadoTramite.Resuelto, EstadoTramite.Rechazado };

    public static bool EsEstadoFinal(EstadoTramite estado) => EstadosFinales.Contains(estado);

    public static bool PuedeTransicionar(EstadoTramite desde, EstadoTramite hacia)
        => Transitions.TryGetValue(desde, out var allowed) && allowed.Contains(hacia);

    public static IReadOnlyCollection<EstadoTramite> SiguientesPermitidos(EstadoTramite desde)
        => Transitions.TryGetValue(desde, out var allowed) ? allowed : Array.Empty<EstadoTramite>();

    /// <summary>
    /// Valida la transición. Lanza <see cref="BusinessException"/> si no es válida.
    /// </summary>
    public static void ValidarTransicion(EstadoTramite desde, EstadoTramite hacia)
    {
        if (desde == hacia)
            throw new BusinessException(
                $"El trámite ya se encuentra en el estado '{desde}'. No se permiten cambios redundantes.");

        if (EsEstadoFinal(desde))
            throw new BusinessException(
                $"El estado '{desde}' es final y no admite transiciones. Si requiere reabrirlo, cree un nuevo trámite.");

        if (!PuedeTransicionar(desde, hacia))
            throw new BusinessException(
                $"Transición no permitida: '{desde}' → '{hacia}'. " +
                $"Estados válidos desde '{desde}': {string.Join(", ", SiguientesPermitidos(desde))}.");
    }
}
