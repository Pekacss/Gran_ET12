using System;
using Models;
namespace dto
{
    public class EquipoDTO
    {
        public byte Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public EquipoDTO() { }

        public Equipo AModelo()
        {
            return new Equipo { Nombre = Nombre };
        }

        public EquipoDTO(Equipo equipo)
        {
            Id = equipo.Id;
            Nombre = equipo.Nombre;
        }
    }
}