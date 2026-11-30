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
}