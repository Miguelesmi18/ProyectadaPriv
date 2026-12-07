using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// Registro de horas (pantalla M05 del móvil). Solo imputa el técnico que tiene
// la tarea asignada. La ruta se escribe a mano porque lleva guion: api/registros-horas
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/registros-horas")]
[Authorize(Roles = "TECNICO")]
public class RegistrosHorasController : ControllerBase
{
    // POST /api/registros-horas  { idTarea, fecha, horas, comentario }
    // Si el móvil las guardó sin conexión, las envía después con la fecha original.
    [HttpPost]
    public ActionResult<RegistroHorasDto> Crear(RegistroHorasCrearDto datos)
    {
        ActionResult<RegistroHorasDto> result = null;
        string error = "";
        if (datos.Fecha != null && datos.Horas != null)
        {
            error = Validar(datos.Horas.Value, datos.Fecha.Value);
        }

        if (datos.Fecha == null || datos.Horas == null)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "La fecha y las horas son obligatorias" });
        }
        else if (error != "")
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
        }
        else
        {
            int yo = Sesion.IdUsuario(User);

            try
            {
                BD.Abrir();

                string titulo = TituloTarea(datos.IdTarea);
                if (titulo == null)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                }
                else if (!TareasBD.EstaAsignado(datos.IdTarea, yo))
                {
                    result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "Solo puedes imputar horas en tareas que tienes asignadas" });
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO registro_horas (id_tarea, id_usuario, fecha, horas, comentario) " +
                        "VALUES (@idTarea, @idUsuario, @fecha, @horas, @comentario); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT) AS id;", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@idTarea", datos.IdTarea);
                    cmd.Parameters.AddWithValue("@idUsuario", yo);
                    cmd.Parameters.AddWithValue("@fecha", BD.Fecha(datos.Fecha));
                    cmd.Parameters.AddWithValue("@horas", datos.Horas.Value);
                    cmd.Parameters.AddWithValue("@comentario", BD.Nulo(datos.Comentario));
                    int nuevoId = BD.LeerEntero(cmd, "id");

                    RegistroHorasDto r = new RegistroHorasDto();
                    r.IdRegistro = nuevoId;
                    r.IdTarea = datos.IdTarea;
                    r.TituloTarea = titulo;
                    r.IdUsuario = yo;
                    r.Usuario = Sesion.NombreUsuario(User);
                    r.Fecha = datos.Fecha;
                    r.Horas = datos.Horas.Value;
                    r.Comentario = datos.Comentario;
                    result = StatusCode(201, r);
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

    // PUT /api/registros-horas/{id}: solo el técnico que lo imputó
    [HttpPut("{id}")]
    public ActionResult<RegistroHorasDto> Editar(int id, RegistroHorasEditarDto datos)
    {
        ActionResult<RegistroHorasDto> result = null;
        string error = "";
        if (datos.Fecha != null && datos.Horas != null)
        {
            error = Validar(datos.Horas.Value, datos.Fecha.Value);
        }

        if (datos.Fecha == null || datos.Horas == null)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "La fecha y las horas son obligatorias" });
        }
        else if (error != "")
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
        }
        else
        {
            int yo = Sesion.IdUsuario(User);

            try
            {
                BD.Abrir();

                int idUsuarioRegistro = DuenoDelRegistro(id);
                if (idUsuarioRegistro == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El registro de horas no existe" });
                }
                else if (idUsuarioRegistro != yo)
                {
                    result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "Solo puedes corregir tus propios registros" });
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE registro_horas SET fecha = @fecha, horas = @horas, comentario = @comentario " +
                        "WHERE id_registro = @id", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@fecha", BD.Fecha(datos.Fecha));
                    cmd.Parameters.AddWithValue("@horas", datos.Horas.Value);
                    cmd.Parameters.AddWithValue("@comentario", BD.Nulo(datos.Comentario));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    // Buscamos el registro entre mis horas para devolverlo actualizado
                    RegistroHorasDto actualizado = null;
                    List<RegistroHorasDto> misHoras = TareasBD.Horas(0, yo, datos.Fecha, datos.Fecha);
                    for (int i = 0; i < misHoras.Count; i++)
                    {
                        RegistroHorasDto r = misHoras[i];
                        if (r.IdRegistro == id)
                        {
                            actualizado = r;
                        }
                    }
                    result = Ok(actualizado);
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

    // DELETE /api/registros-horas/{id}: solo el técnico que lo imputó
    [HttpDelete("{id}")]
    public ActionResult Eliminar(int id)
    {
        ActionResult result = null;
        try
        {
            BD.Abrir();

            int idUsuarioRegistro = DuenoDelRegistro(id);
            if (idUsuarioRegistro == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El registro de horas no existe" });
            }
            else if (idUsuarioRegistro != Sesion.IdUsuario(User))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "Solo puedes borrar tus propios registros" });
            }
            else
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM registro_horas WHERE id_registro = @id", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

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
        return result;
    }

    // ================= Métodos auxiliares =================

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la columna fecha es DATE y el contrato pide YYYY-MM-DD.
    // Devuelve "" si todo está bien o el mensaje de error
    private string Validar(decimal horas, DateOnly fecha)
    {
        string mensaje = "";
        if (horas <= 0 || horas > 24)
        {
            mensaje = "Las horas tienen que ser mayores que 0 y como máximo 24";
        }
        else if (decimal.Round(horas, 2) != horas)
        {
            mensaje = "Las horas admiten como máximo 2 decimales";
        }
        else if (fecha > DateOnly.FromDateTime(DateTime.Today))
        {
            mensaje = "No se pueden imputar horas en una fecha futura";
        }
        return mensaje;
    }

    // Título de la tarea (null si no existe). La conexión ya está abierta.
    private string TituloTarea(int idTarea)
    {
        string titulo = null;
        SqlCommand cmd = new SqlCommand("SELECT titulo FROM tarea WHERE id_tarea = @id", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", idTarea);
        object resultado = BD.LeerValor(cmd, "titulo");
        if (resultado != null)
        {
            titulo = resultado.ToString();
        }
        return titulo;
    }

    // Id del técnico que imputó el registro (0 si el registro no existe). La conexión ya está abierta.
    private int DuenoDelRegistro(int idRegistro)
    {
        int idUsuario = 0;
        SqlCommand cmd = new SqlCommand("SELECT id_usuario FROM registro_horas WHERE id_registro = @id", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", idRegistro);
        object resultado = BD.LeerValor(cmd, "id_usuario");
        if (resultado != null)
        {
            idUsuario = Convert.ToInt32(resultado);
        }
        return idUsuario;
    }
}
