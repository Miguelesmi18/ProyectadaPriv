using System;
using System.Collections.Generic;

namespace GestionProyectos.Desktop.Models
{
    // Una tarea tal y como la devuelve la API.
    public class Tarea
    {
        public int IdTarea { get; set; }
        public int IdProyecto { get; set; }
        public string NombreProyecto { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }        // POR_HACER, EN_PROGRESO, EN_REVISION o HECHO
        public string Prioridad { get; set; }     // BAJA, MEDIA o ALTA
        public DateTime? FechaInicioPrev { get; set; }
        public DateTime? FechaFinPrev { get; set; }
        public DateTime? FechaFinReal { get; set; }

        // La API lo calcula: true si alguna tarea previa no está terminada
        public bool Bloqueada { get; set; }

        public decimal HorasEstimadas { get; set; }   // suma de las de cada responsable
        public decimal HorasReales { get; set; }

        public List<Responsable> Responsables { get; set; }
        public Subtarea Subtarea { get; set; }        // una o ninguna (null)

        // Solo llegan en el detalle (GET /api/tareas/{id}) o pidiéndolas aparte
        public List<Dependencia> Dependencias { get; set; }

        // No viene de la API: lo calculamos nosotros. Cuántas tareas esperan a esta.
        // Si es mayor que 0, la tarea es "crítica".
        public int BloqueaA;

        public Tarea()
        {
            Responsables = new List<Responsable>();
            Dependencias = new List<Dependencia>();
        }

        public bool Terminada()
        {
            return Estado == "HECHO";
        }

        // Columna del tablero donde va la tarea.
        // «Bloqueada» no es un estado guardado: es una columna aparte.
        public string Columna()
        {
            if (Bloqueada && !Terminada())
            {
                return "BLOQUEADA";
            }
            return Estado;
        }
    }

    // Un técnico responsable de una tarea, con sus horas estimadas
    public class Responsable
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public decimal HorasEstimadas { get; set; }

        public string Iniciales()
        {
            return Formato.Iniciales(Nombre, Apellidos);
        }
    }

    // Una tarea previa: la tarea actual no puede empezar hasta que esta termine
    public class Dependencia
    {
        public int IdTareaPrevia { get; set; }
        public string Titulo { get; set; }
        public string Estado { get; set; }
    }

    // Una asignación (GET /api/tareas/{id}/asignaciones): incluye las horas reales
    public class Asignacion
    {
        public int IdTarea { get; set; }
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public decimal HorasEstimadas { get; set; }
        public decimal HorasReales { get; set; }
    }

    // La subtarea de una tarea (como mucho una)
    public class Subtarea
    {
        public int IdSubtarea { get; set; }
        public string Titulo { get; set; }
        public bool Completada { get; set; }
    }

    // Lo que se envía para crear (POST) o editar (PUT) una tarea
    public class TareaGuardar
    {
        public int IdProyecto { get; set; }       // solo se usa al crear
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Prioridad { get; set; }
        // Las fechas se envían como texto "2026-11-02" (Formato.FechaApi), que es lo que espera la API
        public string FechaInicioPrev { get; set; }
        public string FechaFinPrev { get; set; }
        public string FechaFinReal { get; set; }   // null si no ha terminado
    }
}
