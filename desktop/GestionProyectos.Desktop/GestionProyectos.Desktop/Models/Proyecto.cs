using System;
using System.Collections.Generic;

namespace GestionProyectos.Desktop.Models
{
    // Un proyecto tal y como lo devuelve la API (GET /api/proyectos).
    public class Proyecto
    {
        public int IdProyecto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }   // el "?" significa que puede no tener fecha
        public string Estado { get; set; }        // PLANIFICADO, EN_CURSO, FINALIZADO o CANCELADO
        public int TotalTareas { get; set; }
        public int TareasHechas { get; set; }
        public int Progreso { get; set; }         // de 0 a 100, lo calcula la API
        public List<Miembro> Miembros { get; set; }

        public Proyecto()
        {
            Miembros = new List<Miembro>();
        }

        public string EstadoTexto()
        {
            if (Estado == "PLANIFICADO")
            {
                return "Planificado";
            }
            if (Estado == "EN_CURSO")
            {
                return "En curso";
            }
            if (Estado == "FINALIZADO")
            {
                return "Finalizado";
            }
            if (Estado == "CANCELADO")
            {
                return "Cancelado";
            }
            return Estado;
        }

        // "01/10/2026 → 20/12/2026"
        public string Fechas()
        {
            return Formato.Fecha(FechaInicio) + " → " + Formato.Fecha(FechaFin);
        }
    }

    // Un técnico que es miembro de un proyecto
    public class Miembro
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        public string NombreCompleto()
        {
            return Nombre + " " + Apellidos;
        }

        public string Iniciales()
        {
            return Formato.Iniciales(Nombre, Apellidos);
        }

        // "Borja D."
        public string NombreCorto()
        {
            return Formato.NombreCorto(Nombre, Apellidos);
        }
    }

    // Lo que se envía a la API para crear (POST) o editar (PUT) un proyecto
    public class ProyectoGuardar
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        // Las fechas se envían como texto "2026-11-02" (Formato.FechaApi), que es lo que espera la API
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public string Estado { get; set; }
        public List<int> Miembros { get; set; }   // ids de los técnicos (la lista completa)
    }
}
