using System;
using System.Text.Json.Serialization;

namespace GestionProyectos.Desktop.Models
{
    // Un usuario tal y como lo devuelve la API (GET /api/usuarios).
    // Los nombres de las propiedades son los mismos que los del JSON.
    public class Usuario
    {
        public int IdUsuario { get; set; }

        // Esta parte es de información externa que no sale en los vídeos
        // En el JSON se llama "usuario", pero en C# una propiedad no puede
        // llamarse igual que su clase. Con [JsonPropertyName] se indica el nombre del JSON.
        // Por qué: el campo "usuario" del JSON no coincide con el nombre de la propiedad en C#
        [JsonPropertyName("usuario")]
        public string NombreUsuario { get; set; }

        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }        // puede ser null
        public string Rol { get; set; }          // "ADMIN" o "TECNICO"
        public decimal CosteHora { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaAlta { get; set; }

        // Textos para la tabla de usuarios (D03). No vienen de la API: los rellena la pantalla
        // antes de enlazar la lista al DataGridView.
        [JsonIgnore] public string TextoEstado { get; set; }      // "Activo" o "Inactivo"
        [JsonIgnore] public string TextoProyectos { get; set; }   // "Todos" o el número de proyectos

        // La contraseña no está aquí a propósito: la API nunca la devuelve.

        // "Laura Rodríguez"
        public string NombreCompleto()
        {
            return Nombre + " " + Apellidos;
        }

        public bool EsAdmin()
        {
            return Rol == "ADMIN";
        }

        public string RolTexto()
        {
            if (EsAdmin())
            {
                return "Administrador";
            }
            return "Técnico";
        }

        public string Iniciales()
        {
            return Formato.Iniciales(Nombre, Apellidos);
        }
    }

    // Lo que devuelve POST /api/auth/login: los datos del usuario y su token.
    public class Sesion
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string Token { get; set; }
        public DateTime Expira { get; set; }

        // Sesión abierta ahora mismo en la app (la guarda el login).
        // Al ser "static" se puede leer desde cualquier pantalla: Sesion.Actual
        public static Sesion Actual;
    }

    // Lo que devuelve POST /api/usuarios/{id}/restablecer-password
    public class RespuestaPassword
    {
        public string PasswordTemporal { get; set; }
    }
}
