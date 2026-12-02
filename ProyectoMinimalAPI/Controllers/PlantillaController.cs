using System;
using System.Globalization;
using Dapper;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using dto;
using MySqlConnector;
using Repositories;


namespace Controllers
{
    [ApiController]
    [Route("api/plantillas")]
    public class PlantillaController : ControllerBase
    {
        private readonly ServicePlantilla _service;
        private readonly ServiceUsuario _usuarios;
        private readonly ServiceJugador _jugadores;
        private readonly ServicePlantillaTitular _titulares;
        private readonly ServicePlantillaSuplente _suplentes;
        private readonly ServicePuntuacion _puntuaciones;
        private readonly DBConnection _conexion;

        public PlantillaController(ServicePlantilla servicePlantilla, ServiceUsuario usuarios, ServiceJugador jugadores,
            ServicePlantillaTitular titulares, ServicePlantillaSuplente suplentes, ServicePuntuacion puntuaciones,
            DBConnection conexion)
        {
            _service = servicePlantilla;
            _usuarios = usuarios;
            _jugadores = jugadores;
            _titulares = titulares;
            _suplentes = suplentes;
            _puntuaciones = puntuaciones;
            _conexion = conexion;
        }

        [HttpPost("/api/usuarios/{id:int}/plantillas")]
        public IActionResult Agregar(int id, CrearPlantillaDTO solicitud)
        {
            if (id <= 0 || id > ushort.MaxValue || _usuarios.ObtenerPorId((ushort)id) == null)
                return NotFound();
            if (!solicitud.EsValida())
                return BadRequest("La fecha debe ser una jornada de 1 a 49.");

            try
            {
                var nuevaPlantilla = _service.Agregar(solicitud.AModelo((ushort)id));
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevaPlantilla.Id }, new PlantillaDTO(nuevaPlantilla));
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return NotFound("El usuario no existe.");
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            try
            {
                var plantillas = _service.ObtenerTodos();
                return Ok(plantillas.Select(p => new PlantillaDTO(p)).ToList());
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("usuario/{id}")]
        public IActionResult ObtenerPorIdUsuario(ushort id)
        {
            try
            {
                var plantilla = _service.ObtenerPorIdUsuario(id);
                if (plantilla == null)
                {
                    return NotFound();
                }

                return Ok(new PlantillaDTO(plantilla));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("/api/usuarios/{id:int}/plantillas")]
        public IActionResult ObtenerPlantillasDeUsuario(int id)
        {
            if (id <= 0 || id > ushort.MaxValue || _usuarios.ObtenerPorId((ushort)id) == null)
                return NotFound("El usuario no existe.");

            return Ok(_service.ObtenerTodos().Where(p => p.IdUsuario == id)
                .Select(p => new PlantillaDTO(p)).ToList());
        }

        [HttpGet("{id:int}/validez")]
        public IActionResult ObtenerValidez(int id)
        {
            var plantilla = _service.ObtenerPorId(id);
            if (plantilla == null)
                return NotFound("La plantilla no existe.");

            plantilla.Titulares.AddRange(_titulares.ObtenerTitularesPlantilla(id));
            plantilla.Suplentes.AddRange(_suplentes.ObtenerSuplentesPlantilla(id));

            return Ok(new
            {
                presupuesto = plantilla.ObtenerPresupuesto(),
                presupuestoMaximo = plantilla.PresupuestoMaximo,
                presupuestoValido = plantilla.PresupuestoValido(),
                cantidadJugadoresValida = plantilla.CantidadJugadoresValida(),
                formacionTitularValida = plantilla.FormacionTitularValida(),
                valida = plantilla.EsValida()
            });
        }

        // La fecha llega como texto para poder responder 400 con un mensaje propio si no es una jornada.
        // Se comprueba primero que la plantilla exista (404) y después la fecha (400).
        [HttpGet("{id:int}/puntaje/{fecha}")]
        public IActionResult ObtenerPuntajePorFecha(int id, string fecha)
        {
            var plantilla = _service.ObtenerPorId(id);
            if (plantilla == null)
                return NotFound("La plantilla no existe.");

            if (!byte.TryParse(fecha, NumberStyles.None, CultureInfo.InvariantCulture, out byte jornada) || jornada == 0 || jornada >= 50)
                return BadRequest("La fecha debe ser una jornada de 1 a 49.");

            var puntuaciones = _puntuaciones.ObtenerPorFecha(jornada);
            if (puntuaciones.Count == 0)
                return BadRequest("No hay puntuaciones registradas para esa fecha.");

            plantilla.Titulares.AddRange(_titulares.ObtenerTitularesPlantilla(id));
            return Ok(new { fecha = jornada, puntaje = plantilla.PuntajeFecha(jornada, puntuaciones) });
        }

        // El jugador se agrega como titular o suplente según la condición enviada, por eso este
        // método vive acá y no en PlantillaTitularController ni PlantillaSuplenteController.
        [HttpPost("{id:int}/jugadores")]
        public IActionResult AgregarJugador(int id, IntegrarJugadorDTO solicitud)
        {
            int? jugadorId = solicitud.ObtenerIdJugador();
            bool? titular = solicitud.ObtenerTitular();
            if (jugadorId is null or <= 0 || titular == null)
                return BadRequest("Se requieren jugador y condición de titular.");
            if (jugadorId > ushort.MaxValue || _jugadores.ObtenerPorId((ushort)jugadorId.Value) == null || _service.ObtenerPorId(id) == null)
                return NotFound("La plantilla o el futbolista no existe.");

            try
            {
                if (titular.Value)
                    _titulares.Agregar(new PlantillaTitular { IdPlantilla = id, IdJugador = (ushort)jugadorId.Value });
                else
                    _suplentes.Agregar(new PlantillaSuplente { IdPlantilla = id, IdJugador = (ushort)jugadorId.Value });
                return RespuestaPlantilla(id);
            }
            catch (MySqlException ex) when (ex.Number == 1062 || ex.Number == 1644)
            {
                return Conflict(ex.Number == 1062 ? "El jugador ya pertenece a la plantilla." : ex.Message);
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return NotFound("La plantilla o el futbolista no existe.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Mueve un jugador entre titulares y suplentes. Borrar e insertar se hacen en una transacción
        // (todo o nada) y se bloquea la plantilla con FOR UPDATE para que dos pedidos simultáneos no se pisen.
        [HttpPut("{id:int}/jugadores/{futbolistaId:int}")]
        public IActionResult CambiarCondicion(int id, int futbolistaId, CambiarCondicionDTO solicitud)
        {
            if (solicitud.Titular == null)
                return BadRequest("Debe indicar la condición de titular.");
            if (id <= 0 || futbolistaId <= 0 || futbolistaId > ushort.MaxValue)
                return NotFound();

            using var db = _conexion.CrearConexion();
            db.Open();
            using var transaccion = db.BeginTransaction();
            var existe = db.QuerySingleOrDefault<int?>("SELECT Id FROM Plantilla WHERE Id = @id FOR UPDATE", new { id }, transaccion);
            if (existe == null)
                return NotFound();
            var actualTitular = db.QuerySingleOrDefault<int?>("SELECT Id FROM PlantillaTitular WHERE IdPlantilla = @id AND IdJugador = @jugador", new { id, jugador = futbolistaId }, transaccion);
            var actualSuplente = db.QuerySingleOrDefault<int?>("SELECT Id FROM PlantillaSuplente WHERE IdPlantilla = @id AND IdJugador = @jugador", new { id, jugador = futbolistaId }, transaccion);
            if (actualTitular == null && actualSuplente == null)
                return NotFound();

            try
            {
                if (solicitud.Titular.Value && actualSuplente.HasValue)
                {
                    db.Execute("DELETE FROM PlantillaSuplente WHERE Id = @id", new { id = actualSuplente }, transaccion);
                    db.Execute("INSERT INTO PlantillaTitular (IdPlantilla, IdJugador) VALUES (@id, @jugador)", new { id, jugador = futbolistaId }, transaccion);
                }
                else if (!solicitud.Titular.Value && actualTitular.HasValue)
                {
                    db.Execute("DELETE FROM PlantillaTitular WHERE Id = @id", new { id = actualTitular }, transaccion);
                    db.Execute("INSERT INTO PlantillaSuplente (IdPlantilla, IdJugador) VALUES (@id, @jugador)", new { id, jugador = futbolistaId }, transaccion);
                }
                transaccion.Commit();
                return RespuestaPlantilla(id);
            }
            catch (MySqlException ex) when (ex.Number == 1062 || ex.Number == 1644)
            {
                transaccion.Rollback();
                return Conflict(ex.Message);
            }
        }

        private IActionResult RespuestaPlantilla(int id)
        {
            var plantilla = _service.ObtenerPorId(id);
            if (plantilla == null)
                return NotFound();

            return Ok(new
            {
                plantilla.Id,
                plantilla.IdUsuario,
                titulares = _titulares.ObtenerTitularesPlantilla(id).Select(j => new JugadorDTO(j)),
                suplentes = _suplentes.ObtenerSuplentesPlantilla(id).Select(j => new JugadorDTO(j))
            });
        }

        [HttpGet("fecha/{fecha}")]
        public IActionResult ObtenerPorFecha(byte fecha)
        {
            try
            {
                var plantilla = _service.ObtenerPorFecha(fecha);
                if (plantilla == null)
                {
                    return NotFound();
                }
                return Ok(new PlantillaDTO(plantilla));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("nombre/{nombre}")]
        public IActionResult ObtenerPorNombre(string nombre)
        {
            try
            {
                var plantilla = _service.ObtenerPorNombre(nombre);
                if (plantilla == null)
                {
                    return NotFound();
                }
                return Ok(new PlantillaDTO(plantilla));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            try
            {
                var plantilla = _service.ObtenerPorId(id);
                if (plantilla == null)
                {
                    return NotFound();
                }
                return Ok(new PlantillaDTO(plantilla));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}/jugadores")]
        public IActionResult ObtenerJugadoresPorPlantilla(int id)
        {
            try
            {
                var jugadores = _service.ObtenerJugadoresPorPlantilla(id);
                return Ok(jugadores.Select(j => new JugadorDTO(j)).ToList());
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}/calificacion")]
        public ActionResult<decimal> ObtenerCalificacionPlantilla(int id)
        {
            try
            {
                var calificacion = _service.ObtenerCalificacionPlantilla(id);
                return Ok(calificacion);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var eliminado = _service.Eliminar(id);
                if (!eliminado)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }
    }
}