using System;

namespace GestionProyectos.Desktop.Models
{
    // Horas que un técnico ha imputado a una tarea un día concreto.
    // En el escritorio solo se consultan: las imputa el técnico desde el móvil.
    public class RegistroHoras
    {
        public int IdRegistro { get; set; }
        public int IdTarea { get; set; }
        public string TituloTarea { get; set; }
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Horas { get; set; }
        public string Comentario { get; set; }
    }
}
