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
    public class JugadorController : ControllerBase
    {
        private readonly ServiceJugador _service;
        private readonly ServiceEquipo _equipos;

        public JugadorController(ServiceJugador serviceJugador, ServiceEquipo equipos)
        {
            _service = serviceJugador;
            _equipos = equipos;
        }

        [HttpPost]
        public IActionResult Agregar(JugadorDTO jugadorDTO)
        {
            try
            {
                var nuevoJugador = _service.Agregar(jugadorDTO.AModelo());
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoJugador.Id }, new JugadorDTO(nuevoJugador));
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return Conflict("Ya existe un jugador con el mismo nombre, apellido y fecha de nacimiento.");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return NotFound("El equipo o la posición no existe.");
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            try
            {
                var jugadores = _service.ObtenerTodos();
                return Ok(jugadores.Select(j => new JugadorDTO(j)).ToList());
            }

            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("/api/futbolistas")]
        public IActionResult ObtenerFutbolistas()
        {
            var jugadores = _service.ObtenerTodos();
            var equipos = _equipos.ObtenerTodos().ToDictionary(e => e.Id, e => e.Nombre);

            return Ok(jugadores.Select(j => new
            {
                j.Id,
                j.Nombre,
                j.Apellido,
                j.IdEquipo,
                Equipo = equipos.GetValueOrDefault(j.IdEquipo),
                j.Cotizacion
            }));
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(ushort id)
        {
            try
            {
                var jugador = _service.ObtenerPorId(id);
                if (jugador == null)
                {
                    return NotFound();
                }
                return Ok(new JugadorDTO(jugador));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("equipo/{id}")]
        public IActionResult ObtenerEquipoPorJugador(ushort id)
        {
            try
            {
                var equipo = _service.ObtenerEquipoPorJugador(id);
                if (equipo == null)
                {
                    return NotFound();
                }
                return Ok(new EquipoDTO(equipo));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("posicion/{id}")]
        public IActionResult ObtenerPosicionPorJugador(ushort id)
        {
            try
            {
                var posicion = _service.ObtenerPosicionPorJugador(id);
                if (posicion == null)
                {
                    return NotFound();
                }
                return Ok(new PosicionDTO(posicion));
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(ushort id)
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