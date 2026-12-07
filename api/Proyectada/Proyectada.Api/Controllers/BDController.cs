using Microsoft.Data.SqlClient;

namespace Proyectada.Api.Controllers;

// Helper de clase para traducir los errores de SQL Server a un mensaje entendible
// (como BdController.MissatgeError en el vídeo de control de errores).
// Se usa en el catch de todos los controladores.
public static class BDController
{
    public static string VisErrors(SqlException ex)
    {
        string mensaje = "";
        switch (ex.Number)
        {
            case 2:
            case 53:
                mensaje = "No se puede conectar a la base de datos. Revisa el Server de la cadena GestionProyectos en appsettings.json.";
                break;
            case -2:
                mensaje = "La base de datos ha tardado demasiado en responder.";
                break;
            case 547:
                mensaje = "El registro tiene datos relacionados.";
                break;
            case 2627:
            case 2601:
                mensaje = "Registro duplicado.";
                break;
            case 18456:
                mensaje = "Usuario o contraseña de la base de datos incorrectos. Revisa la cadena GestionProyectos en appsettings.json.";
                break;
            default:
                mensaje = "Error SQL (" + ex.Number + "): " + ex.Message;
                break;
        }
        return mensaje;
    }
}
