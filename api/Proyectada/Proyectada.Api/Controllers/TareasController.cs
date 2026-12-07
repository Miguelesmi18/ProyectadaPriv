using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// Tareas, cambio de estado, subtarea, asignaciones, dependencias y horas de una tarea.
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TareasController : ControllerBase
{
    // ======================= TAREAS =======================

    // GET /api/tareas?estado=&idProyecto=   (M12: ADMIN en el móvil, solo lectura)
    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<List<TareaDto>> Listar(string estado, int idProyecto)
    {
        ActionResult<List<TareaDto>> result = null;
        string filtroEstado = "";
        bool estadoValido = true;
        if (!string.IsNullOrWhiteSpace(estado))
        {
            filtroEstado = estado.Trim().ToUpper();
            if (!Estados.EsEstadoTarea(filtroEstado))
            {
                estadoValido = false;
            }
        }

        if (!estadoValido)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Estado de tarea no válido" });
        }
        else
        {
            try
            {
                BD.Abrir();
                // Si no llega idProyecto vale 0, que significa "todos"
                result = Ok(TareasBD.Listar(0, idProyecto, 0, filtroEstado));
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

    // GET /api/tareas/{id}  (con responsables, dependencias y subtarea)
    // La descripción llega tal cual se guardó.
    [HttpGet("{id}")]
    public ActionResult<TareaDto> Obtener(int id)
    {
        ActionResult<TareaDto> result = null;
        try
        {
            BD.Abrir();

            int idProyecto = TareasBD.IdProyectoDe(id);
            if (idProyecto == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
            }
            else if (!PuedeVerProyecto(idProyecto))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro del proyecto de esta tarea" });
            }
            else
            {
                result = Ok(TareasBD.Una(id));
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

    // POST /api/tareas (D07)
    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<TareaDto> Crear(TareaCrearDto datos)
    {
        ActionResult<TareaDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            string prioridad = "MEDIA";
            if (!string.IsNullOrWhiteSpace(datos.Prioridad))
            {
                prioridad = datos.Prioridad.Trim().ToUpper();
            }

            string error = Validar(datos.Titulo, prioridad, datos.FechaInicioPrev, datos.FechaFinPrev);
            if (error != "")
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
            }
            else
            {
                try
                {
                    BD.Abrir();

                    if (!ProyectosBD.Existe(datos.IdProyecto))
                    {
                        result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El proyecto no existe" });
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(
                            "INSERT INTO tarea (id_proyecto, titulo, descripcion, estado, prioridad, fecha_inicio_prev, fecha_fin_prev) " +
                            "VALUES (@idProyecto, @titulo, @descripcion, 'POR_HACER', @prioridad, @inicio, @fin); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT) AS id;", BD.conexion);
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@idProyecto", datos.IdProyecto);
                        cmd.Parameters.AddWithValue("@titulo", datos.Titulo.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", BD.Nulo(datos.Descripcion));
                        cmd.Parameters.AddWithValue("@prioridad", prioridad);
                        cmd.Parameters.AddWithValue("@inicio", BD.Fecha(datos.FechaInicioPrev));
                        cmd.Parameters.AddWithValue("@fin", BD.Fecha(datos.FechaFinPrev));
                        int nuevoId = BD.LeerEntero(cmd, "id");

                        result = CreatedAtAction("Obtener", new { id = nuevoId }, TareasBD.Una(nuevoId));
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
        }
        return result;
    }

    // PUT /api/tareas/{id} (D07 en modo edición). El estado se cambia con PATCH.
    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<TareaDto> Editar(int id, TareaEditarDto datos)
    {
        ActionResult<TareaDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            string prioridad = "";
            if (!string.IsNullOrWhiteSpace(datos.Prioridad))
            {
                prioridad = datos.Prioridad.Trim().ToUpper();
            }

            string error = Validar(datos.Titulo, prioridad, datos.FechaInicioPrev, datos.FechaFinPrev);
            if (error != "")
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
            }
            else
            {
                try
                {
                    BD.Abrir();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE tarea SET titulo = @titulo, descripcion = @descripcion, prioridad = @prioridad, " +
                        "fecha_inicio_prev = @inicio, fecha_fin_prev = @fin, fecha_fin_real = @finReal " +
                        "WHERE id_tarea = @id", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@titulo", datos.Titulo.Trim());
                    cmd.Parameters.AddWithValue("@descripcion", BD.Nulo(datos.Descripcion));
                    cmd.Parameters.AddWithValue("@prioridad", prioridad);
                    cmd.Parameters.AddWithValue("@inicio", BD.Fecha(datos.FechaInicioPrev));
                    cmd.Parameters.AddWithValue("@fin", BD.Fecha(datos.FechaFinPrev));
                    cmd.Parameters.AddWithValue("@finReal", BD.Fecha(datos.FechaFinReal));
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                    }
                    else
                    {
                        result = Ok(TareasBD.Una(id));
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
        }
        return result;
    }

    // PATCH /api/tareas/{id}/estado  { estado }
    // ADMIN: solo desde el escritorio. Técnico: solo si tiene la tarea asignada (M04/M07).
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: el contrato cambia solo el estado de una tarea con PATCH /api/tareas/{id}/estado
    // (en los vídeos solo salen Get, Post, Put y Delete).
    [HttpPatch("{id}/estado")]
    public ActionResult<TareaDto> CambiarEstado(int id, EstadoDto datos)
    {
        ActionResult<TareaDto> result = null;
        if (Sesion.EsAdmin(User) && !Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            string estado = "";
            if (!string.IsNullOrWhiteSpace(datos.Estado))
            {
                estado = datos.Estado.Trim().ToUpper();
            }
            if (!Estados.EsEstadoTarea(estado))
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Estado de tarea no válido (POR_HACER, EN_PROGRESO, EN_REVISION, HECHO)" });
            }
            else
            {
                try
                {
                    BD.Abrir();

                    // Leemos el estado y la fecha de fin real que tiene ahora la tarea
                    SqlCommand leer = new SqlCommand(
                        "SELECT estado, fecha_fin_real FROM tarea WHERE id_tarea = @id", BD.conexion);
                    leer.Parameters.Clear();
                    leer.Parameters.AddWithValue("@id", id);
                    SqlDataReader reader = leer.ExecuteReader();
                    if (!reader.Read())
                    {
                        reader.Close();
                        result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                    }
                    else
                    {
                        string estadoActual = reader["estado"].ToString();
                        DateOnly? fechaFinReal = BD.LeerFecha(reader["fecha_fin_real"]);
                        reader.Close();

                        if (Sesion.EsTecnico(User) && !TareasBD.EstaAsignado(id, Sesion.IdUsuario(User)))
                        {
                            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "Solo el técnico asignado puede cambiar el estado" });
                        }
                        // Bloqueada: alguna tarea previa no está HECHO. Solo puede seguir en POR_HACER.
                        else if (estado != Estados.POR_HACER && TareasBD.EstaBloqueada(id))
                        {
                            result = Conflict(new { error = "TAREA_BLOQUEADA", mensaje = "La tarea está bloqueada: antes tienen que terminarse sus tareas previas" });
                        }
                        else
                        {
                            // Al pasar a HECHO se apunta la fecha de hoy; si sale de HECHO se borra
                            if (estado == Estados.HECHO && estadoActual != Estados.HECHO)
                            {
                                if (fechaFinReal == null)
                                {
                                    fechaFinReal = DateOnly.FromDateTime(DateTime.Today);
                                }
                            }
                            else if (estado != Estados.HECHO && estadoActual == Estados.HECHO)
                            {
                                fechaFinReal = null;
                            }

                            SqlCommand cmd = new SqlCommand(
                                "UPDATE tarea SET estado = @estado, fecha_fin_real = @finReal WHERE id_tarea = @id", BD.conexion);
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@estado", estado);
                            cmd.Parameters.AddWithValue("@finReal", BD.Fecha(fechaFinReal));
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();

                            result = Ok(TareasBD.Una(id));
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
        }
        return result;
    }

    // DELETE /api/tareas/{id} (D15): borra la tarea con su subtarea, asignaciones y dependencias.
    // 409 TAREA_CON_HORAS si ya tiene horas imputadas (el escritorio enseña entonces D15b).
    // Lo borramos todo a mano y en orden, porque en SQL Server la tabla tarea_dependencia
    // no puede tener sus dos claves foráneas en cascada.
    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult Eliminar(int id)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            try
            {
                BD.Abrir();

                if (TareasBD.IdProyectoDe(id) == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                }
                else
                {
                    SqlCommand cmdHoras = new SqlCommand("SELECT COUNT(*) AS total FROM registro_horas WHERE id_tarea = @id", BD.conexion);
                    cmdHoras.Parameters.Clear();
                    cmdHoras.Parameters.AddWithValue("@id", id);
                    if (BD.LeerEntero(cmdHoras, "total") > 0)
                    {
                        result = Conflict(new { error = "TAREA_CON_HORAS", mensaje = "No se puede borrar una tarea con horas registradas: se conservan para los informes" });
                    }
                    else
                    {
                        // 1. Dependencias en los dos sentidos  2. Asignaciones  3. Subtarea  4. La tarea
                        SqlCommand cmd = new SqlCommand(
                            "DELETE FROM tarea_dependencia WHERE id_tarea = @id OR id_tarea_previa = @id; " +
                            "DELETE FROM tarea_asignacion WHERE id_tarea = @id; " +
                            "DELETE FROM subtarea WHERE id_tarea = @id; " +
                            "DELETE FROM tarea WHERE id_tarea = @id;", BD.conexion);
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        result = NoContent();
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

    // ======================= SUBTAREA (una o ninguna por tarea) =======================

    // GET /api/tareas/{id}/subtarea
    [HttpGet("{id}/subtarea")]
    public ActionResult<SubtareaDto> ObtenerSubtarea(int id)
    {
        ActionResult<SubtareaDto> result = null;
        try
        {
            BD.Abrir();

            int idProyecto = TareasBD.IdProyectoDe(id);
            if (idProyecto == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
            }
            else if (!PuedeVerProyecto(idProyecto))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro del proyecto de esta tarea" });
            }
            else
            {
                SubtareaDto s = TareasBD.Subtarea(id);
                if (s == null)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La subtarea no existe" });
                }
                else
                {
                    result = Ok(s);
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
        return result;
    }

    // POST /api/tareas/{id}/subtarea  { titulo }
    [HttpPost("{id}/subtarea")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<SubtareaDto> CrearSubtarea(int id, SubtareaCrearDto datos)
    {
        ActionResult<SubtareaDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else if (string.IsNullOrWhiteSpace(datos.Titulo))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El título es obligatorio" });
        }
        else
        {
            try
            {
                BD.Abrir();

                if (TareasBD.IdProyectoDe(id) == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                }
                else if (TareasBD.Subtarea(id) != null)
                {
                    result = Conflict(new { error = "YA_TIENE_SUBTAREA", mensaje = "La tarea ya tiene una subtarea (solo puede tener una)" });
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO subtarea (id_tarea, titulo, completada) VALUES (@id, @titulo, 0)", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@titulo", datos.Titulo.Trim());
                    cmd.ExecuteNonQuery();

                    result = CreatedAtAction("ObtenerSubtarea", new { id = id }, TareasBD.Subtarea(id));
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

    // PUT /api/tareas/{id}/subtarea  { titulo?, completada? }
    // ADMIN (escritorio): todo. Técnico asignado: solo marcar completada.
    [HttpPut("{id}/subtarea")]
    public ActionResult<SubtareaDto> EditarSubtarea(int id, SubtareaEditarDto datos)
    {
        ActionResult<SubtareaDto> result = null;
        try
        {
            BD.Abrir();

            SubtareaDto s = TareasBD.Subtarea(id);
            if (s == null)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La subtarea no existe" });
            }
            else
            {
                string titulo = s.Titulo;
                bool completada = s.Completada;

                if (Sesion.EsAdmin(User))
                {
                    if (!Sesion.DesdeEscritorio(User))
                    {
                        result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
                    }
                    else if (datos.Titulo != null)
                    {
                        if (string.IsNullOrWhiteSpace(datos.Titulo))
                        {
                            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "El título no puede estar vacío" });
                        }
                        else
                        {
                            titulo = datos.Titulo.Trim();
                        }
                    }
                }
                else
                {
                    if (!TareasBD.EstaAsignado(id, Sesion.IdUsuario(User)))
                    {
                        result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "Solo el técnico asignado puede marcar la subtarea" });
                    }
                    else if (datos.Titulo != null && datos.Titulo.Trim() != s.Titulo)
                    {
                        result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "El técnico solo puede marcar la subtarea como completada" });
                    }
                }

                // Si ninguna comprobación ha dado error, se guarda
                if (result == null)
                {
                    if (datos.Completada != null)
                    {
                        completada = datos.Completada.Value;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE subtarea SET titulo = @titulo, completada = @completada WHERE id_tarea = @id", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@titulo", titulo);
                    cmd.Parameters.AddWithValue("@completada", completada);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    result = Ok(TareasBD.Subtarea(id));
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
        return result;
    }

    // DELETE /api/tareas/{id}/subtarea
    [HttpDelete("{id}/subtarea")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult EliminarSubtarea(int id)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            try
            {
                BD.Abrir();
                SqlCommand cmd = new SqlCommand("DELETE FROM subtarea WHERE id_tarea = @id", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La subtarea no existe" });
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

    // ======================= ASIGNACIONES =======================

    // GET /api/tareas/{id}/asignaciones
    [HttpGet("{id}/asignaciones")]
    public ActionResult<List<AsignacionDto>> Asignaciones(int id)
    {
        ActionResult<List<AsignacionDto>> result = null;
        try
        {
            BD.Abrir();

            int idProyecto = TareasBD.IdProyectoDe(id);
            if (idProyecto == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
            }
            else if (!PuedeVerProyecto(idProyecto))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro del proyecto de esta tarea" });
            }
            else
            {
                result = Ok(TareasBD.Asignaciones(id, 0));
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

    // PUT /api/tareas/{id}/asignaciones/{idUsuario}  { horasEstimadas }
    // Asigna (o cambia horas). Solo técnicos activos miembros del proyecto de la tarea.
    [HttpPut("{id}/asignaciones/{idUsuario}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<AsignacionDto> Asignar(int id, int idUsuario, AsignacionEditarDto datos)
    {
        ActionResult<AsignacionDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else if (datos.HorasEstimadas == null || datos.HorasEstimadas < 0 || datos.HorasEstimadas > 9999)
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "horasEstimadas es obligatorio y tiene que estar entre 0 y 9999" });
        }
        else
        {
            try
            {
                BD.Abrir();

                int idProyecto = TareasBD.IdProyectoDe(id);
                if (idProyecto == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                }
                else if (!ProyectosBD.EsMiembro(idProyecto, idUsuario) || !ProyectosBD.EsTecnicoActivo(idUsuario))
                {
                    result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Solo se pueden asignar técnicos activos que sean miembros del proyecto" });
                }
                else
                {
                    // Si ya estaba asignado se cambian las horas (UPDATE); si no, se crea (INSERT)
                    bool nueva = !TareasBD.EstaAsignado(id, idUsuario);
                    SqlCommand cmd;
                    if (nueva)
                    {
                        cmd = new SqlCommand(
                            "INSERT INTO tarea_asignacion (id_tarea, id_usuario, horas_estimadas) VALUES (@id, @idUsuario, @horas)", BD.conexion);
                    }
                    else
                    {
                        cmd = new SqlCommand(
                            "UPDATE tarea_asignacion SET horas_estimadas = @horas WHERE id_tarea = @id AND id_usuario = @idUsuario", BD.conexion);
                    }
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@horas", datos.HorasEstimadas.Value);
                    cmd.ExecuteNonQuery();

                    AsignacionDto resultado = TareasBD.Asignaciones(id, idUsuario)[0];
                    if (nueva)
                    {
                        result = StatusCode(201, resultado);
                    }
                    else
                    {
                        result = Ok(resultado);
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

    // DELETE /api/tareas/{id}/asignaciones/{idUsuario}: 409 si ya imputó horas
    [HttpDelete("{id}/asignaciones/{idUsuario}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult Desasignar(int id, int idUsuario)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            try
            {
                BD.Abrir();

                if (!TareasBD.EstaAsignado(id, idUsuario))
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La asignación no existe" });
                }
                else
                {
                    SqlCommand cmdHoras = new SqlCommand(
                        "SELECT COUNT(*) AS total FROM registro_horas WHERE id_tarea = @id AND id_usuario = @idUsuario", BD.conexion);
                    cmdHoras.Parameters.Clear();
                    cmdHoras.Parameters.AddWithValue("@id", id);
                    cmdHoras.Parameters.AddWithValue("@idUsuario", idUsuario);
                    if (BD.LeerEntero(cmdHoras, "total") > 0)
                    {
                        result = Conflict(new { error = "ASIGNACION_CON_HORAS", mensaje = "El técnico ya ha imputado horas en esta tarea" });
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(
                            "DELETE FROM tarea_asignacion WHERE id_tarea = @id AND id_usuario = @idUsuario", BD.conexion);
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmd.ExecuteNonQuery();

                        result = NoContent();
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

    // ======================= DEPENDENCIAS =======================

    // GET /api/tareas/{id}/dependencias  (tareas previas con su estado)
    [HttpGet("{id}/dependencias")]
    public ActionResult<List<DependenciaDto>> Dependencias(int id)
    {
        ActionResult<List<DependenciaDto>> result = null;
        try
        {
            BD.Abrir();

            int idProyecto = TareasBD.IdProyectoDe(id);
            if (idProyecto == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
            }
            else if (!PuedeVerProyecto(idProyecto))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro del proyecto de esta tarea" });
            }
            else
            {
                result = Ok(TareasBD.Dependencias(id));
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

    // POST /api/tareas/{id}/dependencias  { idTareaPrevia }
    [HttpPost("{id}/dependencias")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<DependenciaDto> AnadirDependencia(int id, DependenciaCrearDto datos)
    {
        ActionResult<DependenciaDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            int idPrevia = datos.IdTareaPrevia;
            if (idPrevia == id)
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Una tarea no puede depender de sí misma" });
            }
            else
            {
                try
                {
                    BD.Abrir();

                    int proyectoTarea = TareasBD.IdProyectoDe(id);
                    if (proyectoTarea == 0)
                    {
                        result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
                    }
                    else
                    {
                        int proyectoPrevia = TareasBD.IdProyectoDe(idPrevia);
                        if (proyectoPrevia == 0)
                        {
                            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "La tarea previa no existe" });
                        }
                        else if (proyectoPrevia != proyectoTarea)
                        {
                            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "La tarea previa tiene que ser del mismo proyecto" });
                        }
                        else
                        {
                            // ¿Ya existe esa dependencia? Se recorre hasta encontrarla o llegar al final.
                            List<DependenciaDto> actuales = TareasBD.Dependencias(id);
                            bool repetida = false;
                            int posicion = 0;
                            while (posicion < actuales.Count && !repetida)
                            {
                                if (actuales[posicion].IdTareaPrevia == idPrevia)
                                {
                                    repetida = true;
                                }
                                posicion++;
                            }
                            if (repetida)
                            {
                                result = Conflict(new { error = "DEPENDENCIA_REPETIDA", mensaje = "Esa dependencia ya existe" });
                            }
                            else if (TareasBD.CreaCiclo(id, idPrevia))
                            {
                                result = Conflict(new { error = "CICLO_DEPENDENCIAS", mensaje = "Esa dependencia crearía un ciclo (A espera a B y B espera a A)" });
                            }
                            else
                            {
                                SqlCommand cmd = new SqlCommand(
                                    "INSERT INTO tarea_dependencia (id_tarea, id_tarea_previa) VALUES (@id, @idPrevia)", BD.conexion);
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.Parameters.AddWithValue("@idPrevia", idPrevia);
                                cmd.ExecuteNonQuery();

                                // Devolvemos la dependencia recién creada
                                DependenciaDto nueva = null;
                                List<DependenciaDto> dependencias = TareasBD.Dependencias(id);
                                for (int i = 0; i < dependencias.Count; i++)
                                {
                                    DependenciaDto d = dependencias[i];
                                    if (d.IdTareaPrevia == idPrevia)
                                    {
                                        nueva = d;
                                    }
                                }
                                result = StatusCode(201, nueva);
                            }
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
        }
        return result;
    }

    // DELETE /api/tareas/{id}/dependencias/{idTareaPrevia}
    [HttpDelete("{id}/dependencias/{idTareaPrevia}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult QuitarDependencia(int id, int idTareaPrevia)
    {
        ActionResult result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            try
            {
                BD.Abrir();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM tarea_dependencia WHERE id_tarea = @id AND id_tarea_previa = @idPrevia", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@idPrevia", idTareaPrevia);
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La dependencia no existe" });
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

    // ======================= HORAS DE LA TAREA =======================

    // GET /api/tareas/{id}/horas
    [HttpGet("{id}/horas")]
    public ActionResult<List<RegistroHorasDto>> Horas(int id)
    {
        ActionResult<List<RegistroHorasDto>> result = null;
        try
        {
            BD.Abrir();

            int idProyecto = TareasBD.IdProyectoDe(id);
            if (idProyecto == 0)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "La tarea no existe" });
            }
            else if (!PuedeVerProyecto(idProyecto))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro del proyecto de esta tarea" });
            }
            else
            {
                result = Ok(TareasBD.Horas(id, 0, null, null));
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

    // ======================= MÉTODOS AUXILIARES =======================

    // El ADMIN ve todo; el técnico solo los proyectos de los que es miembro
    // (la conexión ya está abierta)
    private bool PuedeVerProyecto(int idProyecto)
    {
        bool puede = true;
        if (!Sesion.EsAdmin(User))
        {
            puede = ProyectosBD.EsMiembro(idProyecto, Sesion.IdUsuario(User));
        }
        return puede;
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.
    // Devuelve "" si todo está bien o el mensaje de error
    private string Validar(string titulo, string prioridad, DateOnly? inicio, DateOnly? fin)
    {
        string error = "";
        if (string.IsNullOrWhiteSpace(titulo))
        {
            error = "El título es obligatorio";
        }
        else if (!Estados.EsPrioridad(prioridad))
        {
            error = "La prioridad debe ser BAJA, MEDIA o ALTA";
        }
        else if (inicio != null && fin != null && fin < inicio)
        {
            error = "La fecha de fin prevista no puede ser anterior a la de inicio";
        }
        return error;
    }
}
