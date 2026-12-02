using System;
using Models;
using Services;
using dto;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace Controllers
{
    [ApiController]
    [Route("api/puntuaciones")]
    public class PuntuacionController : ControllerBase
    {
        private readonly ServicePuntuacion _service;
        private readonly ServiceJugador _jugadores;

        public PuntuacionController(ServicePuntuacion servicePuntuacion, ServiceJugador jugadores)
        {
            _service = servicePuntuacion;
            _jugadores = jugadores;
        }

        [HttpPost("/api/futbolistas/{id:int}/puntuaciones")]
        public IActionResult Agregar(int id, CrearPuntuacionDTO solicitud)
        {
            if (id <= 0 || id > ushort.MaxValue || _jugadores.ObtenerPorId((ushort)id) == null)
                return NotFound();
            if (!solicitud.TryObtenerFecha(out byte fecha))
                return BadRequest("La fecha debe ser una jornada de 1 a 49.");
            if (!solicitud.PuntajeConsistente())
                return BadRequest("Puntaje y puntos no coinciden.");

            try
            {
                var nuevaPuntuacion = _service.Agregar(solicitud.AModelo((ushort)id, fecha));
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
                if (fecha == 0 || fecha >= 50)
                    return BadRequest("La fecha debe ser una jornada de 1 a 49.");
                var puntuaciones = _service.ObtenerPorFecha(fecha);
                if (puntuaciones.Count == 0)
                    return BadRequest("No hay puntuaciones registradas para esa fecha.");
                return Ok(puntuaciones);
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

        [HttpGet("/api/futbolistas/{id:int}/puntuaciones/{fecha:int}")]
        public IActionResult ObtenerPorFechaJugador(int fecha, int id)
        {
            try
            {
                if (id <= 0 || id > ushort.MaxValue || fecha <= 0 || fecha >= 50)
                    return NotFound();
                var puntuacion = _service.ObtenerPorFechaJugador((byte)fecha, (ushort)id);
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