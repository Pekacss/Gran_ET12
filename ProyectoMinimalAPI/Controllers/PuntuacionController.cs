using System;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PuntuacionController : ControllerBase
    {
        private readonly ServicePuntuacion _service;

        public PuntuacionController(ServicePuntuacion servicePuntuacion)
        {
            _service = servicePuntuacion;
        }

        [HttpPost]
        public IActionResult Agregar(Puntuacion puntuacion)
        {
            try
            {
                var nuevaPuntuacion = _service.Agregar(puntuacion);
                return CreatedAtAction(nameof(ObtenerPorFechaJugador),
                    new { fecha = nuevaPuntuacion.Fecha, id = nuevaPuntuacion.IdJugador }, nuevaPuntuacion);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return Conflict("Ya existe una puntuación para ese jugador y fecha.");
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return NotFound("El jugador no existe.");
            }
            catch (Exception ex)
            {
                return (ex is ArgumentException || ex is InvalidOperationException) ?
                    BadRequest(ex.Message) :
                    StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Obtener()
        {
            try
            {
                var puntuaciones = _service.ObtenerTodos();
                return Ok(puntuaciones);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }
        
        [HttpGet("fecha/{fecha}")]
        public IActionResult ObtenerPorFecha(byte fecha)
        {
            try
            {
                var puntuacion = _service.ObtenerPorFecha(fecha);
                if (puntuacion == null)
                    return NotFound();
                return Ok(puntuacion);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("jugador/{id}")]
        public IActionResult ObtenerPorJugador(ushort id)
        {
            try
            {
                var puntuacion = _service.ObtenerPorJugador(id);
                if (puntuacion == null)
                    return NotFound();
                return Ok(puntuacion);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("fecha/{fecha}/jugador/{id}")]
        public IActionResult ObtenerPorFechaJugador(byte fecha, ushort id)
        {
            try
            {
                var puntuacion = _service.ObtenerPorFechaJugador(fecha, id);
                if (puntuacion == null)
                    return NotFound();
                
                return Ok(puntuacion);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("fecha/{fecha}/jugador/{idJugador}")]
        public IActionResult Eliminar(byte fecha, ushort idJugador)
        {
            try
            {
                var eliminado = _service.Eliminar(fecha, idJugador);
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