using System;
using Models;
namespace dto
{
    public class JugadorDTO
    {
        public ushort Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;
        public string Apodo { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; } = DateOnly.MinValue;
        public byte IdEquipo { get; set; }
        public decimal Cotizacion { get; set; }
        public byte IdPosicion { get; set; }
        
        public JugadorDTO() { }

        public Jugador AModelo()
        {
            return new Jugador
            {
                Nombre = Nombre,
                Apellido = Apellido,
                Apodo = Apodo,
                FechaNacimiento = FechaNacimiento.ToDateTime(TimeOnly.MinValue),
                IdEquipo = IdEquipo,
                Cotizacion = Cotizacion,
                IdPosicion = IdPosicion
            };
        }

        public JugadorDTO(Jugador jugador)
        {
            Id = jugador.Id;
            Nombre = jugador.Nombre;
            Apellido = jugador.Apellido;
            Apodo = jugador.Apodo;
            FechaNacimiento = DateOnly.FromDateTime(jugador.FechaNacimiento);
            IdEquipo = jugador.IdEquipo;
            Cotizacion = jugador.Cotizacion;
            IdPosicion = jugador.IdPosicion;
        }
    }

    // Un "record" es una clase pensada para transportar datos: con una sola línea declara las
    // propiedades (solo lectura) y su constructor. "sealed" impide que otra clase herede de él.
    // Los "?" indican que el dato puede faltar en el JSON: así el controlador responde 400
    // en vez de fallar al leer la solicitud.
    public sealed record CrearFutbolistaDTO(string? Nombre, string? Apellido, string? Apodo, DateOnly? FechaNacimiento,
        byte? IdEquipo, byte? EquipoId, byte? IdPosicion, string? Posicion, decimal? Cotizacion)
    {
        // Acepta la posición como número (IdPosicion) o como abreviatura ("DEL"); 0 queda inválido.
        public Jugador AModelo()
        {
            var posicion = IdPosicion ?? Posicion?.ToUpperInvariant() switch
            {
                "ARQ" => Models.Posicion.Arquero,
                "DEF" => Models.Posicion.Defensor,
                "MED" => Models.Posicion.Mediocampista,
                "DEL" => Models.Posicion.Delantero,
                _ => (byte)0
            };

            return new Jugador
            {
                Nombre = Nombre ?? string.Empty,
                Apellido = Apellido ?? string.Empty,
                Apodo = Apodo ?? string.Empty,
                FechaNacimiento = FechaNacimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
                IdEquipo = IdEquipo ?? EquipoId ?? 0,
                IdPosicion = posicion,
                Cotizacion = Cotizacion ?? -1
            };
        }
    }

    public sealed record ActualizarFutbolistaDTO(byte? IdEquipo, decimal? Cotizacion)
    {
        public bool EsValido() => IdEquipo is not null and not 0 && Cotizacion is >= 0 and <= Jugador.CotizacionMaxima;
    }
}