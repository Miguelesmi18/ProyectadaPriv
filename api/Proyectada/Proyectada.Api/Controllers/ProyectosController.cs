using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// Proyectos y su resumen de horas y costes.
// Escritorio: D08, D09, D10, D13, D14. Móvil: lista de proyectos, M08 y M10.
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProyectosController : ControllerBase
{
    // GET /api/proyectos?estado=EN_CURSO
    // El técnico solo ve los proyectos de los que es miembro; el ADMIN los ve todos.
    [HttpGet]
    public ActionResult<List<ProyectoDto>> Listar(string estado)
    {
        ActionResult<List<ProyectoDto>> result = null;
        string filtroEstado = "";
        if (!string.IsNullOrWhiteSpace(estado))
        {
            filtroEstado = estado.Trim().ToUpper();
        }

        if (filtroEstado != "" && !Estados.EsEstadoProyecto(filtroEstado))
        {
            result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Estado de proyecto no válido" });
        }
        else
        {
            // 0 = sin filtro (ADMIN). Si es técnico, filtramos por sus proyectos.
            int idMiembro = 0;
            if (!Sesion.EsAdmin(User))
            {
                idMiembro = Sesion.IdUsuario(User);
            }

            try
            {
                BD.Abrir();
                result = Ok(ProyectosBD.Listar(0, idMiembro, filtroEstado));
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

    // GET /api/proyectos/{id}
    [HttpGet("{id}")]
    public ActionResult<ProyectoDto> Obtener(int id)
    {
        ActionResult<ProyectoDto> result = null;
        try
        {
            BD.Abrir();

            ProyectoDto p = ProyectosBD.Uno(id);
            if (p == null)
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
            }
            else if (!PuedeVerProyecto(id))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro de este proyecto" });
            }
            else
            {
                result = Ok(p);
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

    // POST /api/proyectos (D10)
    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<ProyectoDto> Crear(ProyectoCrearDto datos)
    {
        ActionResult<ProyectoDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            string estado = Estados.PLANIFICADO;
            if (!string.IsNullOrWhiteSpace(datos.Estado))
            {
                estado = datos.Estado.Trim().ToUpper();
            }

            string error = Validar(datos.Nombre, datos.FechaInicio, datos.FechaFin, estado);
            if (error != "")
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
            }
            else
            {
                List<int> miembros = SinRepetidos(datos.Miembros);

                try
                {
                    BD.Abrir();

                    error = ProyectosBD.ValidarMiembros(miembros);
                    if (error != "")
                    {
                        result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(
                            "INSERT INTO proyecto (nombre, descripcion, fecha_inicio, fecha_fin, estado) " +
                            "VALUES (@nombre, @descripcion, @inicio, @fin, @estado); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT) AS id;", BD.conexion);
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@nombre", datos.Nombre.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", BD.Nulo(datos.Descripcion));
                        cmd.Parameters.AddWithValue("@inicio", BD.Fecha(datos.FechaInicio));
                        cmd.Parameters.AddWithValue("@fin", BD.Fecha(datos.FechaFin));
                        cmd.Parameters.AddWithValue("@estado", estado);
                        int nuevoId = BD.LeerEntero(cmd, "id");

                        GuardarMiembros(nuevoId, miembros);

                        result = CreatedAtAction("Obtener", new { id = nuevoId }, ProyectosBD.Uno(nuevoId));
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

    // PUT /api/proyectos/{id} (D13): datos, estado y lista completa de miembros
    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<ProyectoDto> Editar(int id, ProyectoEditarDto datos)
    {
        ActionResult<ProyectoDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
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

            string error = Validar(datos.Nombre, datos.FechaInicio, datos.FechaFin, estado);
            if (error != "")
            {
                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
            }
            else
            {
                try
                {
                    BD.Abrir();

                    if (!ProyectosBD.Existe(id))
                    {
                        result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
                    }
                    else
                    {
                        // Se pone a false si la lista de miembros no es válida (y entonces no se actualiza nada)
                        bool miembrosValidos = true;

                        // Si llega la lista de miembros, sustituye a la anterior
                        if (datos.Miembros != null)
                        {
                            List<int> nuevos = SinRepetidos(datos.Miembros);

                            error = ProyectosBD.ValidarMiembros(nuevos);
                            if (error != "")
                            {
                                miembrosValidos = false;
                                result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = error });
                            }
                            else
                            {
                                // No se puede quitar a alguien que tiene tareas asignadas en el proyecto
                                List<string> conTareas = new List<string>();
                                List<MiembroDto> miembrosProyecto = ProyectosBD.Miembros(id);
                                for (int i = 0; i < miembrosProyecto.Count; i++)
                                {
                                    MiembroDto m = miembrosProyecto[i];
                                    if (!nuevos.Contains(m.IdUsuario))
                                    {
                                        string nombre = ProyectosBD.NombreSiTieneTareas(id, m.IdUsuario);
                                        if (nombre != null)
                                        {
                                            conTareas.Add(nombre);
                                        }
                                    }
                                }
                                if (conTareas.Count > 0)
                                {
                                    // Unimos los nombres con comas
                                    string nombres = "";
                                    for (int i = 0; i < conTareas.Count; i++)
                                    {
                                        if (i > 0)
                                        {
                                            nombres = nombres + ", ";
                                        }
                                        nombres = nombres + conTareas[i];
                                    }
                                    miembrosValidos = false;
                                    result = Conflict(new { error = "MIEMBRO_CON_TAREAS",
                                        mensaje = "No se puede quitar a " + nombres + ": tiene tareas asignadas en el proyecto" });
                                }
                                else
                                {
                                    // Borramos los miembros que había y guardamos la lista nueva
                                    SqlCommand borrar = new SqlCommand("DELETE FROM miembros_proyecto WHERE id_proyecto = @id", BD.conexion);
                                    borrar.Parameters.Clear();
                                    borrar.Parameters.AddWithValue("@id", id);
                                    borrar.ExecuteNonQuery();

                                    GuardarMiembros(id, nuevos);
                                }
                            }
                        }

                        if (miembrosValidos)
                        {
                            SqlCommand cmd = new SqlCommand(
                                "UPDATE proyecto SET nombre = @nombre, descripcion = @descripcion, fecha_inicio = @inicio, " +
                                "fecha_fin = @fin, estado = @estado WHERE id_proyecto = @id", BD.conexion);
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@nombre", datos.Nombre.Trim());
                            cmd.Parameters.AddWithValue("@descripcion", BD.Nulo(datos.Descripcion));
                            cmd.Parameters.AddWithValue("@inicio", BD.Fecha(datos.FechaInicio));
                            cmd.Parameters.AddWithValue("@fin", BD.Fecha(datos.FechaFin));
                            cmd.Parameters.AddWithValue("@estado", estado);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();

                            result = Ok(ProyectosBD.Uno(id));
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

    // DELETE /api/proyectos/{id} (D14)
    // Sin horas imputadas: borra el proyecto y todo lo suyo (204).
    // Con horas: no se borra, pasa a CANCELADO y se devuelve el proyecto (200).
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

                if (!ProyectosBD.Existe(id))
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
                }
                else
                {
                    SqlCommand cmdHoras = new SqlCommand(
                        "SELECT COUNT(*) AS total FROM registro_horas r JOIN tarea t ON t.id_tarea = r.id_tarea " +
                        "WHERE t.id_proyecto = @id", BD.conexion);
                    cmdHoras.Parameters.Clear();
                    cmdHoras.Parameters.AddWithValue("@id", id);
                    int horas = BD.LeerEntero(cmdHoras, "total");

                    if (horas > 0)
                    {
                        SqlCommand cancelar = new SqlCommand(
                            "UPDATE proyecto SET estado = 'CANCELADO' WHERE id_proyecto = @id", BD.conexion);
                        cancelar.Parameters.Clear();
                        cancelar.Parameters.AddWithValue("@id", id);
                        cancelar.ExecuteNonQuery();
                        result = Ok(ProyectosBD.Uno(id));
                    }
                    else
                    {
                        // Borramos en orden: primero lo que depende de las tareas, luego las tareas,
                        // los miembros y por último el proyecto.
                        SqlCommand cmd = new SqlCommand(
                            "DELETE FROM tarea_dependencia WHERE id_tarea IN (SELECT id_tarea FROM tarea WHERE id_proyecto = @id) " +
                            "   OR id_tarea_previa IN (SELECT id_tarea FROM tarea WHERE id_proyecto = @id); " +
                            "DELETE FROM tarea_asignacion WHERE id_tarea IN (SELECT id_tarea FROM tarea WHERE id_proyecto = @id); " +
                            "DELETE FROM subtarea WHERE id_tarea IN (SELECT id_tarea FROM tarea WHERE id_proyecto = @id); " +
                            "DELETE FROM tarea WHERE id_proyecto = @id; " +
                            "DELETE FROM miembros_proyecto WHERE id_proyecto = @id; " +
                            "DELETE FROM proyecto WHERE id_proyecto = @id;", BD.conexion);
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

    // GET /api/proyectos/{id}/tareas
    [HttpGet("{id}/tareas")]
    public ActionResult<List<TareaDto>> Tareas(int id)
    {
        ActionResult<List<TareaDto>> result = null;
        try
        {
            BD.Abrir();

            if (!ProyectosBD.Existe(id))
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
            }
            else if (!PuedeVerProyecto(id))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro de este proyecto" });
            }
            else
            {
                result = Ok(TareasBD.Listar(0, id, 0, ""));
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

    // GET /api/proyectos/{id}/miembros
    [HttpGet("{id}/miembros")]
    public ActionResult<List<MiembroDto>> Miembros(int id)
    {
        ActionResult<List<MiembroDto>> result = null;
        try
        {
            BD.Abrir();

            if (!ProyectosBD.Existe(id))
            {
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
            }
            else if (!PuedeVerProyecto(id))
            {
                result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro de este proyecto" });
            }
            else
            {
                result = Ok(ProyectosBD.Miembros(id));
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

    // POST /api/proyectos/{id}/miembros  { idUsuario }
    [HttpPost("{id}/miembros")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult<MiembroDto> AnadirMiembro(int id, IdUsuarioDto datos)
    {
        ActionResult<MiembroDto> result = null;
        if (!Sesion.DesdeEscritorio(User))
        {
            result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "En el móvil el administrador solo puede consultar" });
        }
        else
        {
            try
            {
                BD.Abrir();

                if (!ProyectosBD.Existe(id))
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
                }
                else if (!ProyectosBD.EsTecnicoActivo(datos.IdUsuario))
                {
                    result = BadRequest(new { error = "DATOS_INVALIDOS", mensaje = "Solo pueden ser miembros técnicos activos" });
                }
                else if (ProyectosBD.EsMiembro(id, datos.IdUsuario))
                {
                    result = Conflict(new { error = "YA_ES_MIEMBRO", mensaje = "El usuario ya es miembro del proyecto" });
                }
                else
                {
                    List<int> uno = new List<int>();
                    uno.Add(datos.IdUsuario);
                    GuardarMiembros(id, uno);

                    // Buscamos el miembro recién añadido para devolverlo
                    MiembroDto nuevo = null;
                    List<MiembroDto> miembrosProyecto = ProyectosBD.Miembros(id);
                    for (int i = 0; i < miembrosProyecto.Count; i++)
                    {
                        MiembroDto m = miembrosProyecto[i];
                        if (m.IdUsuario == datos.IdUsuario)
                        {
                            nuevo = m;
                        }
                    }
                    result = StatusCode(201, nuevo);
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

    // DELETE /api/proyectos/{id}/miembros/{idUsuario}
    [HttpDelete("{id}/miembros/{idUsuario}")]
    [Authorize(Roles = "ADMIN")]
    public ActionResult QuitarMiembro(int id, int idUsuario)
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

                if (!ProyectosBD.EsMiembro(id, idUsuario))
                {
                    result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "Ese miembro del proyecto no existe" });
                }
                else if (ProyectosBD.NombreSiTieneTareas(id, idUsuario) != null)
                {
                    result = Conflict(new { error = "MIEMBRO_CON_TAREAS", mensaje = "Tiene tareas asignadas en el proyecto: quítale antes esas tareas" });
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM miembros_proyecto WHERE id_proyecto = @id AND id_usuario = @idUsuario", BD.conexion);
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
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
        }
        return result;
    }

    // GET /api/proyectos/{id}/resumen (D09, M08). Datos de la vista v_resumen_proyecto más
    // el desglose por persona y por tarea. Presupuesto y coste solo para el ADMIN.
    [HttpGet("{id}/resumen")]
    public ActionResult<ResumenProyectoDto> Resumen(int id)
    {
        ActionResult<ResumenProyectoDto> result = null;
        bool esAdmin = Sesion.EsAdmin(User);

        try
        {
            BD.Abrir();

            // 1. Totales del proyecto (vista v_resumen_proyecto)
            SqlCommand cmd = new SqlCommand("SELECT * FROM v_resumen_proyecto WHERE id_proyecto = @id", BD.conexion);
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                reader.Close();
                result = NotFound(new { error = "NO_ENCONTRADO", mensaje = "El proyecto no existe" });
            }
            else
            {
                ResumenProyectoDto resumen = new ResumenProyectoDto();
                resumen.IdProyecto = Convert.ToInt32(reader["id_proyecto"]);
                resumen.Nombre = reader["nombre"].ToString();
                resumen.Estado = reader["estado"].ToString();
                resumen.TotalTareas = Convert.ToInt32(reader["total_tareas"]);
                resumen.TareasHechas = Convert.ToInt32(reader["tareas_hechas"]);
                resumen.Progreso = ProyectosBD.Porcentaje(resumen.TareasHechas, resumen.TotalTareas);
                resumen.HorasEstimadas = BD.LeerDecimal(reader["horas_estimadas"]);
                resumen.HorasReales = BD.LeerDecimal(reader["horas_reales"]);
                if (esAdmin)
                {
                    resumen.Presupuesto = BD.LeerDecimal(reader["presupuesto"]);
                    resumen.CosteReal = BD.LeerDecimal(reader["coste_real"]);
                }
                reader.Close();

                if (!PuedeVerProyecto(id))
                {
                    result = StatusCode(403, new { error = "SIN_PERMISO", mensaje = "No eres miembro de este proyecto" });
                }
                else
                {
                    // 2. Desglose por tarea y cuántas hay en cada estado

                    List<TareaDto> tareasProyecto = TareasBD.Listar(0, id, 0, "");
                    for (int i = 0; i < tareasProyecto.Count; i++)
                    {
                        TareaDto t = tareasProyecto[i];
                        ResumenTareaDto rt = new ResumenTareaDto();
                        rt.IdTarea = t.IdTarea;
                        rt.Titulo = t.Titulo;
                        rt.Estado = t.Estado;
                        rt.Bloqueada = t.Bloqueada;
                        rt.HorasEstimadas = t.HorasEstimadas;
                        rt.HorasReales = t.HorasReales;
                        resumen.PorTarea.Add(rt);

                        if (t.Estado == Estados.POR_HACER)
                        {
                            resumen.TareasPorEstado.PorHacer++;
                        }
                        if (t.Estado == Estados.EN_PROGRESO)
                        {
                            resumen.TareasPorEstado.EnProgreso++;
                        }
                        if (t.Estado == Estados.EN_REVISION)
                        {
                            resumen.TareasPorEstado.EnRevision++;
                        }
                        if (t.Estado == Estados.HECHO)
                        {
                            resumen.TareasPorEstado.Hecho++;
                        }
                        if (t.Bloqueada)
                        {
                            resumen.TareasBloqueadas++;
                        }
                    }

                    // 3. Desglose por persona: quien tiene tareas asignadas o ha imputado horas en el proyecto
                    SqlCommand cmdPersonas = new SqlCommand(
                        "SELECT u.id_usuario, u.nombre_usuario, u.nombre, u.coste_hora, " +
                        "       (SELECT ISNULL(SUM(a.horas_estimadas), 0) FROM tarea_asignacion a JOIN tarea t ON t.id_tarea = a.id_tarea " +
                        "         WHERE a.id_usuario = u.id_usuario AND t.id_proyecto = @id) AS horas_estimadas, " +
                        "       (SELECT ISNULL(SUM(r.horas), 0) FROM registro_horas r JOIN tarea t ON t.id_tarea = r.id_tarea " +
                        "         WHERE r.id_usuario = u.id_usuario AND t.id_proyecto = @id) AS horas_reales " +
                        "FROM usuario u " +
                        "WHERE u.id_usuario IN (SELECT a.id_usuario FROM tarea_asignacion a JOIN tarea t ON t.id_tarea = a.id_tarea WHERE t.id_proyecto = @id) " +
                        "   OR u.id_usuario IN (SELECT r.id_usuario FROM registro_horas r JOIN tarea t ON t.id_tarea = r.id_tarea WHERE t.id_proyecto = @id) " +
                        "ORDER BY u.nombre", BD.conexion);
                    cmdPersonas.Parameters.Clear();
                    cmdPersonas.Parameters.AddWithValue("@id", id);

                    reader = cmdPersonas.ExecuteReader();
                    while (reader.Read())
                    {
                        ResumenPersonaDto rp = new ResumenPersonaDto();
                        rp.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                        rp.Usuario = reader["nombre_usuario"].ToString();
                        rp.Nombre = reader["nombre"].ToString();
                        rp.HorasEstimadas = BD.LeerDecimal(reader["horas_estimadas"]);
                        rp.HorasReales = BD.LeerDecimal(reader["horas_reales"]);
                        if (esAdmin)
                        {
                            decimal costeHora = BD.LeerDecimal(reader["coste_hora"]);
                            rp.CosteHora = costeHora;
                            rp.Presupuesto = rp.HorasEstimadas * costeHora;
                            rp.CosteReal = rp.HorasReales * costeHora;
                        }
                        resumen.PorPersona.Add(rp);
                    }
                    reader.Close();

                    result = Ok(resumen);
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

    // ================= Métodos auxiliares =================

    // El ADMIN ve todos los proyectos; el técnico solo aquellos de los que es miembro.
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
    private string Validar(string nombre, DateOnly? inicio, DateOnly? fin, string estado)
    {
        string mensaje = "";
        if (string.IsNullOrWhiteSpace(nombre))
        {
            mensaje = "El nombre es obligatorio";
        }
        else if (inicio == null)
        {
            mensaje = "La fecha de inicio es obligatoria";
        }
        else if (fin != null && fin < inicio)
        {
            mensaje = "La fecha de fin no puede ser anterior a la de inicio";
        }
        else if (!Estados.EsEstadoProyecto(estado))
        {
            mensaje = "Estado de proyecto no válido";
        }
        return mensaje;
    }

    // Copia la lista quitando ids repetidos (si es null devuelve una lista vacía)
    private List<int> SinRepetidos(List<int> ids)
    {
        List<int> resultado = new List<int>();
        if (ids != null)
        {
            for (int i = 0; i < ids.Count; i++)
            {
                int id = ids[i];
                if (!resultado.Contains(id))
                {
                    resultado.Add(id);
                }
            }
        }
        return resultado;
    }

    // Inserta los miembros de un proyecto (la conexión ya está abierta)
    private void GuardarMiembros(int idProyecto, List<int> miembros)
    {
        SqlCommand cmd = new SqlCommand(
            "INSERT INTO miembros_proyecto (id_proyecto, id_usuario) VALUES (@idProyecto, @idUsuario)", BD.conexion);
        for (int i = 0; i < miembros.Count; i++)
        {
            int idUsuario = miembros[i];
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
            cmd.ExecuteNonQuery();
        }
    }
}
