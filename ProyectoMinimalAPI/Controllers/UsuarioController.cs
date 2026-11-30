using System;
using Models;
using Services;
using Microsoft.AspNetCore.Mvc;
using dto;
using MySqlConnector;

namespace Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly ServiceUsuario _service;

        public UsuarioController(ServiceUsuario serviceUsuario)
        {
            _service = serviceUsuario;
        }

        [HttpPost]
        public IActionResult Agregar(CrearUsuarioDTO solicitud)
        {
            if (!solicitud.EmailValido())
                return BadRequest("El email no es válido.");
            var contraseña = solicitud.ObtenerContraseña();
            if (contraseña == null)
                return BadRequest("Debe proporcionar una contraseña.");

            try
            {
                var nuevoUsuario = _service.Agregar(solicitud.AModelo(contraseña));
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoUsuario.Id }, new UsuarioGetDTO(nuevoUsuario));
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return Conflict("Ya existe un usuario con ese email.");
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            } // Usamos DTO para devolver solo los datos necesarios
        }

        [HttpPost("login")]
        public IActionResult IniciarSesion(UsuarioLoginDTO credenciales)
        {
            try
            {
                Usuario? usuario = _service.IniciarSesion(credenciales.Email, credenciales.Contraseña);
                if (usuario == null)
                    return Unauthorized();
    
                return Ok(new UsuarioLoginDTO(usuario));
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
                var usuarios = _service.ObtenerTodos();
                List<UsuarioGetDTO> respuesta = new List<UsuarioGetDTO>();
                foreach (Usuario usuario in usuarios)
                {
                    respuesta.Add(new UsuarioGetDTO(usuario));
                }
    
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                if (ex is ArgumentException || ex is InvalidOperationException)
                    return BadRequest(ex.Message);
                return StatusCode(500, ex.Message);
            }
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
                Usuario? usuario = _service.ObtenerPorId((ushort)id);
                if (usuario == null)
                {
                    return NotFound();
                }
                return Ok(new UsuarioGetDTO(usuario));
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