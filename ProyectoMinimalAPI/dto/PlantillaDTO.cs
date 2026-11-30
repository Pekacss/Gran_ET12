using System;
using Models;
namespace dto
{
    public class PlantillaDTO
    {
        public int Id { get; set; }
        public ushort IdUsuario { get; set; }
        public byte Fecha { get; set; }
        public string? Nombre { get; set; }

        public PlantillaDTO() { }

        public Plantilla AModelo()
        {
            return new Plantilla { IdUsuario = IdUsuario, Fecha = Fecha, Nombre = Nombre };
        }

        public PlantillaDTO(Plantilla plantilla)
        {
            Id = plantilla.Id;
            IdUsuario = plantilla.IdUsuario;
            Fecha = plantilla.Fecha;
            Nombre = plantilla.Nombre;
        }
    }

    // Ver CrearFutbolistaDTO para la explicación de "record".
    public sealed record CrearPlantillaDTO(byte? Fecha, string? Nombre, decimal? PresupuestoMaximo)
    {
        // El presupuesto máximo es común a todas las plantillas: si se envía, debe ser el predeterminado.
        public bool EsValida() => Fecha is not null &&
            (PresupuestoMaximo is null || PresupuestoMaximo == Plantilla.PresupuestoMaximoPredeterminado);

        public Plantilla AModelo(ushort idUsuario) =>
            new Plantilla { IdUsuario = idUsuario, Fecha = Fecha!.Value, Nombre = Nombre };
    }

    // El jugador puede venir como "idJugador" o "futbolistaId", y la condición como "titular" o "esTitular".
    public sealed record IntegrarJugadorDTO(int? IdJugador, int? FutbolistaId, bool? Titular, bool? EsTitular)
    {
        public int? ObtenerIdJugador() => IdJugador ?? FutbolistaId;
        public bool? ObtenerTitular() => Titular ?? EsTitular;
    }

    public sealed record CambiarCondicionDTO(bool? Titular);
}