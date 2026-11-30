using System;
using System.Net.Mail;
using Models;
namespace dto
{
    public class UsuarioPostDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; } = DateOnly.MinValue;
        public bool EsAdmin { get; set; } = false;
        public string Contraseña { get; set; } = string.Empty;

        public UsuarioPostDTO() { }

        public Usuario AModelo()
        {
            return new Usuario
            {
                Nombre = Nombre,
                Apellido = Apellido,
                Email = Email,
                FechaNacimiento = FechaNacimiento.ToDateTime(TimeOnly.MinValue),
                Administrador = EsAdmin,
                Contraseña = Contraseña
            };
        }

        public UsuarioPostDTO(Usuario usuario)
        {
            Nombre = usuario.Nombre;
            Apellido = usuario.Apellido;
            Email = usuario.Email;
            FechaNacimiento = DateOnly.FromDateTime(usuario.FechaNacimiento);
            EsAdmin = usuario.Administrador;
            Contraseña = usuario.Contraseña;
        }
    }

    public class UsuarioLoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;

        public UsuarioLoginDTO() { }

        public UsuarioLoginDTO(Usuario usuario)
        {
            Email = usuario.Email;
            Contraseña = usuario.Contraseña;
        }
    }

    public class UsuarioGetDTO
    {
        public ushort Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; } = DateOnly.MinValue;
        public bool Administrador { get; set; } = false;

        public UsuarioGetDTO(Usuario usuario)
        {
            Id = usuario.Id;
            Nombre = usuario.Nombre;
            Apellido = usuario.Apellido;
            Email = usuario.Email;
            FechaNacimiento = DateOnly.FromDateTime(usuario.FechaNacimiento);
            Administrador = usuario.Administrador;
        }
    }

    // Ver CrearFutbolistaDTO para la explicación de "record". El contrato acepta la contraseña
    // con tres nombres posibles (contrasena, contraseña o password).
    public sealed record CrearUsuarioDTO(string? Nombre, string? Apellido, string? Email, DateOnly? FechaNacimiento,
        string? Contrasena, string? Contraseña, string? Password)
    {
        // MailAddress es una clase de .NET que interpreta una dirección de correo.
        // TryCreate devuelve false si el texto no tiene formato de email, sin lanzar excepción.
        // También se compara con el texto original para rechazar entradas como "Juan <a@b.com>",
        // que MailAddress acepta pero no son un email simple.
        public bool EmailValido() =>
            MailAddress.TryCreate(Email, out var direccion) &&
            string.Equals(direccion.Address, Email, StringComparison.OrdinalIgnoreCase);

        // Devuelve la contraseña si se envió con un solo nombre (o con varios iguales); si no, null.
        public string? ObtenerContraseña()
        {
            var valores = new[] { Contrasena, Contraseña, Password }.Where(s => s != null).Distinct().ToList();
            return valores.Count == 1 ? valores[0] : null;
        }

        public Usuario AModelo(string contraseña) => new Usuario
        {
            Nombre = Nombre ?? string.Empty,
            Apellido = Apellido ?? string.Empty,
            Email = Email ?? string.Empty,
            FechaNacimiento = FechaNacimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
            Contraseña = contraseña
        };
    }
}
