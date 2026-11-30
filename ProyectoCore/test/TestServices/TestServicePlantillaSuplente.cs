using Interfaces;
using Models;
using Services;

namespace TestServices
{
    public class TestServicePlantillaSuplente
    {
        [Fact]
        public void AgregarNoExigeIdGeneradoPorLaBase()
        {
            var servicio = new ServicePlantillaSuplente(new Repositorio());
            var relacion = servicio.Agregar(new PlantillaSuplente { IdPlantilla = 1, IdJugador = 2 });
            Assert.Equal(10, relacion.Id);
        }

        [Fact]
        public void AgregarRechazaPlantillaInvalida()
        {
            var servicio = new ServicePlantillaSuplente(new Repositorio());
            Assert.Throws<ArgumentException>(() => servicio.Agregar(new PlantillaSuplente { IdPlantilla = -1, IdJugador = 2 }));
        }

        private sealed class Repositorio : IRepoPlantillaSuplente
        {
            public PlantillaSuplente Agregar(PlantillaSuplente relacion) { relacion.Id = 10; return relacion; }
            public List<PlantillaSuplente> ObtenerTodos() => throw new NotImplementedException();
            public PlantillaSuplente? ObtenerPorId(int id) => throw new NotImplementedException();
            public List<Jugador> ObtenerSuplentesPlantilla(int id) => throw new NotImplementedException();
            public bool Eliminar(int id) => throw new NotImplementedException();
        }
    }
}