using Microsoft.Data.SqlClient;

namespace Proyectada.Api.Models;

// Consultas de tareas que usan varios controladores (Tareas, Proyectos y Usuarios).
// IMPORTANTE: la conexión BD.conexion tiene que estar ABIERTA antes de llamar a
// estos métodos. La abre y la cierra el controlador en su try / finally.
public static class TareasBD
{
    // Devuelve tareas con sus responsables, dependencias y subtarea.
    // Cada filtro se ignora si vale 0 (números) o "" (texto):
    //   Listar(5, 0, 0, "")  -> solo la tarea 5
    //   Listar(0, 1, 0, "")  -> las tareas del proyecto 1
    //   Listar(0, 0, 2, "")  -> las tareas asignadas al usuario 2
    public static List<TareaDto> Listar(int idTarea, int idProyecto, int idUsuario, string estado)
    {
        List<TareaDto> lista = new List<TareaDto>();

        // "previas_sin_acabar" cuenta las tareas previas que no están HECHO:
        // si hay alguna, la tarea está bloqueada.
        SqlCommand cmd = new SqlCommand(
            "SELECT t.id_tarea, t.id_proyecto, p.nombre AS nombre_proyecto, t.titulo, t.descripcion, " +
            "       t.estado, t.prioridad, t.fecha_inicio_prev, t.fecha_fin_prev, t.fecha_fin_real, " +
            "       (SELECT COUNT(*) FROM tarea_dependencia d JOIN tarea pr ON pr.id_tarea = d.id_tarea_previa " +
            "         WHERE d.id_tarea = t.id_tarea AND pr.estado <> 'HECHO') AS previas_sin_acabar, " +
            "       (SELECT ISNULL(SUM(a.horas_estimadas), 0) FROM tarea_asignacion a WHERE a.id_tarea = t.id_tarea) AS horas_estimadas, " +
            "       (SELECT ISNULL(SUM(r.horas), 0) FROM registro_horas r WHERE r.id_tarea = t.id_tarea) AS horas_reales " +
            "FROM tarea t JOIN proyecto p ON p.id_proyecto = t.id_proyecto " +
            "WHERE (@idTarea = 0 OR t.id_tarea = @idTarea) " +
            "  AND (@idProyecto = 0 OR t.id_proyecto = @idProyecto) " +
            "  AND (@idUsuario = 0 OR t.id_tarea IN (SELECT id_tarea FROM tarea_asignacion WHERE id_usuario = @idUsuario)) " +
            "  AND (@estado = '' OR t.estado = @estado) " +
            "ORDER BY t.id_proyecto, t.id_tarea", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);
        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
        cmd.Parameters.AddWithValue("@estado", estado);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            TareaDto t = new TareaDto();
            t.IdTarea = Convert.ToInt32(reader["id_tarea"]);
            t.IdProyecto = Convert.ToInt32(reader["id_proyecto"]);
            t.NombreProyecto = reader["nombre_proyecto"].ToString();
            t.Titulo = reader["titulo"].ToString();
            t.Descripcion = BD.LeerTexto(reader["descripcion"]);
            t.Estado = reader["estado"].ToString();
            t.Prioridad = reader["prioridad"].ToString();
            t.FechaInicioPrev = BD.LeerFecha(reader["fecha_inicio_prev"]);
            t.FechaFinPrev = BD.LeerFecha(reader["fecha_fin_prev"]);
            t.FechaFinReal = BD.LeerFecha(reader["fecha_fin_real"]);
            t.Bloqueada = Convert.ToInt32(reader["previas_sin_acabar"]) > 0;
            t.HorasEstimadas = BD.LeerDecimal(reader["horas_estimadas"]);
            t.HorasReales = BD.LeerDecimal(reader["horas_reales"]);
            lista.Add(t);
        }
        // Hay que cerrar el reader antes de lanzar otra consulta con la misma conexión
        reader.Close();

        for (int i = 0; i < lista.Count; i++)
        {
            TareaDto t = lista[i];
            t.Responsables = Responsables(t.IdTarea);
            t.Dependencias = Dependencias(t.IdTarea);
            t.Subtarea = Subtarea(t.IdTarea);
        }

        return lista;
    }

    // Una sola tarea (null si no existe)
    public static TareaDto Una(int idTarea)
    {
        TareaDto tarea = null;
        List<TareaDto> lista = Listar(idTarea, 0, 0, "");
        if (lista.Count > 0)
        {
            tarea = lista[0];
        }
        return tarea;
    }

    public static List<ResponsableDto> Responsables(int idTarea)
    {
        List<ResponsableDto> lista = new List<ResponsableDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT a.id_usuario, u.nombre_usuario, u.nombre, u.apellidos, a.horas_estimadas " +
            "FROM tarea_asignacion a JOIN usuario u ON u.id_usuario = a.id_usuario " +
            "WHERE a.id_tarea = @idTarea ORDER BY u.nombre", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ResponsableDto r = new ResponsableDto();
            r.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
            r.Usuario = reader["nombre_usuario"].ToString();
            r.Nombre = reader["nombre"].ToString();
            r.Apellidos = reader["apellidos"].ToString();
            r.HorasEstimadas = BD.LeerDecimal(reader["horas_estimadas"]);
            lista.Add(r);
        }
        reader.Close();
        return lista;
    }

    // Tareas previas (las que tienen que acabar antes) con su estado
    public static List<DependenciaDto> Dependencias(int idTarea)
    {
        List<DependenciaDto> lista = new List<DependenciaDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT d.id_tarea_previa, pr.titulo, pr.estado " +
            "FROM tarea_dependencia d JOIN tarea pr ON pr.id_tarea = d.id_tarea_previa " +
            "WHERE d.id_tarea = @idTarea ORDER BY d.id_tarea_previa", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            DependenciaDto d = new DependenciaDto();
            d.IdTareaPrevia = Convert.ToInt32(reader["id_tarea_previa"]);
            d.Titulo = reader["titulo"].ToString();
            d.Estado = reader["estado"].ToString();
            lista.Add(d);
        }
        reader.Close();
        return lista;
    }

    // La subtarea de una tarea (null si no tiene)
    public static SubtareaDto Subtarea(int idTarea)
    {
        SubtareaDto s = null;
        SqlCommand cmd = new SqlCommand(
            "SELECT id_subtarea, titulo, completada FROM subtarea WHERE id_tarea = @idTarea", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);

        SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            s = new SubtareaDto();
            s.IdSubtarea = Convert.ToInt32(reader["id_subtarea"]);
            s.Titulo = reader["titulo"].ToString();
            s.Completada = Convert.ToBoolean(reader["completada"]);
        }
        reader.Close();
        return s;
    }

    // Responsables de una tarea con las horas que ya han imputado.
    // Si idUsuario es 0 devuelve todos; si no, solo ese usuario.
    public static List<AsignacionDto> Asignaciones(int idTarea, int idUsuario)
    {
        List<AsignacionDto> lista = new List<AsignacionDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT a.id_tarea, a.id_usuario, u.nombre_usuario, u.nombre, u.apellidos, a.horas_estimadas, " +
            "       (SELECT ISNULL(SUM(r.horas), 0) FROM registro_horas r " +
            "         WHERE r.id_tarea = a.id_tarea AND r.id_usuario = a.id_usuario) AS horas_reales " +
            "FROM tarea_asignacion a JOIN usuario u ON u.id_usuario = a.id_usuario " +
            "WHERE a.id_tarea = @idTarea AND (@idUsuario = 0 OR a.id_usuario = @idUsuario) " +
            "ORDER BY u.nombre", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            AsignacionDto a = new AsignacionDto();
            a.IdTarea = Convert.ToInt32(reader["id_tarea"]);
            a.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
            a.Usuario = reader["nombre_usuario"].ToString();
            a.Nombre = reader["nombre"].ToString();
            a.Apellidos = reader["apellidos"].ToString();
            a.HorasEstimadas = BD.LeerDecimal(reader["horas_estimadas"]);
            a.HorasReales = BD.LeerDecimal(reader["horas_reales"]);
            lista.Add(a);
        }
        reader.Close();
        return lista;
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.
    // Registros de horas. Filtros: idTarea (0 = todas), idUsuario (0 = todos),
    // desde / hasta (null = sin límite). Los más recientes primero.
    public static List<RegistroHorasDto> Horas(int idTarea, int idUsuario, DateOnly? desde, DateOnly? hasta)
    {
        List<RegistroHorasDto> lista = new List<RegistroHorasDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT r.id_registro, r.id_tarea, t.titulo, r.id_usuario, u.nombre_usuario, r.fecha, r.horas, r.comentario " +
            "FROM registro_horas r " +
            "JOIN tarea t ON t.id_tarea = r.id_tarea " +
            "JOIN usuario u ON u.id_usuario = r.id_usuario " +
            "WHERE (@idTarea = 0 OR r.id_tarea = @idTarea) " +
            "  AND (@idUsuario = 0 OR r.id_usuario = @idUsuario) " +
            "  AND (@desde IS NULL OR r.fecha >= @desde) " +
            "  AND (@hasta IS NULL OR r.fecha <= @hasta) " +
            "ORDER BY r.fecha DESC, r.id_registro DESC", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
        cmd.Parameters.AddWithValue("@desde", BD.Fecha(desde));
        cmd.Parameters.AddWithValue("@hasta", BD.Fecha(hasta));

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            RegistroHorasDto r = new RegistroHorasDto();
            r.IdRegistro = Convert.ToInt32(reader["id_registro"]);
            r.IdTarea = Convert.ToInt32(reader["id_tarea"]);
            r.TituloTarea = reader["titulo"].ToString();
            r.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
            r.Usuario = reader["nombre_usuario"].ToString();
            r.Fecha = BD.LeerFecha(reader["fecha"]);
            r.Horas = BD.LeerDecimal(reader["horas"]);
            r.Comentario = BD.LeerTexto(reader["comentario"]);
            lista.Add(r);
        }
        reader.Close();
        return lista;
    }

    // Id del proyecto de una tarea (0 si la tarea no existe)
    public static int IdProyectoDe(int idTarea)
    {
        SqlCommand cmd = new SqlCommand("SELECT id_proyecto FROM tarea WHERE id_tarea = @idTarea", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);

        // BD.LeerValor devuelve la columna indicada de la primera fila (null si no hay filas)
        int idProyecto = 0;
        object resultado = BD.LeerValor(cmd, "id_proyecto");
        if (resultado != null)
        {
            idProyecto = Convert.ToInt32(resultado);
        }
        return idProyecto;
    }

    // ¿Alguna tarea previa no está HECHO?
    public static bool EstaBloqueada(int idTarea)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM tarea_dependencia d JOIN tarea pr ON pr.id_tarea = d.id_tarea_previa " +
            "WHERE d.id_tarea = @idTarea AND pr.estado <> 'HECHO'", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    public static bool EstaAsignado(int idTarea, int idUsuario)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM tarea_asignacion WHERE id_tarea = @idTarea AND id_usuario = @idUsuario", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idTarea", idTarea);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    // ¿Si "idTarea" pasa a depender de "idPrevia" se crea un ciclo?
    // Vamos mirando hacia atrás las previas de idPrevia, y las previas de esas...
    // Si en algún momento aparece idTarea, habría un ciclo (A espera a B y B espera a A).
    public static bool CreaCiclo(int idTarea, int idPrevia)
    {
        List<int> pendientes = new List<int>();
        List<int> vistas = new List<int>();
        pendientes.Add(idPrevia);

        // El bucle termina cuando no quedan tareas por mirar o cuando se encuentra el ciclo
        bool ciclo = false;
        while (pendientes.Count > 0 && !ciclo)
        {
            int actual = pendientes[0];
            pendientes.RemoveAt(0);

            if (actual == idTarea)
            {
                ciclo = true;
            }
            else if (!vistas.Contains(actual))
            {
                vistas.Add(actual);

                SqlCommand cmd = new SqlCommand(
                    "SELECT id_tarea_previa FROM tarea_dependencia WHERE id_tarea = @id", BD.conexion);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", actual);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    pendientes.Add(Convert.ToInt32(reader["id_tarea_previa"]));
                }
                reader.Close();
            }
        }
        return ciclo;
    }
}
