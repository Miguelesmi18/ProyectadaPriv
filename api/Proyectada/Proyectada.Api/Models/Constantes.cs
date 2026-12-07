namespace Proyectada.Api.Models;

// Valores fijos del proyecto. Se guardan en constantes (const, con el nombre en MAYÚSCULAS
// como en clase) para no escribir los textos a mano en cada sitio y equivocarnos.

public static class Roles
{
    public const string ADMIN = "ADMIN";
    public const string TECNICO = "TECNICO";
}

public static class Clientes
{
    public const string ESCRITORIO = "ESCRITORIO";
    public const string MOVIL = "MOVIL";
}

public static class Estados
{
    // Estados de un proyecto
    public const string PLANIFICADO = "PLANIFICADO";
    public const string EN_CURSO = "EN_CURSO";
    public const string FINALIZADO = "FINALIZADO";
    public const string CANCELADO = "CANCELADO";

    // Estados de una tarea (BLOQUEADA no se guarda: se calcula con las dependencias)
    public const string POR_HACER = "POR_HACER";
    public const string EN_PROGRESO = "EN_PROGRESO";
    public const string EN_REVISION = "EN_REVISION";
    public const string HECHO = "HECHO";

    public static bool EsEstadoProyecto(string estado)
    {
        return estado == PLANIFICADO || estado == EN_CURSO || estado == FINALIZADO || estado == CANCELADO;
    }

    public static bool EsEstadoTarea(string estado)
    {
        return estado == POR_HACER || estado == EN_PROGRESO || estado == EN_REVISION || estado == HECHO;
    }

    public static bool EsPrioridad(string prioridad)
    {
        return prioridad == "BAJA" || prioridad == "MEDIA" || prioridad == "ALTA";
    }
}
