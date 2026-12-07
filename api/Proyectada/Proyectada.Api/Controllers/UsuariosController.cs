using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// Usuarios: pantallas D03, D04, D11 y D12 del escritorio; detalle, "mis tareas"
// y "mis horas" del móvil.
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    // GET /api/usuarios?activo=true&rol=TECNICO   (solo ADMIN)
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: con bool? el filtro activo es opcional (null = todos), como pide el contrato.
    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<List<UsuarioDto>> Listar(bool? activo, string rol)
    {
        ActionResult<List<UsuarioDto>> result = null;
        string filtroRol = "";
        if (!string.IsNullOrWhiteSpace(rol))
        {
            filtroRol = rol.Trim().ToUpper();
        }

        try
        {
            BD.Abrir();
            result = Ok(LeerUsuarios(0, activo, filtroRol));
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

    // GET /api/usuarios/{id}   (el ADMIN ve a todos; el técnico solo a sí mismo)
    [HttpGet("{id}")]
    public ActionResult<UsuarioDto> Obtener(int id)
    {
        ActionResult<UsuarioDto> result = null;
        if (!Sesion.PuedeVerUsuario(User, id))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No tienes permiso para esta acción" });
        }
        else
        {
            try
            {
                BD.Abrir();
                List<UsuarioDto> lista = LeerUsuarios(id, null, "");
                if (lista.Count == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El usuario no existe" });
                }
                else
                {
                    result = Ok(lista[0]);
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

    // POST /api/usuarios (D04)
    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<UsuarioDto> Crear(UsuarioCrearDto datos)
    {
        ActionResult<UsuarioDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else if (string.IsNullOrWhiteSpace(datos.Usuario) || string.IsNullOrWhiteSpace(datos.Nombre) ||
            string.IsNullOrWhiteSpace(datos.Apellidos) || string.IsNullOrWhiteSpace(datos.Rol))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Usuario, nombre, apellidos y rol son obligatorios" });
        }
        else if (!Contrasenas.CumplePolitica(datos.Password))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = Contrasenas.MensajePolitica });
        }
        else if (datos.CosteHora < 0)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El coste por hora no puede ser negativo" });
        }
        else
        {
            string email = Limpiar(datos.Email);

            try
            {
                BD.Abrir();

                int idRol = BuscarRol(datos.Rol.Trim().ToUpper());
                if (idRol == 0)
                {
                    result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El rol debe ser ADMIN o TECNICO" });
                }
                else if (ExisteNombreUsuario(datos.Usuario.Trim(), 0))
                {
                    result = Conflict(new { error = "USUARIO_REPETIDO", mensaje = "Ya existe un usuario con ese nombre de usuario" });
                }
                else if (email != null && ExisteEmail(email, 0))
                {
                    result = Conflict(new { error = "EMAIL_REPETIDO", mensaje = "Ya existe un usuario con ese email" });
                }
                else
                {
                    // Con "SELECT SCOPE_IDENTITY()" SQL Server nos devuelve el id que acaba de crear
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO usuario (nombre, apellidos, nombre_usuario, email, contrasena, id_rol, coste_hora, activo, fecha_alta) " +
                        "VALUES (@nombre, @apellidos, @usuario, @email, @contrasena, @idRol, @costeHora, 1, @fechaAlta); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT) AS id;", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@nombre", datos.Nombre.Trim());
                    cmd.Parameters.AddWithValue("@apellidos", datos.Apellidos.Trim());
                    cmd.Parameters.AddWithValue("@usuario", datos.Usuario.Trim());
                    cmd.Parameters.AddWithValue("@email", BD.Nulo(email));
                    cmd.Parameters.AddWithValue("@contrasena", Contrasenas.Hash(datos.Password));
                    cmd.Parameters.AddWithValue("@idRol", idRol);
                    cmd.Parameters.AddWithValue("@costeHora", datos.CosteHora);
                    cmd.Parameters.AddWithValue("@fechaAlta", DateTime.Now);
                    int nuevoId = BD.LeerEntero(cmd, "id");

                    UsuarioDto creado = LeerUsuarios(nuevoId, null, "")[0];
                    result = CreatedAtAction("Obtener", new { id = nuevoId }, creado);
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

    // PUT /api/usuarios/{id} (D12). No cambia la contraseña.
    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<UsuarioDto> Editar(int id, UsuarioEditarDto datos)
    {
        ActionResult<UsuarioDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else if (string.IsNullOrWhiteSpace(datos.Usuario) || string.IsNullOrWhiteSpace(datos.Nombre) ||
            string.IsNullOrWhiteSpace(datos.Apellidos) || string.IsNullOrWhiteSpace(datos.Rol))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Usuario, nombre, apellidos y rol son obligatorios" });
        }
        else if (datos.CosteHora < 0)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El coste por hora no puede ser negativo" });
        }
        else
        {
            string email = Limpiar(datos.Email);
            string rolNuevo = datos.Rol.Trim().ToUpper();

            try
            {
                BD.Abrir();

                List<UsuarioDto> lista = LeerUsuarios(id, null, "");
                if (lista.Count == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El usuario no existe" });
                }
                else
                {
                    UsuarioDto actual = lista[0];

                    int idRol = BuscarRol(rolNuevo);
                    if (idRol == 0)
                    {
                        result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El rol debe ser ADMIN o TECNICO" });
                    }
                    else if (ExisteNombreUsuario(datos.Usuario.Trim(), id))
                    {
                        result = Conflict(new { error = "USUARIO_REPETIDO", mensaje = "Ya existe un usuario con ese nombre de usuario" });
                    }
                    else if (email != null && ExisteEmail(email, id))
                    {
                        result = Conflict(new { error = "EMAIL_REPETIDO", mensaje = "Ya existe un usuario con ese email" });
                    }
                    // Un técnico que pasa a ADMIN no puede seguir siendo miembro de proyectos ni tener tareas
                    else if (actual.Rol == Roles.TECNICO && rolNuevo == Roles.ADMIN && TieneProyectosOTareas(id))
                    {
                        result = Conflict(new { error = "TECNICO_CON_PROYECTOS", mensaje = "Antes de hacerlo administrador hay que quitarlo de sus proyectos y tareas" });
                    }
                    // Un ADMIN no puede quitarse a sí mismo el rol ni desactivarse
                    else if (id == Sesion.IdUsuario(User) && (rolNuevo != Roles.ADMIN || datos.Activo == false))
                    {
                        result = Conflict(new { error = "PROPIO_USUARIO", mensaje = "No puedes quitarte el rol de administrador ni desactivarte" });
                    }
                    else
                    {
                        // Si no nos mandan "activo", se queda como estaba
                        bool activo = actual.Activo;
                        if (datos.Activo != null)
                        {
                            activo = datos.Activo.Value;
                        }

                        SqlCommand cmd = new SqlCommand(
                            "UPDATE usuario SET nombre_usuario = @usuario, nombre = @nombre, apellidos = @apellidos, " +
                            "email = @email, id_rol = @idRol, coste_hora = @costeHora, activo = @activo " +
                            "WHERE id_usuario = @id", BD.conexion);
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@usuario", datos.Usuario.Trim());
                        cmd.Parameters.AddWithValue("@nombre", datos.Nombre.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", datos.Apellidos.Trim());
                        cmd.Parameters.AddWithValue("@email", BD.Nulo(email));
                        cmd.Parameters.AddWithValue("@idRol", idRol);
                        cmd.Parameters.AddWithValue("@costeHora", datos.CosteHora);
                        cmd.Parameters.AddWithValue("@activo", activo);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        result = Ok(LeerUsuarios(id, null, "")[0]);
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

    // DELETE /api/usuarios/{id} (D11): no borra, desactiva para conservar sus horas
    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult Desactivar(int id)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else if (id == Sesion.IdUsuario(User))
        {
            result = Conflict(new { error = "PROPIO_USUARIO", mensaje = "No puedes desactivarte a ti mismo" });
        }
        else
        {
            try
            {
                BD.Abrir();
                SqlCommand cmd = new SqlCommand("UPDATE usuario SET activo = 0 WHERE id_usuario = @id", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El usuario no existe" });
                }
                else
                {
                    result = NoContent();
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

    // POST /api/usuarios/{id}/restablecer-password (D12)
    // Genera una contraseña temporal, guarda solo su hash y la devuelve una única vez.
    [HttpPost("{id}/restablecer-password")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult RestablecerPassword(int id)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            string temporal = Contrasenas.GenerarTemporal();

            try
            {
                BD.Abrir();
                SqlCommand cmd = new SqlCommand("UPDATE usuario SET contrasena = @hash WHERE id_usuario = @id", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@hash", Contrasenas.Hash(temporal));
                cmd.Parameters.AddWithValue("@id", id);
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El usuario no existe" });
                }
                else
                {
                    result = Ok(new { passwordTemporal = temporal });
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

    // GET /api/usuarios/{id}/tareas?estado=EN_PROGRESO  (móvil: "mis tareas")
    [HttpGet("{id}/tareas")]
    public ActionResult<List<TareaDto>> Tareas(int id, string estado)
    {
        ActionResult<List<TareaDto>> result = null;
        string filtroEstado = "";
        bool estadoValido = true;
        if (!string.IsNullOrWhiteSpace(estado))
        {
            filtroEstado = estado.Trim().ToUpper();
            estadoValido = Estados.EsEstadoTarea(filtroEstado);
        }

        if (!Sesion.PuedeVerUsuario(User, id))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No tienes permiso para esta acción" });
        }
        else if (!estadoValido)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Estado de tarea no válido" });
        }
        else
        {
            try
            {
                BD.Abrir();
                if (LeerUsuarios(id, null, "").Count == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El usuario no existe" });
                }
                else
                {
                    result = Ok(TareasBD.Listar(0, 0, id, filtroEstado));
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

    // GET /api/usuarios/{id}/horas?desde=2026-10-01&hasta=2026-10-31  (móvil: "mis horas")
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.
    [HttpGet("{id}/horas")]
    public ActionResult<List<RegistroHorasDto>> Horas(int id, DateOnly? desde, DateOnly? hasta)
    {
        ActionResult<List<RegistroHorasDto>> result = null;
        if (!Sesion.PuedeVerUsuario(User, id))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No tienes permiso para esta acción" });
        }
        else
        {
            try
            {
                BD.Abrir();
                result = Ok(TareasBD.Horas(0, id, desde, hasta));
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

    // ================= Métodos auxiliares (la conexión ya está abierta) =================

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: con bool? el filtro activo es opcional (null = todos), como pide el contrato.
    // Lee usuarios. Filtros: id (0 = todos), activo (null = todos), rol ("" = todos)
    private List<UsuarioDto> LeerUsuarios(int id, bool? activo, string rol)
    {
        List<UsuarioDto> lista = new List<UsuarioDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT u.id_usuario, u.nombre_usuario, u.nombre, u.apellidos, u.email, r.codigo, " +
            "       u.coste_hora, u.activo, u.fecha_alta " +
            "FROM usuario u JOIN rol r ON r.id_rol = u.id_rol " +
            "WHERE (@id = 0 OR u.id_usuario = @id) " +
            "  AND (@activo IS NULL OR u.activo = @activo) " +
            "  AND (@rol = '' OR r.codigo = @rol) " +
            "ORDER BY u.apellidos, u.nombre", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@activo", BD.Nulo(activo));
        cmd.Parameters.AddWithValue("@rol", rol);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            UsuarioDto u = new UsuarioDto();
            u.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
            u.Usuario = reader["nombre_usuario"].ToString();
            u.Nombre = reader["nombre"].ToString();
            u.Apellidos = reader["apellidos"].ToString();
            u.Email = BD.LeerTexto(reader["email"]);
            u.Rol = reader["codigo"].ToString();
            u.CosteHora = BD.LeerDecimal(reader["coste_hora"]);
            u.Activo = Convert.ToBoolean(reader["activo"]);
            u.FechaAlta = Convert.ToDateTime(reader["fecha_alta"]);
            lista.Add(u);
        }
        reader.Close();
        return lista;
    }

    // Id del rol con ese código (0 si no existe)
    private int BuscarRol(string codigo)
    {
        int idRol = 0;
        SqlCommand cmd = new SqlCommand("SELECT id_rol FROM rol WHERE codigo = @codigo", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@codigo", codigo);
        object resultado = BD.LeerValor(cmd, "id_rol");
        if (resultado != null)
        {
            idRol = Convert.ToInt32(resultado);
        }
        return idRol;
    }

    // ¿Otro usuario (distinto de idActual) ya tiene ese nombre de usuario?
    private bool ExisteNombreUsuario(string nombreUsuario, int idActual)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM usuario WHERE nombre_usuario = @usuario AND id_usuario <> @id", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
        cmd.Parameters.AddWithValue("@id", idActual);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    // ¿Otro usuario (distinto de idActual) ya tiene ese email?
    private bool ExisteEmail(string email, int idActual)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM usuario WHERE email = @email AND id_usuario <> @id", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@id", idActual);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    private bool TieneProyectosOTareas(int idUsuario)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT (SELECT COUNT(*) FROM miembros_proyecto WHERE id_usuario = @id) + " +
            "       (SELECT COUNT(*) FROM tarea_asignacion WHERE id_usuario = @id) AS total", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", idUsuario);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    // Quita espacios; si el texto queda vacío devuelve null (para el email opcional)
    private string Limpiar(string texto)
    {
        string limpio = null;
        if (!string.IsNullOrWhiteSpace(texto))
        {
            limpio = texto.Trim();
        }
        return limpio;
    }
}
