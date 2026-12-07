namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// (DateOnly para las fechas y tipos con "?" que admiten null: decimal?, bool?)
// Clases que entran y salen por la API para las tareas, su subtarea,
// sus responsables (asignaciones) y sus dependencias.
// Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.

public class SubtareaDto
{
    public int IdSubtarea { get; set; }
    public string Titulo { get; set; }
    public bool Completada { get; set; }
}

public class ResponsableDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public decimal HorasEstimadas { get; set; }
}

public class DependenciaDto
{
    public int IdTareaPrevia { get; set; }
    public string Titulo { get; set; }
    public string Estado { get; set; }
}

// Sirve para la lista de tareas y para el detalle de una tarea
public class TareaDto
{
    public int IdTarea { get; set; }
    public int IdProyecto { get; set; }
    public string NombreProyecto { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Estado { get; set; }
    public string Prioridad { get; set; }
    public DateOnly? FechaInicioPrev { get; set; }
    public DateOnly? FechaFinPrev { get; set; }
    public DateOnly? FechaFinReal { get; set; }
    public bool Bloqueada { get; set; }
    public decimal HorasEstimadas { get; set; }
    public decimal HorasReales { get; set; }
    public List<ResponsableDto> Responsables { get; set; } = new List<ResponsableDto>();
    public List<DependenciaDto> Dependencias { get; set; } = new List<DependenciaDto>();
    public SubtareaDto Subtarea { get; set; }   // null si no tiene
}

public class TareaCrearDto
{
    public int IdProyecto { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Prioridad { get; set; }       // si no llega: MEDIA
    public DateOnly? FechaInicioPrev { get; set; }
    public DateOnly? FechaFinPrev { get; set; }
}

public class TareaEditarDto
{
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Prioridad { get; set; }
    public DateOnly? FechaInicioPrev { get; set; }
    public DateOnly? FechaFinPrev { get; set; }
    public DateOnly? FechaFinReal { get; set; }
}

public class EstadoDto
{
    public string Estado { get; set; }
}

public class SubtareaCrearDto
{
    public string Titulo { get; set; }
}

public class SubtareaEditarDto
{
    public string Titulo { get; set; }          // null = no se cambia
    public bool? Completada { get; set; }       // null = no se cambia
}

public class AsignacionDto
{
    public int IdTarea { get; set; }
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public decimal HorasEstimadas { get; set; }
    public decimal HorasReales { get; set; }
}

public class AsignacionEditarDto
{
    public decimal? HorasEstimadas { get; set; }
}

public class DependenciaCrearDto
{
    public int IdTareaPrevia { get; set; }
}
