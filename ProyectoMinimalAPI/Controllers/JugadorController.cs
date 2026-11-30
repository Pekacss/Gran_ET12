using System;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using dto;
using MySqlConnector;
using Dapper;
using Repositories;

namespace Controllers
{
    [ApiController]
    [Route("api/futbolistas")]
    public class JugadorController : ControllerBase
    {
        private readonly ServiceJugador _service;
        private readonly ServiceEquipo _equipos;
        private readonly DBConnection _conexion;

        public JugadorController(ServiceJugador serviceJugador, ServiceEquipo equipos, DBConnection conexion)
        {
            _service = serviceJugador;
            _equipos = equipos;
            _conexion = conexion;
        }

        [HttpPost]
        public IActionResult Agregar(CrearFutbolistaDTO solicitud)
        {
            try
            {
                var nuevoJugador = _service.Agregar(solicitud.AModelo());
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

        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0 || id > ushort.MaxValue)
                {
                    return NotFound();
                }
                var jugador = _service.ObtenerPorId((ushort)id);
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

        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, ActualizarFutbolistaDTO solicitud)
        {
            if (id <= 0 || id > ushort.MaxValue || _service.ObtenerPorId((ushort)id) == null)
                return NotFound("El futbolista no existe.");
            if (!solicitud.EsValido())
                return BadRequest("El equipo y la cotización deben ser válidos.");

            try
            {
                using var db = _conexion.CrearConexion();
                db.Execute("UPDATE Jugador SET IdEquipo = @equipo, Cotizacion = @cotizacion WHERE Id = @id",
                    new { equipo = solicitud.IdEquipo, cotizacion = solicitud.Cotizacion, id });

                var jugador = _service.ObtenerPorId((ushort)id);
                if (jugador == null)
                    return NotFound();
                var equipo = _service.ObtenerEquipoPorJugador((ushort)id);
                return Ok(new { jugador.Id, jugador.Nombre, jugador.Apellido, jugador.IdEquipo, equipo = equipo?.Nombre, jugador.Cotizacion });
            }
            catch (MySqlException ex) when (ex.Number == 1452)
            {
                return NotFound("El equipo no existe.");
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