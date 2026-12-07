using Microsoft.Data.SqlClient;

namespace Proyectada.Api.Models;

// Consultas de proyectos que usan varios controladores.
// IMPORTANTE: la conexión BD.conexion tiene que estar ABIERTA antes de llamar a
// estos métodos. La abre y la cierra el controlador en su try / finally.
public static class ProyectosBD
{
    // Devuelve proyectos con su progreso y sus miembros.
    // Filtros (se ignoran si valen 0 o ""):
    //   idProyecto -> solo ese proyecto
    //   idMiembro  -> solo los proyectos de los que ese usuario es miembro (para el técnico)
    //   estado     -> solo los de ese estado
    public static List<ProyectoDto> Listar(int idProyecto, int idMiembro, string estado)
    {
        List<ProyectoDto> lista = new List<ProyectoDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT p.id_proyecto, p.nombre, p.descripcion, p.fecha_inicio, p.fecha_fin, p.estado, " +
            "       (SELECT COUNT(*) FROM tarea t WHERE t.id_proyecto = p.id_proyecto) AS total_tareas, " +
            "       (SELECT COUNT(*) FROM tarea t WHERE t.id_proyecto = p.id_proyecto AND t.estado = 'HECHO') AS tareas_hechas " +
            "FROM proyecto p " +
            "WHERE (@idProyecto = 0 OR p.id_proyecto = @idProyecto) " +
            "  AND (@idMiembro = 0 OR p.id_proyecto IN (SELECT id_proyecto FROM miembros_proyecto WHERE id_usuario = @idMiembro)) " +
            "  AND (@estado = '' OR p.estado = @estado) " +
            "ORDER BY p.fecha_inicio, p.id_proyecto", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
        cmd.Parameters.AddWithValue("@idMiembro", idMiembro);
        cmd.Parameters.AddWithValue("@estado", estado);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            ProyectoDto p = new ProyectoDto();
            p.IdProyecto = Convert.ToInt32(reader["id_proyecto"]);
            p.Nombre = reader["nombre"].ToString();
            p.Descripcion = BD.LeerTexto(reader["descripcion"]);
            p.FechaInicio = BD.LeerFecha(reader["fecha_inicio"]);
            p.FechaFin = BD.LeerFecha(reader["fecha_fin"]);
            p.Estado = reader["estado"].ToString();
            p.TotalTareas = Convert.ToInt32(reader["total_tareas"]);
            p.TareasHechas = Convert.ToInt32(reader["tareas_hechas"]);
            p.Progreso = Porcentaje(p.TareasHechas, p.TotalTareas);
            lista.Add(p);
        }
        reader.Close();

        for (int i = 0; i < lista.Count; i++)
        {
            ProyectoDto p = lista[i];
            p.Miembros = Miembros(p.IdProyecto);
        }
        return lista;
    }

    // Un solo proyecto (null si no existe)
    public static ProyectoDto Uno(int idProyecto)
    {
        ProyectoDto proyecto = null;
        List<ProyectoDto> lista = Listar(idProyecto, 0, "");
        if (lista.Count > 0)
        {
            proyecto = lista[0];
        }
        return proyecto;
    }

    public static List<MiembroDto> Miembros(int idProyecto)
    {
        List<MiembroDto> lista = new List<MiembroDto>();
        SqlCommand cmd = new SqlCommand(
            "SELECT u.id_usuario, u.nombre_usuario, u.nombre, u.apellidos " +
            "FROM miembros_proyecto m JOIN usuario u ON u.id_usuario = m.id_usuario " +
            "WHERE m.id_proyecto = @idProyecto ORDER BY u.nombre", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            MiembroDto m = new MiembroDto();
            m.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
            m.Usuario = reader["nombre_usuario"].ToString();
            m.Nombre = reader["nombre"].ToString();
            m.Apellidos = reader["apellidos"].ToString();
            lista.Add(m);
        }
        reader.Close();
        return lista;
    }

    public static bool Existe(int idProyecto)
    {
        SqlCommand cmd = new SqlCommand("SELECT COUNT(*) AS total FROM proyecto WHERE id_proyecto = @id", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", idProyecto);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    public static bool EsMiembro(int idProyecto, int idUsuario)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM miembros_proyecto WHERE id_proyecto = @idProyecto AND id_usuario = @idUsuario", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    // ¿Es un técnico activo? (solo ellos pueden ser miembros de un proyecto)
    public static bool EsTecnicoActivo(int idUsuario)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) AS total FROM usuario u JOIN rol r ON r.id_rol = u.id_rol " +
            "WHERE u.id_usuario = @id AND u.activo = 1 AND r.codigo = 'TECNICO'", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@id", idUsuario);
        return BD.LeerEntero(cmd, "total") > 0;
    }

    // Comprueba una lista de futuros miembros. Devuelve "" si todos son válidos,
    // o un mensaje de error con los ids que no lo son.
    public static string ValidarMiembros(List<int> ids)
    {
        List<int> malos = new List<int>();
        for (int i = 0; i < ids.Count; i++)
        {
            int id = ids[i];
            if (!EsTecnicoActivo(id))
            {
                malos.Add(id);
            }
        }

        string mensaje = "";
        if (malos.Count > 0)
        {
            // Unimos los ids con comas
            string lista = "";
            for (int i = 0; i < malos.Count; i++)
            {
                if (i > 0)
                {
                    lista = lista + ", ";
                }
                lista = lista + malos[i];
            }
            mensaje = "Solo pueden ser miembros técnicos activos (revisa: " + lista + ")";
        }
        return mensaje;
    }

    // Si el usuario tiene tareas asignadas en el proyecto devuelve su nombre de usuario;
    // si no tiene ninguna devuelve null.
    public static string NombreSiTieneTareas(int idProyecto, int idUsuario)
    {
        SqlCommand cmd = new SqlCommand(
            "SELECT TOP 1 u.nombre_usuario " +
            "FROM tarea_asignacion a " +
            "JOIN tarea t ON t.id_tarea = a.id_tarea " +
            "JOIN usuario u ON u.id_usuario = a.id_usuario " +
            "WHERE t.id_proyecto = @idProyecto AND a.id_usuario = @idUsuario", BD.conexion);
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

        string nombre = null;
        object resultado = BD.LeerValor(cmd, "nombre_usuario");
        if (resultado != null)
        {
            nombre = resultado.ToString();
        }
        return nombre;
    }

    public static int Porcentaje(int hechas, int total)
    {
        int porcentaje = 0;
        if (total != 0)
        {
            porcentaje = (int)Math.Round(100.0 * hechas / total);
        }
        return porcentaje;
    }
}
