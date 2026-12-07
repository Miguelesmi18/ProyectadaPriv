namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// (DateOnly para las fechas y tipos con "?" que admiten null: decimal?, bool?)
// Clases que entran y salen por la API para los proyectos y su resumen.
// DateOnly es una fecha sin hora: así el JSON sale como "2026-11-02" (YYYY-MM-DD).
// Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.

public class MiembroDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
}

public class ProyectoDto
{
    public int IdProyecto { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateOnly? FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; }
    public int TotalTareas { get; set; }
    public int TareasHechas { get; set; }
    public int Progreso { get; set; }
    public List<MiembroDto> Miembros { get; set; } = new List<MiembroDto>();
}

public class ProyectoCrearDto
{
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateOnly? FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; }        // si no llega: PLANIFICADO
    public List<int> Miembros { get; set; }
}

public class ProyectoEditarDto
{
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateOnly? FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public string Estado { get; set; }
    public List<int> Miembros { get; set; }   // lista completa: sustituye a la anterior (null = no se tocan)
}

public class IdUsuarioDto
{
    public int IdUsuario { get; set; }
}

// ---------- Resumen del proyecto ----------
public class TareasPorEstadoDto
{
    public int PorHacer { get; set; }
    public int EnProgreso { get; set; }
    public int EnRevision { get; set; }
    public int Hecho { get; set; }
}

public class ResumenPersonaDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public decimal HorasEstimadas { get; set; }
    public decimal HorasReales { get; set; }
    // Solo los ve el ADMIN; para el técnico van a null
    public decimal? CosteHora { get; set; }
    public decimal? Presupuesto { get; set; }
    public decimal? CosteReal { get; set; }
}

public class ResumenTareaDto
{
    public int IdTarea { get; set; }
    public string Titulo { get; set; }
    public string Estado { get; set; }
    public bool Bloqueada { get; set; }
    public decimal HorasEstimadas { get; set; }
    public decimal HorasReales { get; set; }
}

public class ResumenProyectoDto
{
    public int IdProyecto { get; set; }
    public string Nombre { get; set; }
    public string Estado { get; set; }
    public int TotalTareas { get; set; }
    public int TareasHechas { get; set; }
    public int Progreso { get; set; }
    // Cuántas tareas hay en cada estado: { "porHacer": 2, "enProgreso": 1, "enRevision": 0, "hecho": 1 }
    public TareasPorEstadoDto TareasPorEstado { get; set; } = new TareasPorEstadoDto();
    public int TareasBloqueadas { get; set; }
    public decimal HorasEstimadas { get; set; }
    public decimal HorasReales { get; set; }
    // Solo los ve el ADMIN; para el técnico van a null
    public decimal? Presupuesto { get; set; }
    public decimal? CosteReal { get; set; }
    public List<ResumenPersonaDto> PorPersona { get; set; } = new List<ResumenPersonaDto>();
    public List<ResumenTareaDto> PorTarea { get; set; } = new List<ResumenTareaDto>();
}
