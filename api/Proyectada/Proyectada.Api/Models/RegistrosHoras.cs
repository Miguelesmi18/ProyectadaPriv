namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// (DateOnly para las fechas y tipos con "?" que admiten null: decimal?, bool?)
// Clases que entran y salen por la API para las horas imputadas.
// Por qué: las columnas son DATE, el contrato pide YYYY-MM-DD y algunos campos son opcionales.

public class RegistroHorasDto
{
    public int IdRegistro { get; set; }
    public int IdTarea { get; set; }
    public string TituloTarea { get; set; }
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public DateOnly? Fecha { get; set; }
    public decimal Horas { get; set; }
    public string Comentario { get; set; }
}

public class RegistroHorasCrearDto
{
    public int IdTarea { get; set; }
    public DateOnly? Fecha { get; set; }
    public decimal? Horas { get; set; }
    public string Comentario { get; set; }
}

public class RegistroHorasEditarDto
{
    public DateOnly? Fecha { get; set; }
    public decimal? Horas { get; set; }
    public string Comentario { get; set; }
}
