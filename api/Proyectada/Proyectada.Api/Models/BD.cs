using Microsoft.Data.SqlClient;

namespace Proyectada.Api.Models;

// Igual que en clase: una sola conexión estática que usan todos los controladores
// (BD.conexion). Se crea en Program.cs con la cadena de appsettings.json.
public static class BD
{
    public static SqlConnection conexion { get; set; }

    // Esta parte es de información externa que no sale en los vídeos
    // (Monitor: un cerrojo para que solo una petición use la conexión a la vez).
    // Por qué: como la conexión es una sola para toda la API, si llegan dos peticiones a la vez
    // (el móvil y el escritorio, o dos pantallas del móvil) una la cerraba mientras la otra
    // la estaba usando y la API se quedaba dando error 500. Con el cerrojo, la segunda
    // petición espera a que la primera cierre la conexión.
    private static object cerrojo = new object();

    // Abre la conexión (en lugar de conexion.Open()). Va en el try de cada acción.
    public static void Abrir()
    {
        Monitor.Enter(cerrojo);
        try
        {
            conexion.Open();
        }
        catch
        {
            Monitor.Exit(cerrojo);
            throw;
        }
    }

    // Cierra la conexión si está abierta (en lugar de conexion.Close()). Va en el finally.
    public static void Cerrar()
    {
        try
        {
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }
        finally
        {
            if (Monitor.IsEntered(cerrojo))
            {
                Monitor.Exit(cerrojo);
            }
        }
    }

    // Lee la columna indicada de la primera fila de una consulta que devuelve un solo dato
    // (un COUNT(*) AS total, el id recién creado con SCOPE_IDENTITY() AS id, un título...).
    // Igual que en el vídeo "Selects ADO NET": ExecuteReader + if (reader.Read()) + reader["columna"].
    // Devuelve null si la consulta no devuelve ninguna fila. La conexión ya tiene que estar abierta.
    public static object LeerValor(SqlCommand cmd, string columna)
    {
        object valor = null;
        SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            valor = reader[columna];
        }
        reader.Close();
        return valor;
    }

    // Igual que LeerValor, pero devuelve un número entero (0 si no hay fila o es NULL)
    public static int LeerEntero(SqlCommand cmd, string columna)
    {
        int numero = 0;
        object valor = LeerValor(cmd, columna);
        if (valor != null && valor != DBNull.Value)
        {
            numero = Convert.ToInt32(valor);
        }
        return numero;
    }

    // AddWithValue no acepta null. Si un campo opcional viene vacío
    // (email, descripción, comentario...) hay que mandar DBNull.Value.
    public static object Nulo(object valor)
    {
        object resultado = valor;
        if (valor == null)
        {
            resultado = DBNull.Value;
        }
        return resultado;
    }

    // Esta parte es de información externa que no sale en los vídeos
    // DateOnly es un DateTime sin hora: encaja con las columnas DATE y sale en el JSON como "2026-11-02".
    // Fecha sin hora (DateOnly) -> DateTime, que es lo que entiende SQL Server
    // Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.
    public static object Fecha(DateOnly? fecha)
    {
        object resultado = DBNull.Value;
        if (fecha != null)
        {
            resultado = fecha.Value.ToDateTime(new TimeOnly(0, 0));
        }
        return resultado;
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.
    // Lee una columna DATE. Devuelve null si en la base de datos está a NULL.
    public static DateOnly? LeerFecha(object valor)
    {
        DateOnly? fecha = null;
        if (valor != DBNull.Value)
        {
            fecha = DateOnly.FromDateTime(Convert.ToDateTime(valor));
        }
        return fecha;
    }

    // Lee una columna de texto que puede estar a NULL
    public static string LeerTexto(object valor)
    {
        string texto = null;
        if (valor != DBNull.Value)
        {
            texto = valor.ToString();
        }
        return texto;
    }

    // Lee un número decimal (si es NULL devuelve 0)
    public static decimal LeerDecimal(object valor)
    {
        decimal numero = 0;
        if (valor != DBNull.Value)
        {
            numero = Convert.ToDecimal(valor);
        }
        return numero;
    }
}
