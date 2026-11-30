using System.Globalization;
using System.Net.Mail;
using System.Text.Json;
using Dapper;
using dto;
using Microsoft.AspNetCore.Mvc;
using Models;
using MySqlConnector;
using Repositories;
using Services;

namespace Controllers;

[ApiController]
public class ContratoController(
    ServiceJugador jugadores,
    ServiceUsuario usuarios,
    ServicePlantilla plantillas,
    ServicePlantillaTitular titulares,
    ServicePlantillaSuplente suplentes,
    ServicePuntuacion puntuaciones,
    DBConnection conexion) : ControllerBase
{
    [HttpPost("/api/futbolistas")]
    public IActionResult CrearFutbolista(CrearFutbolistaRequest solicitud)
    {
        var posicion = solicitud.IdPosicion ?? solicitud.Posicion?.ToUpperInvariant() switch
        {
            "ARQ" => Posicion.Arquero,
            "DEF" => Posicion.Defensor,
            "MED" => Posicion.Mediocampista,
            "DEL" => Posicion.Delantero,
            _ => (byte)0
        };
        var jugador = new Jugador
        {
            Nombre = solicitud.Nombre ?? string.Empty,
            Apellido = solicitud.Apellido ?? string.Empty,
            Apodo = solicitud.Apodo ?? string.Empty,
            FechaNacimiento = solicitud.FechaNacimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
            IdEquipo = solicitud.IdEquipo ?? solicitud.EquipoId ?? 0,
            IdPosicion = posicion,
            Cotizacion = solicitud.Cotizacion ?? -1
        };

        try
        {
            jugador = jugadores.Agregar(jugador);
            return CreatedAtAction(nameof(ObtenerFutbolista), new { id = jugador.Id }, new JugadorDTO(jugador));
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (MySqlException ex) when (ex.Number == 1062) { return Conflict("El futbolista ya existe."); }
        catch (MySqlException ex) when (ex.Number == 1452) { return NotFound("El equipo o la posición no existe."); }
    }

    [HttpGet("/api/futbolistas/{id:int}")]
    public IActionResult ObtenerFutbolista(int id)
    {
        if (id <= 0 || id > ushort.MaxValue) return NotFound();
        var jugador = jugadores.ObtenerPorId((ushort)id);
        return jugador == null ? NotFound() : Ok(new JugadorDTO(jugador));
    }

    [HttpPut("/api/futbolistas/{id:int}")]
    public IActionResult ActualizarFutbolista(int id, ActualizarFutbolistaRequest solicitud)
    {
        if (id <= 0 || id > ushort.MaxValue || jugadores.ObtenerPorId((ushort)id) == null)
            return NotFound("El futbolista no existe.");
        if (solicitud.IdEquipo is null or 0 || solicitud.Cotizacion is null or < 0 or > Jugador.CotizacionMaxima)
            return BadRequest("El equipo y la cotización deben ser válidos.");

        try
        {
            using var db = conexion.CrearConexion();
            int actualizados = db.Execute("UPDATE Jugador SET IdEquipo = @equipo, Cotizacion = @cotizacion WHERE Id = @id",
                new { equipo = solicitud.IdEquipo, cotizacion = solicitud.Cotizacion, id });
            if (actualizados == 0 && jugadores.ObtenerPorId((ushort)id) == null) return NotFound();
            var jugador = jugadores.ObtenerPorId((ushort)id);
            var equipo = jugadores.ObtenerEquipoPorJugador((ushort)id);
            return Ok(new { jugador!.Id, jugador.Nombre, jugador.Apellido, jugador.IdEquipo, equipo = equipo?.Nombre, jugador.Cotizacion });
        }
        catch (MySqlException ex) when (ex.Number == 1452) { return NotFound("El equipo no existe."); }
    }

    [HttpPost("/api/usuarios")]
    public IActionResult CrearUsuario(CrearUsuarioRequest solicitud)
    {
        if (!MailAddress.TryCreate(solicitud.Email, out var direccion) ||
            !string.Equals(direccion.Address, solicitud.Email, StringComparison.OrdinalIgnoreCase))
            return BadRequest("El email no es válido.");
        var contraseñas = new[] { solicitud.Contrasena, solicitud.Contraseña, solicitud.Password }
            .Where(s => s != null).Distinct().ToList();
        if (contraseñas.Count != 1) return BadRequest("Debe proporcionar una contraseña.");
        var usuario = new Usuario
        {
            Nombre = solicitud.Nombre ?? string.Empty,
            Apellido = solicitud.Apellido ?? string.Empty,
            Email = solicitud.Email ?? string.Empty,
            FechaNacimiento = solicitud.FechaNacimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
            Contraseña = contraseñas[0]!
        };
        try
        {
            usuario = usuarios.Agregar(usuario);
            return CreatedAtAction(nameof(ObtenerUsuario), new { id = usuario.Id }, UsuarioRespuesta(usuario));
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (MySqlException ex) when (ex.Number == 1062) { return Conflict("El email ya está registrado."); }
    }

    [HttpGet("/api/usuarios/{id:int}")]
    public IActionResult ObtenerUsuario(int id)
    {
        if (id <= 0 || id > ushort.MaxValue) return NotFound();
        var usuario = usuarios.ObtenerPorId((ushort)id);
        return usuario == null ? NotFound() : Ok(UsuarioRespuesta(usuario));
    }

    [HttpPost("/api/futbolistas/{id:int}/puntuaciones")]
    public IActionResult CrearPuntuacion(int id, CrearPuntuacionRequest solicitud)
    {
        if (id <= 0 || id > ushort.MaxValue || jugadores.ObtenerPorId((ushort)id) == null) return NotFound();
        if (solicitud.Fecha.ValueKind != JsonValueKind.Number || !solicitud.Fecha.TryGetByte(out byte fecha))
            return BadRequest("La fecha debe ser una jornada de 1 a 49.");
        if (solicitud.Puntaje.HasValue && solicitud.Puntos.HasValue && solicitud.Puntaje != solicitud.Puntos)
            return BadRequest("Puntaje y puntos no coinciden.");
        var puntuacion = new Puntuacion
        {
            Fecha = fecha, IdJugador = (ushort)id,
            Puntaje = solicitud.Puntaje ?? solicitud.Puntos ?? 0, Comentario = solicitud.Comentario
        };
        try
        {
            puntuacion = puntuaciones.Agregar(puntuacion);
            return CreatedAtAction(nameof(ObtenerPuntuacion), new { id, fecha }, puntuacion);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (MySqlException ex) when (ex.Number == 1062) { return Conflict("La puntuación ya existe."); }
        catch (MySqlException ex) when (ex.Number == 1452) { return NotFound("El futbolista no existe."); }
    }

    [HttpGet("/api/futbolistas/{id:int}/puntuaciones/{fecha:int}")]
    public IActionResult ObtenerPuntuacion(int id, int fecha)
    {
        if (id <= 0 || id > ushort.MaxValue || fecha <= 0 || fecha >= 50) return NotFound();
        var resultado = puntuaciones.ObtenerPorFechaJugador((byte)fecha, (ushort)id);
        return resultado == null ? NotFound() : Ok(resultado);
    }

    [HttpPost("/api/usuarios/{id:int}/plantillas")]
    public IActionResult CrearPlantilla(int id, CrearPlantillaRequest solicitud)
    {
        if (id <= 0 || id > ushort.MaxValue || usuarios.ObtenerPorId((ushort)id) == null) return NotFound();
        if (solicitud.Fecha is null || solicitud.PresupuestoMaximo is not null and not Plantilla.PresupuestoMaximoPredeterminado)
            return BadRequest("Debe indicar una jornada válida; el presupuesto máximo es común a todas las plantillas.");
        try
        {
            var plantilla = plantillas.Agregar(new Plantilla { IdUsuario = (ushort)id, Fecha = solicitud.Fecha.Value, Nombre = solicitud.Nombre });
            return CreatedAtAction(nameof(ObtenerPlantilla), new { id = plantilla.Id }, new PlantillaDTO(plantilla));
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (MySqlException ex) when (ex.Number == 1452) { return NotFound("El usuario no existe."); }
    }

    [HttpGet("/api/plantillas/{id:int}")]
    public IActionResult ObtenerPlantilla(int id)
    {
        var plantilla = plantillas.ObtenerPorId(id);
        return plantilla == null ? NotFound() : Ok(new PlantillaDTO(plantilla));
    }

    [HttpPost("/api/plantillas/{id:int}/jugadores")]
    public IActionResult AgregarJugador(int id, IntegrarJugador solicitud)
    {
        int? jugadorId = solicitud.IdJugador ?? solicitud.FutbolistaId;
        bool? titular = solicitud.Titular ?? solicitud.EsTitular;
        if (jugadorId is null or <= 0 || titular == null) return BadRequest("Se requieren jugador y condición de titular.");
        if (jugadorId > ushort.MaxValue || jugadores.ObtenerPorId((ushort)jugadorId.Value) == null || plantillas.ObtenerPorId(id) == null)
            return NotFound("La plantilla o el futbolista no existe.");
        try
        {
            if (titular.Value) titulares.Agregar(new PlantillaTitular { IdPlantilla = id, IdJugador = (ushort)jugadorId.Value });
            else suplentes.Agregar(new PlantillaSuplente { IdPlantilla = id, IdJugador = (ushort)jugadorId.Value });
            return RespuestaPlantilla(id);
        }
        catch (MySqlException ex) when (ex.Number == 1062 || ex.Number == 1644) { return Conflict(ex.Number == 1062 ? "El jugador ya pertenece a la plantilla." : ex.Message); }
        catch (MySqlException ex) when (ex.Number == 1452) { return NotFound("La plantilla o el futbolista no existe."); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("/api/plantillas/{id:int}/jugadores/{futbolistaId:int}")]
    public IActionResult CambiarCondicion(int id, int futbolistaId, CambiarTitular solicitud)
    {
        if (solicitud.Titular == null) return BadRequest("Debe indicar la condición de titular.");
        if (id <= 0 || futbolistaId <= 0 || futbolistaId > ushort.MaxValue) return NotFound();
        using var db = conexion.CrearConexion();
        db.Open();
        using var transaccion = db.BeginTransaction();
        var existe = db.QuerySingleOrDefault<int?>("SELECT Id FROM Plantilla WHERE Id = @id FOR UPDATE", new { id }, transaccion);
        if (existe == null) return NotFound();
        var actualTitular = db.QuerySingleOrDefault<int?>("SELECT Id FROM PlantillaTitular WHERE IdPlantilla = @id AND IdJugador = @jugador", new { id, jugador = futbolistaId }, transaccion);
        var actualSuplente = db.QuerySingleOrDefault<int?>("SELECT Id FROM PlantillaSuplente WHERE IdPlantilla = @id AND IdJugador = @jugador", new { id, jugador = futbolistaId }, transaccion);
        if (actualTitular == null && actualSuplente == null) return NotFound();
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

    [HttpGet("/api/plantillas/{id:int}/puntaje/{fecha}")]
    public IActionResult Puntaje(int id, string fecha)
    {
        var plantilla = plantillas.ObtenerPorId(id);
        if (plantilla == null) return NotFound();
        if (!byte.TryParse(fecha, NumberStyles.None, CultureInfo.InvariantCulture, out byte jornada) || jornada == 0 || jornada >= 50)
            return BadRequest("La fecha debe ser una jornada de 1 a 49.");
        plantilla.Titulares.AddRange(titulares.ObtenerTitularesPlantilla(id));
        return Ok(new { fecha = jornada, puntaje = plantilla.PuntajeFecha(jornada, puntuaciones.ObtenerPorFecha(jornada)) });
    }

    private IActionResult RespuestaPlantilla(int id)
    {
        var plantilla = plantillas.ObtenerPorId(id);
        if (plantilla == null) return NotFound();
        return Ok(new
        {
            plantilla.Id, plantilla.IdUsuario,
            titulares = titulares.ObtenerTitularesPlantilla(id).Select(j => new JugadorDTO(j)),
            suplentes = suplentes.ObtenerSuplentesPlantilla(id).Select(j => new JugadorDTO(j))
        });
    }

    private static object UsuarioRespuesta(Usuario usuario) => new
    {
        usuario.Id, usuario.Nombre, usuario.Apellido, usuario.Email,
        fechaNacimiento = DateOnly.FromDateTime(usuario.FechaNacimiento), administrador = usuario.Administrador
    };

    public sealed record CrearFutbolistaRequest(string? Nombre, string? Apellido, string? Apodo, DateOnly? FechaNacimiento,
        byte? IdEquipo, byte? EquipoId, byte? IdPosicion, string? Posicion, decimal? Cotizacion);
    public sealed record ActualizarFutbolistaRequest(byte? IdEquipo, decimal? Cotizacion);
    public sealed record CrearUsuarioRequest(string? Nombre, string? Apellido, string? Email, DateOnly? FechaNacimiento,
        string? Contrasena, string? Contraseña, string? Password);
    public sealed record CrearPuntuacionRequest(JsonElement Fecha, decimal? Puntaje, decimal? Puntos, string? Comentario);
    public sealed record CrearPlantillaRequest(byte? Fecha, string? Nombre, decimal? PresupuestoMaximo);
    public sealed record IntegrarJugador(int? IdJugador, int? FutbolistaId, bool? Titular, bool? EsTitular);
    public sealed record CambiarTitular(bool? Titular);
}
