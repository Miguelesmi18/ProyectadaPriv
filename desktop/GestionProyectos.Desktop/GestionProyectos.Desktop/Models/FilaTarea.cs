namespace GestionProyectos.Desktop.Models
{
    // Una fila de la tabla de tareas de Estadísticas (D09).
    // Son propiedades { get; set; } para poder enlazarlas al DataGridView con DataPropertyName,
    // como en el vídeo "M06 P2 07 DataGridView".
    public class FilaTarea
    {
        public string Tarea { get; set; }
        public string Responsables { get; set; }
        public decimal Estimadas { get; set; }
        public decimal Reales { get; set; }
        public string Desviacion { get; set; }
        public decimal Coste { get; set; }

        // Textos que se ven en la tabla ("6 h", "162,5 €")
        public string EstimadasTexto { get; set; }
        public string RealesTexto { get; set; }
        public string CosteTexto { get; set; }
    }
}
