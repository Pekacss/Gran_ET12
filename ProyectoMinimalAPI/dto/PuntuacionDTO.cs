using System;
using System.Text.Json;
using Models;
namespace dto
{
    // Ver CrearFutbolistaDTO para la explicación de "record".
    // Fecha llega como JsonElement (un valor JSON "crudo") para poder distinguir un número
    // (jornada válida) de un texto como "2026-11-29", que debe rechazarse con 400.
    public sealed record CrearPuntuacionDTO(JsonElement Fecha, decimal? Puntaje, decimal? Puntos, string? Comentario)
    {
        public bool TryObtenerFecha(out byte fecha)
        {
            fecha = 0;
            return Fecha.ValueKind == JsonValueKind.Number && Fecha.TryGetByte(out fecha);
        }

        // El contrato permite enviar el valor como "puntaje" o como "puntos"; si vienen ambos deben coincidir.
        public bool PuntajeConsistente() => !(Puntaje.HasValue && Puntos.HasValue && Puntaje != Puntos);

        public Puntuacion AModelo(ushort idJugador, byte fecha) => new Puntuacion
        {
            Fecha = fecha,
            IdJugador = idJugador,
            Puntaje = Puntaje ?? Puntos ?? 0,
            Comentario = Comentario
        };
    }
}
