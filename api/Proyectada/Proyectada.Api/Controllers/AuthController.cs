using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// Autenticación. El mismo login sirve para el escritorio y el móvil:
// cada cliente indica quién es en el campo "cliente".
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/[controller]")]
[Authorize]   // todo pide token salvo lo marcado con [AllowAnonymous]
public class AuthController : ControllerBase
{
    // POST /api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<LoginRespuestaDto> Login(LoginDto datos)
    {
        ActionResult<LoginRespuestaDto> result = null;
        string cliente = Clientes.MOVIL;
        if (!string.IsNullOrWhiteSpace(datos.Cliente))
        {
            cliente = datos.Cliente.Trim().ToUpper();
        }

        if (string.IsNullOrWhiteSpace(datos.Usuario) || string.IsNullOrWhiteSpace(datos.Password))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El usuario y la contraseña son obligatorios" });
        }
        else if (cliente != Clientes.ESCRITORIO && cliente != Clientes.MOVIL)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "cliente debe ser ESCRITORIO o MOVIL" });
        }
        else
        {
            try
            {
                BD.Abrir();

                SqlCommand cmd = new SqlCommand(
                    "SELECT u.id_usuario, u.nombre_usuario, u.nombre, u.apellidos, u.email, u.contrasena, u.activo, r.codigo " +
                    "FROM usuario u JOIN rol r ON r.id_rol = u.id_rol " +
                    "WHERE u.nombre_usuario = @usuario", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@usuario", datos.Usuario.Trim());

                SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    reader.Close();
                    // Mismo mensaje si no existe el usuario o si falla la contraseña (seguridad)
                    result = Unauthorized(new { error = "LOGIN_INCORRECTO", mensaje = "Usuario o contraseña incorrectos" });
                }
                else
                {
                    LoginRespuestaDto respuesta = new LoginRespuestaDto();
                    respuesta.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                    respuesta.Usuario = reader["nombre_usuario"].ToString();
                    respuesta.Nombre = reader["nombre"].ToString();
                    respuesta.Apellidos = reader["apellidos"].ToString();
                    respuesta.Email = BD.LeerTexto(reader["email"]);
                    respuesta.Rol = reader["codigo"].ToString();
                    string hash = reader["contrasena"].ToString();
                    bool activo = Convert.ToBoolean(reader["activo"]);
                    reader.Close();

                    if (!activo || !Contrasenas.Verificar(datos.Password, hash))
                    {
                        result = Unauthorized(new { error = "LOGIN_INCORRECTO", mensaje = "Usuario o contraseña incorrectos" });
                    }
                    // El escritorio es solo para ADMIN
                    else if (cliente == Clientes.ESCRITORIO && respuesta.Rol != Roles.ADMIN)
                    {
                        result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "La aplicación de escritorio es solo para administradores" });
                    }
                    else
                    {
                        respuesta.Expira = DateTime.UtcNow.AddHours(TokenJwt.HorasValidez);
                        respuesta.Token = TokenJwt.Crear(respuesta.IdUsuario, respuesta.Usuario, respuesta.Rol, cliente, respuesta.Expira);
                        result = Ok(respuesta);
                    }
                }
            }
            catch (SqlException ex)
            {
                result = BadRequest(new { error = "ERROR_BBDD", mensaje = BDController.VisErrors(ex) });
            }
            finally
            {
                BD.Cerrar();
            }
        }
        return result;
    }

    // GET /api/auth/me  (quién soy, según el token)
    [HttpGet("me")]
    public ActionResult<SesionDto> Me()
    {
        ActionResult<SesionDto> result = null;
        try
        {
            BD.Abrir();

            SqlCommand cmd = new SqlCommand(
                "SELECT u.id_usuario, u.nombre_usuario, u.nombre, u.apellidos, u.email, u.activo, r.codigo " +
                "FROM usuario u JOIN rol r ON r.id_rol = u.id_rol " +
                "WHERE u.id_usuario = @id", BD.conexion);
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@id", Sesion.IdUsuario(User));

            SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read() || !Convert.ToBoolean(reader["activo"]))
            {
                reader.Close();
                result = Unauthorized(new { error = "SIN_SESION", mensaje = "La sesión ya no es válida" });
            }
            else
            {
                SesionDto sesion = new SesionDto();
                sesion.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                sesion.Usuario = reader["nombre_usuario"].ToString();
                sesion.Nombre = reader["nombre"].ToString();
                sesion.Apellidos = reader["apellidos"].ToString();
                sesion.Email = BD.LeerTexto(reader["email"]);
                sesion.Rol = reader["codigo"].ToString();
                reader.Close();

                if (Sesion.DesdeEscritorio(User))
                {
                    sesion.Cliente = Clientes.ESCRITORIO;
                }
                else
                {
                    sesion.Cliente = Clientes.MOVIL;
                }
                result = Ok(sesion);
            }
        }
        catch (SqlException ex)
        {
            result = BadRequest(new { error = "ERROR_BBDD", mensaje = BDController.VisErrors(ex) });
        }
        finally
        {
            BD.Cerrar();
        }
        return result;
    }

    // GET /health  (para comprobar que la API está encendida; no pide token)
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la ruta empieza por "/" para quedar fuera de /api/auth, y [AllowAnonymous] deja
    // comprobar que la API responde antes de tener token (el controlador pide [Authorize]).
    [AllowAnonymous]
    [HttpGet("/health")]
    public ActionResult Health()
    {
        return Ok(new { estado = "ok" });
    }
}
