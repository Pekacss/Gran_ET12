using System;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using dto;
using MySqlConnector;


namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlantillaController : ControllerBase
    {
        private readonly ServicePlantilla _service;
        private readonly ServiceUsuario _usuarios;
        private readonly ServicePlantillaTitular _titulares;
        private readonly ServicePlantillaSuplente _suplentes;
        private readonly ServicePuntuacion _puntuaciones;

        public PlantillaController(ServicePlantilla servicePlantilla, ServiceUsuario usuarios,
            ServicePlantillaTitular titulares, ServicePlantillaSuplente suplentes, ServicePuntuacion puntuaciones)
        {
            _service = servicePlantilla;
            _usuarios = usuarios;
            _titulares = titulares;
            _suplentes = suplentes;
            _puntuaciones = puntuaciones;
        }

        [HttpPost]
        public IActionResult Agregar(PlantillaDTO plantillaDTO)
        {
            try
            {
                var nuevaPlantilla = _service.Agregar(plantillaDTO.AModelo());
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

        [HttpGet("usuario/{id}/todas")]
        public IActionResult ObtenerTodasPorUsuario(ushort id)
        {
            if (_usuarios.ObtenerPorId(id) == null)
                return NotFound("El usuario no existe.");

            return Ok(_service.ObtenerTodos().Where(p => p.IdUsuario == id).Select(p => new PlantillaDTO(p)).ToList());
        }

        [HttpGet("/api/usuarios/{id:int}/plantillas")]
        public IActionResult ObtenerPlantillasDeUsuario(int id)
        {
            if (id <= 0 || id > ushort.MaxValue || _usuarios.ObtenerPorId((ushort)id) == null)
                return NotFound("El usuario no existe.");

            return Ok(_service.ObtenerTodos().Where(p => p.IdUsuario == id)
                .Select(p => new PlantillaDTO(p)).ToList());
        }

        [HttpGet("{id}/validez")]
        [HttpGet("/api/plantillas/{id:int}/validez")]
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

        [HttpGet("{id}/puntaje/{fecha}")]
        public IActionResult ObtenerPuntajePorFecha(int id, byte fecha)
        {
            if (fecha == 0 || fecha >= 50)
                return BadRequest("La fecha debe ser un entero entre 1 y 49.");

            var plantilla = _service.ObtenerPorId(id);
            if (plantilla == null)
                return NotFound("La plantilla no existe.");

            plantilla.Titulares.AddRange(_titulares.ObtenerTitularesPlantilla(id));

            return Ok(new { fecha, puntaje = plantilla.PuntajeFecha(fecha, _puntuaciones.ObtenerPorFecha(fecha)) });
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