using Interfaces;
using Models;
using Services;

namespace TestServices
{
    public class TestServicePlantillaTitular
    {
        [Fact]
        public void AgregarNoExigeIdGeneradoPorLaBase()
        {
            var servicio = new ServicePlantillaTitular(new Repositorio());
            var relacion = servicio.Agregar(new PlantillaTitular { IdPlantilla = 1, IdJugador = 2 });
            Assert.Equal(10, relacion.Id);
        }

        [Fact]
        public void AgregarRechazaPlantillaInvalida()
        {
            var servicio = new ServicePlantillaTitular(new Repositorio());
            Assert.Throws<ArgumentException>(() => servicio.Agregar(new PlantillaTitular { IdPlantilla = -1, IdJugador = 2 }));
        }

        private sealed class Repositorio : IRepoPlantillaTitular
        {
            public PlantillaTitular Agregar(PlantillaTitular relacion) { relacion.Id = 10; return relacion; }
            public List<PlantillaTitular> ObtenerTodos() => throw new NotImplementedException();
            public PlantillaTitular? ObtenerPorId(int id) => throw new NotImplementedException();
            public List<Jugador> ObtenerTitularesPlantilla(int id) => throw new NotImplementedException();
            public bool Eliminar(int id) => throw new NotImplementedException();
        }
    }
}