using Models;
using Repositories;
using MySqlConnector;
using Xunit;

namespace TestRepositories
{
	public class TestRepoPuntuacion : TestRepoBase
	{
		[Fact]
		public void PuedeConsultarAgregarYEliminarPorClaveCompuesta()
		{
			RepoPuntuacion repositorio = new RepoPuntuacion(_conexion);
			Puntuacion puntuacion = new Puntuacion { Fecha = 49, IdJugador = 1, Puntaje = 9.5m, Comentario = "Gol y asistencia" };
			try
			{
				repositorio.Agregar(puntuacion);

				Assert.Contains(repositorio.ObtenerTodos(), encontrada => encontrada.Fecha == 49 && encontrada.IdJugador == 1);
				Assert.Contains(repositorio.ObtenerPorFecha(49), encontrada => encontrada.IdJugador == 1);
				Assert.Contains(repositorio.ObtenerPorJugador(1), encontrada => encontrada.Fecha == 49);
				Assert.Equal(9.5m, repositorio.ObtenerPorFechaJugador(49, 1)!.Puntaje);
				Assert.Equal("Gol y asistencia", repositorio.ObtenerPorFechaJugador(49, 1)!.Comentario);
				Assert.Equal(1062, Assert.Throws<MySqlException>(() => repositorio.Agregar(puntuacion)).Number);
			}
			finally
			{
				repositorio.Eliminar(49, 1);
			}

			Assert.Null(repositorio.ObtenerPorFechaJugador(49, 1));
		}
	}
}
