using System;

namespace GestionProyectos.Desktop.Models
{
    // Clases sencillas con los datos que se envían a la API (POST, PUT y PATCH).
    // PostAsJsonAsync y PutAsJsonAsync las convierten a JSON con los nombres en camelCase:
    //     LoginDatos { Usuario = "lrodriguez" }  →  { "usuario": "lrodriguez" }

    public class LoginDatos
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
        public string Cliente { get; set; }   // siempre "ESCRITORIO"
    }

    public class UsuarioNuevoDatos
    {
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }
        public decimal CosteHora { get; set; }
    }

    public class UsuarioEditarDatos
    {
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public decimal CosteHora { get; set; }
        public bool Activo { get; set; }
    }

    public class EstadoDatos
    {
        public string Estado { get; set; }
    }

    public class SubtareaDatos
    {
        public string Titulo { get; set; }
        public bool Completada { get; set; }
    }

    public class AsignacionDatos
    {
        public decimal HorasEstimadas { get; set; }
    }

    public class DependenciaDatos
    {
        public int IdTareaPrevia { get; set; }
    }

    // Lo que devuelve la API cuando hay un error: { "error": "...", "mensaje": "..." }
    public class ErrorApi
    {
        public string Error { get; set; }
        public string Mensaje { get; set; }
    }
}
