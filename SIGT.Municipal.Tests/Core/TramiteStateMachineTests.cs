using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Helpers;
using Xunit;

namespace SIGT.Municipal.Tests.Core;

public class TramiteStateMachineTests
{
    [Theory]
    [InlineData(EstadoTramite.Registrado, EstadoTramite.EnRevision, true)]
    [InlineData(EstadoTramite.Registrado, EstadoTramite.Rechazado, true)]
    [InlineData(EstadoTramite.Registrado, EstadoTramite.EnProceso, false)]
    [InlineData(EstadoTramite.Registrado, EstadoTramite.Resuelto, false)]
    [InlineData(EstadoTramite.EnRevision, EstadoTramite.EnProceso, true)]
    [InlineData(EstadoTramite.EnRevision, EstadoTramite.Rechazado, true)]
    [InlineData(EstadoTramite.EnRevision, EstadoTramite.Registrado, false)]
    [InlineData(EstadoTramite.EnRevision, EstadoTramite.Resuelto, false)]
    [InlineData(EstadoTramite.EnProceso, EstadoTramite.Resuelto, true)]
    [InlineData(EstadoTramite.EnProceso, EstadoTramite.Rechazado, true)]
    [InlineData(EstadoTramite.EnProceso, EstadoTramite.Registrado, false)]
    [InlineData(EstadoTramite.EnProceso, EstadoTramite.EnRevision, false)]
    [InlineData(EstadoTramite.Resuelto, EstadoTramite.EnProceso, false)]
    [InlineData(EstadoTramite.Resuelto, EstadoTramite.Rechazado, false)]
    [InlineData(EstadoTramite.Resuelto, EstadoTramite.Registrado, false)]
    [InlineData(EstadoTramite.Rechazado, EstadoTramite.Registrado, false)]
    [InlineData(EstadoTramite.Rechazado, EstadoTramite.EnRevision, false)]
    [InlineData(EstadoTramite.Rechazado, EstadoTramite.EnProceso, false)]
    [InlineData(EstadoTramite.Rechazado, EstadoTramite.Resuelto, false)]
    public void PuedeTransicionar_retorna_esperado(EstadoTramite desde, EstadoTramite hacia, bool esperado)
    {
        Assert.Equal(esperado, TramiteStateMachine.PuedeTransicionar(desde, hacia));
    }

    [Fact]
    public void EsEstadoFinal_Resuelto_esFinal()
    {
        Assert.True(TramiteStateMachine.EsEstadoFinal(EstadoTramite.Resuelto));
    }

    [Fact]
    public void EsEstadoFinal_Rechazado_esFinal()
    {
        Assert.True(TramiteStateMachine.EsEstadoFinal(EstadoTramite.Rechazado));
    }

    [Theory]
    [InlineData(EstadoTramite.Registrado)]
    [InlineData(EstadoTramite.EnRevision)]
    [InlineData(EstadoTramite.EnProceso)]
    public void EsEstadoFinal_estadosNoFinales_retornaFalse(EstadoTramite estado)
    {
        Assert.False(TramiteStateMachine.EsEstadoFinal(estado));
    }

    [Fact]
    public void ValidarTransicion_mismoEstado_lanzaExcepcion()
    {
        var ex = Assert.Throws<BusinessException>(() =>
            TramiteStateMachine.ValidarTransicion(EstadoTramite.Registrado, EstadoTramite.Registrado));

        Assert.Contains("redundantes", ex.Message);
    }

    [Fact]
    public void ValidarTransicion_desdeFinal_lanzaExcepcion()
    {
        var ex = Assert.Throws<BusinessException>(() =>
            TramiteStateMachine.ValidarTransicion(EstadoTramite.Resuelto, EstadoTramite.EnProceso));

        Assert.Contains("final", ex.Message);
    }

    [Fact]
    public void ValidarTransicion_saltoInvalido_lanzaExcepcion()
    {
        var ex = Assert.Throws<BusinessException>(() =>
            TramiteStateMachine.ValidarTransicion(EstadoTramite.Registrado, EstadoTramite.EnProceso));

        Assert.Contains("no permitida", ex.Message);
    }

    [Fact]
    public void ValidarTransicion_flujoCompleto_noLanza()
    {
        TramiteStateMachine.ValidarTransicion(EstadoTramite.Registrado, EstadoTramite.EnRevision);
        TramiteStateMachine.ValidarTransicion(EstadoTramite.EnRevision, EstadoTramite.EnProceso);
        TramiteStateMachine.ValidarTransicion(EstadoTramite.EnProceso, EstadoTramite.Resuelto);
    }

    [Fact]
    public void SiguientesPermitidos_Resuelto_sinTransiciones()
    {
        var next = TramiteStateMachine.SiguientesPermitidos(EstadoTramite.Resuelto);
        Assert.Empty(next);
    }

    [Fact]
    public void SiguientesPermitidos_Registrado_retornaDos()
    {
        var next = TramiteStateMachine.SiguientesPermitidos(EstadoTramite.Registrado);
        Assert.Equal(2, next.Count);
        Assert.Contains(EstadoTramite.EnRevision, next);
        Assert.Contains(EstadoTramite.Rechazado, next);
    }
}
