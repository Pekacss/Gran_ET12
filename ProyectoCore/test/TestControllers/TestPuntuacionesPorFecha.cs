using Controllers;
using dto;
using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models;
using Services;
using System.Text.Json;

namespace TestControllers;

public class TestPuntuacionesPorFecha
{
    [Fact]
    public void SinPuntuacionesLaJornadaDevuelveBadRequest()
    {
        var puntuaciones = new PuntuacionesFake();
        var controlador = CrearControlador(puntuaciones);

        var resultado = Assert.IsType<BadRequestObjectResult>(controlador.ObtenerPuntajePorFecha(1, "4"));
        Assert.IsType<string>(resultado.Value);
        Assert.IsType<BadRequestObjectResult>(new PuntuacionController(new ServicePuntuacion(puntuaciones), null!)
            .ObtenerPorFecha(4));
    }

    [Fact]
    public void ConPuntuacionesSoloSumaTitularesYPermiteCero()
    {
        var puntuaciones = new PuntuacionesFake();
        var controlador = CrearControlador(puntuaciones);
        puntuaciones.Datos.Add(new Puntuacion { Fecha = 4, IdJugador = 2, Puntaje = 7 });

        var sinTitulares = Assert.IsType<OkObjectResult>(controlador.ObtenerPuntajePorFecha(1, "4"));
        Assert.Equal(0m, sinTitulares.Value!.GetType().GetProperty("puntaje")!.GetValue(sinTitulares.Value));

        puntuaciones.Datos.Add(new Puntuacion { Fecha = 4, IdJugador = 1, Puntaje = 8.5m });
        var conTitular = Assert.IsType<OkObjectResult>(controlador.ObtenerPuntajePorFecha(1, "4"));
        Assert.Equal(8.5m, conTitular.Value!.GetType().GetProperty("puntaje")!.GetValue(conTitular.Value));
        Assert.IsType<OkObjectResult>(new PuntuacionController(new ServicePuntuacion(puntuaciones), null!)
            .ObtenerPorFecha(4));
    }

    [Fact]
    public void PuntajeDistinguePlantillaInexistenteYFechaInvalida()
    {
        var controlador = CrearControlador(new PuntuacionesFake());
        Assert.IsType<NotFoundObjectResult>(controlador.ObtenerPuntajePorFecha(2, "4"));
        Assert.IsType<BadRequestObjectResult>(controlador.ObtenerPuntajePorFecha(1, "50"));
        Assert.IsType<BadRequestObjectResult>(controlador.ObtenerPuntajePorFecha(1, "fecha-invalida"));
    }

    [Fact]
    public void CrearPlantillaNoSolicitaPresupuestoYValidaJornada()
    {
        var dto = JsonSerializer.Deserialize<CrearPlantillaDTO>(
            """{"fecha":1,"nombre":"Equipo"}""", new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.True(dto.EsValida());
        Assert.Equal(Plantilla.PresupuestoMaximoPredeterminado, dto.AModelo(1).PresupuestoMaximo);
        Assert.False(new CrearPlantillaDTO(0, null).EsValida());
        Assert.False(new CrearPlantillaDTO(50, null).EsValida());
        Assert.False(new CrearPlantillaDTO(null, null).EsValida());
    }

    private static PlantillaController CrearControlador(PuntuacionesFake puntuaciones) =>
        new(new ServicePlantilla(new PlantillaFake()), null!, null!,
            new ServicePlantillaTitular(new TitularesFake()), null!,
            new ServicePuntuacion(puntuaciones), null!);

    private sealed class PlantillaFake : IRepoPlantilla
    {
        public Plantilla? ObtenerPorId(int id) => id == 1 ? new Plantilla { Id = id } : null;
        public List<Plantilla> ObtenerTodos() => throw new NotImplementedException();
        public Plantilla? ObtenerPorIdUsuario(ushort id) => throw new NotImplementedException();
        public Plantilla? ObtenerPorFecha(byte fecha) => throw new NotImplementedException();
        public Plantilla? ObtenerPorNombre(string nombre) => throw new NotImplementedException();
        public List<Jugador> ObtenerJugadoresPorPlantilla(int id) => throw new NotImplementedException();
        public decimal ObtenerCalificacionPlantilla(int id) => throw new NotImplementedException();
        public Plantilla Agregar(Plantilla plantilla) => throw new NotImplementedException();
        public bool Eliminar(int id) => throw new NotImplementedException();
    }

    private sealed class TitularesFake : IRepoPlantillaTitular
    {
        public List<Jugador> ObtenerTitularesPlantilla(int id) => [new Jugador { Id = 1 }];
        public List<PlantillaTitular> ObtenerTodos() => throw new NotImplementedException();
        public PlantillaTitular? ObtenerPorId(int id) => throw new NotImplementedException();
        public PlantillaTitular Agregar(PlantillaTitular plantillaTitular) => throw new NotImplementedException();
        public bool Eliminar(int id) => throw new NotImplementedException();
    }

    private sealed class PuntuacionesFake : IRepoPuntuacion
    {
        public List<Puntuacion> Datos { get; } = [];
        public List<Puntuacion> ObtenerPorFecha(byte fecha) => Datos.Where(p => p.Fecha == fecha).ToList();
        public List<Puntuacion> ObtenerTodos() => throw new NotImplementedException();
        public List<Puntuacion> ObtenerPorJugador(ushort id) => throw new NotImplementedException();
        public Puntuacion? ObtenerPorFechaJugador(byte fecha, ushort id) => throw new NotImplementedException();
        public Puntuacion Agregar(Puntuacion puntuacion) => throw new NotImplementedException();
        public bool Eliminar(byte fecha, ushort idJugador) => throw new NotImplementedException();
    }
}
