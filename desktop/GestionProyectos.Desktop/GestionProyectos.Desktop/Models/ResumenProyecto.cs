using System.Collections.Generic;

namespace GestionProyectos.Desktop.Models
{
    // GET /api/proyectos/{id}/resumen (pantalla de Estadísticas).
    // Presupuesto y coste solo llegan si el usuario es ADMIN.
    public class ResumenProyecto
    {
        public int IdProyecto { get; set; }
        public string Nombre { get; set; }
        public string Estado { get; set; }
        public int TotalTareas { get; set; }
        public int TareasHechas { get; set; }
        public int Progreso { get; set; }
        public TareasPorEstado TareasPorEstado { get; set; }   // cuántas tareas hay en cada estado
        public int TareasBloqueadas { get; set; }
        public decimal HorasEstimadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal? Presupuesto { get; set; }
        public decimal? CosteReal { get; set; }
        public List<ResumenPersona> PorPersona { get; set; }
        public List<ResumenTarea> PorTarea { get; set; }
    }

    // En el JSON llega así: { "porHacer": 5, "enProgreso": 2, "enRevision": 0, "hecho": 3 }
    public class TareasPorEstado
    {
        public int PorHacer { get; set; }
        public int EnProgreso { get; set; }
        public int EnRevision { get; set; }
        public int Hecho { get; set; }
    }

    public class ResumenPersona
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public decimal HorasEstimadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal? CosteHora { get; set; }
        public decimal? Presupuesto { get; set; }
        public decimal? CosteReal { get; set; }
    }

    public class ResumenTarea
    {
        public int IdTarea { get; set; }
        public string Titulo { get; set; }
        public string Estado { get; set; }
        public bool Bloqueada { get; set; }
        public decimal HorasEstimadas { get; set; }
        public decimal HorasReales { get; set; }
    }
}
