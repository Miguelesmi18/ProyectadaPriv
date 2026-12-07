using System;

namespace GestionProyectos.Desktop.Models
{
    // Pequeñas funciones para escribir nombres, fechas, horas y euros
    // siempre igual en todas las pantallas.
    public static class Formato
    {
        // ("Laura", "Rodríguez") → "LR"
        public static string Iniciales(string nombre, string apellidos)
        {
            string resultado = "";
            if (!string.IsNullOrEmpty(nombre))
            {
                resultado = resultado + nombre.Substring(0, 1);
            }
            if (!string.IsNullOrEmpty(apellidos))
            {
                resultado = resultado + apellidos.Substring(0, 1);
            }
            return resultado.ToUpper();
        }

        // ("Borja", "Delgado") → "Borja D."
        public static string NombreCorto(string nombre, string apellidos)
        {
            if (string.IsNullOrEmpty(apellidos))
            {
                return nombre;
            }
            return nombre + " " + apellidos.Substring(0, 1) + ".";
        }

        // 1 → "1 tarea"     3 → "3 tareas"
        public static string Tareas(int numero)
        {
            if (numero == 1)
            {
                return "1 tarea";
            }
            return numero + " tareas";
        }

        // 3.5 → "3,5 h"     6 → "6 h"
        public static string Horas(decimal horas)
        {
            return horas.ToString("0.##") + " h";
        }

        // 4650 → "4.650 €"
        public static string Euros(decimal euros)
        {
            return euros.ToString("#,##0.##") + " €";
        }

        // Fecha en formato dd/MM/yyyy (o "—" si no hay fecha)
        public static string Fecha(DateTime? fecha)
        {
            if (fecha == null)
            {
                return "—";
            }
            return fecha.Value.ToString("dd/MM/yyyy");
        }

        // Fecha para enviar a la API: "2026-11-30" (null si no hay fecha)
        public static string FechaApi(DateTime? fecha)
        {
            if (fecha == null)
            {
                return null;
            }
            return fecha.Value.ToString("yyyy-MM-dd");
        }

        // Fecha corta: "30/11"
        public static string FechaCorta(DateTime? fecha)
        {
            if (fecha == null)
            {
                return "—";
            }
            return fecha.Value.ToString("dd/MM");
        }

        // Corta un texto largo y le pone "…" al final
        public static string Cortar(string texto, int maximo)
        {
            if (texto == null)
            {
                return "";
            }
            if (texto.Length <= maximo)
            {
                return texto;
            }
            return texto.Substring(0, maximo - 1) + "…";
        }
    }
}
