namespace Proyectada.Api.Models;

// Clases que entran y salen por la API para el login y los usuarios.
// ASP.NET las convierte a JSON en camelCase (IdUsuario -> "idUsuario").

// ---------- Login ----------
public class LoginDto
{
    public string Usuario { get; set; }
    public string Password { get; set; }
    public string Cliente { get; set; }   // "ESCRITORIO" o "MOVIL" (si no llega, MOVIL)
}

public class LoginRespuestaDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Rol { get; set; }
    public string Token { get; set; }
    public DateTime Expira { get; set; }
}

public class SesionDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Rol { get; set; }
    public string Cliente { get; set; }
}

// ---------- Roles ----------
public class RolDto
{
    public int IdRol { get; set; }
    public string Codigo { get; set; }
    public string Nombre { get; set; }
}

// ---------- Usuarios ----------
public class UsuarioDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Rol { get; set; }
    public decimal CosteHora { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}

public class UsuarioCrearDto
{
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Rol { get; set; }
    public decimal CosteHora { get; set; }
}

// Esta parte es de información externa que no sale en los vídeos
// Por qué: Activo es bool? porque en el PUT es opcional (null = no se cambia).
public class UsuarioEditarDto
{
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Rol { get; set; }
    public decimal CosteHora { get; set; }
    public bool? Activo { get; set; }   // null = no se cambia; true permite reactivar
}
