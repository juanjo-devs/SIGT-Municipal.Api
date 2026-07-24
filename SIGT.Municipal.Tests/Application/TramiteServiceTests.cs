using System.Linq.Expressions;
using AutoMapper;
using Moq;
using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Application.Services;
using SIGT.Municipal.Core.Entities;
using SIGT.Municipal.Core.Enums;
using SIGT.Municipal.Core.Exceptions;
using SIGT.Municipal.Core.Interfaces;
using Xunit;

namespace SIGT.Municipal.Tests.Application;

public class TramiteServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly IMapper _mapper;

    public TramiteServiceTests()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile<SIGT.Municipal.Application.Mappings.TramiteMappingProfile>());
        _mapper = cfg.CreateMapper();
    }

    private TramiteService BuildSut() =>
        new(_uow.Object, _mapper, _currentUser.Object);

    [Fact]
    public async Task ChangeStatus_TransicionInvalida_lanzaBusinessException()
    {
        var tramite = new Tramite
        {
            Id = 1,
            Estado = EstadoTramite.Registrado,
            Prioridad = PrioridadTramite.Media,
            Tipo = TipoTramite.AlumbradoPublico,
            Descripcion = "Demo",
            FechaRegistro = DateTime.UtcNow,
            IsActive = true
        };
        _uow.Setup(x => x.Tramites.GetByIdAsync(1, It.IsAny<Expression<Func<Tramite, object?>>[]>()))
            .ReturnsAsync(tramite);

        var sut = BuildSut();
        var dto = new TramiteChangeStatusDto { NuevoEstado = (int)EstadoTramite.EnProceso };

        await Assert.ThrowsAsync<BusinessException>(() => sut.ChangeStatusAsync(1, dto, "tester"));
    }

    [Fact]
    public async Task Update_EstadoFinal_lanzaBusinessException()
    {
        var tramite = new Tramite
        {
            Id = 2, Estado = EstadoTramite.Resuelto, Prioridad = PrioridadTramite.Media,
            Tipo = TipoTramite.AlumbradoPublico, Descripcion = "Demo",
            FechaRegistro = DateTime.UtcNow, IsActive = true
        };
        _uow.Setup(x => x.Tramites.GetByIdAsync(2, It.IsAny<Expression<Func<Tramite, object?>>[]>()))
            .ReturnsAsync(tramite);

        var sut = BuildSut();
        var dto = new TramiteUpdateDto { Tipo = 1, Descripcion = "Editar", Prioridad = 1 };

        await Assert.ThrowsAsync<BusinessException>(() => sut.UpdateAsync(2, dto, "tester"));
    }

    [Fact]
    public async Task ChangeStatus_TransicionValida_devuelvePost()
    {
        var tramite = new Tramite
        {
            Id = 3, Estado = EstadoTramite.EnRevision, Prioridad = PrioridadTramite.Media,
            Tipo = TipoTramite.AlumbradoPublico, Descripcion = "Demo",
            FechaRegistro = DateTime.UtcNow, IsActive = true,
            Historial = new List<TramiteHistorial>()
        };
        _uow.Setup(x => x.Tramites.GetByIdAsync(3, It.IsAny<Expression<Func<Tramite, object?>>[]>()))
            .ReturnsAsync(tramite);
        _uow.Setup(x => x.Tramites.GetByIdWithHistorialAsync(3))
            .ReturnsAsync(tramite);
        _uow.Setup(x => x.TramitesHistorial.AddAsync(It.IsAny<TramiteHistorial>()))
            .Returns(Task.CompletedTask);

        var sut = BuildSut();
        var dto = new TramiteChangeStatusDto { NuevoEstado = (int)EstadoTramite.EnProceso, Comentario = "ok" };

        var result = await sut.ChangeStatusAsync(3, dto, "tester");

        Assert.True(result.Succeeded);
        Assert.Equal(EstadoTramite.EnProceso, tramite.Estado);
        Assert.Equal("tester", tramite.UpdatedBy);
    }
}
