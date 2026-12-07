using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (List.Sort con un método de comparación)
    // Por qué: las horas registradas de la tarea se listan ordenadas por fecha
    // D15b · No se puede eliminar (409).
    // Sale cuando DELETE /api/tareas/{id} responde 409 porque la tarea ya tiene horas registradas.
    // Enseña esas horas (GET /api/tareas/{id}/horas) para que el ADMIN entienda por qué.
    // «Entendido» cierra la ventana y se vuelve a D07 sin hacer nada más.
    public class FormTareaConHoras : FormAvisoTarea
    {
        // Si hay muchos registros, enseñamos solo los primeros para que la ventana quepa en pantalla
        private const int MAXIMO_FILAS = 5;

        public FormTareaConHoras(Tarea tarea, Proyecto proyecto, List<RegistroHoras> horas)
            : base("Esta tarea no se puede eliminar",
                   "Ya tiene horas registradas y se conservan para los informes y la facturación del proyecto.",
                   "🕒", Theme.Accent, ColorTranslator.FromHtml("#FFF4E0"))
        {
            EmpezarCaja(tarea, proyecto);

            // Total de horas: "HORAS REGISTRADAS · 3,5 h"
            decimal total = 0;
            for (int i = 0; i < horas.Count; i++)
            {
                RegistroHoras r = horas[i];
                total = total + r.Horas;
            }

            if (horas.Count == 0)
            {
                // No se han podido pedir las horas a la API: el aviso sale igual, sin la lista
                TituloSeccion("HORAS REGISTRADAS");
                FilaCaja("🕒", ColorTranslator.FromHtml("#B26A00"), "Tiene horas registradas",
                         "No se ha podido cargar el detalle. Puedes verlo en la pestaña Estadísticas.");
            }
            else
            {
                TituloSeccion("HORAS REGISTRADAS · " + Formato.Horas(total));

                // Primero las más antiguas
                horas.Sort(CompararPorFecha);

                for (int i = 0; i < horas.Count && i < MAXIMO_FILAS; i++)
                {
                    RegistroHoras r = horas[i];

                    // "Sergi García · 2 h"   y debajo   "05/11 · Maquetar el gráfico de barras"
                    string negrita = NombreDe(r, tarea, proyecto) + " · " + Formato.Horas(r.Horas);
                    string detalle = r.Fecha.ToString("dd/MM");
                    if (!string.IsNullOrEmpty(r.Comentario))
                    {
                        detalle = detalle + " · " + r.Comentario;
                    }

                    FilaCaja("🕒", ColorTranslator.FromHtml("#B26A00"), negrita, detalle);
                }

                // "y 3 registros más"
                if (horas.Count > MAXIMO_FILAS)
                {
                    int resto = horas.Count - MAXIMO_FILAS;
                    string texto = "y " + resto + " registros más";
                    if (resto == 1)
                    {
                        texto = "y 1 registro más";
                    }
                    FilaCaja("…", Theme.PorHacer, texto, "Están todos en la pestaña Estadísticas del proyecto.");
                }
            }
            TerminarCaja();

            // Nota azul con las opciones que tiene el ADMIN
            PonerNota("Opciones: pasar la tarea a Hecho, o que el técnico borre sus registros desde el móvil y volver a intentarlo.",
                      Theme.PrimarySoft, ColorTranslator.FromHtml("#C9D2FF"), Theme.PrimaryDark);

            // Un solo botón: «Entendido»
            RoundedButton buttonEntendido = Ui.BotonPrincipal("Entendido");
            buttonEntendido.DialogResult = DialogResult.OK;
            PonerBotones(buttonEntendido, null);

            AcceptButton = buttonEntendido;   // Enter = Entendido
            CancelButton = buttonEntendido;   // Escape = Entendido
        }

        // Nombre de quien registró las horas. El registro solo trae el id y el nombre de usuario,
        // así que buscamos el nombre completo entre los responsables y los miembros del proyecto.
        private static string NombreDe(RegistroHoras r, Tarea tarea, Proyecto proyecto)
        {
            string nombre = null;
            int i = 0;
            while (i < tarea.Responsables.Count && nombre == null)
            {
                Responsable resp = tarea.Responsables[i];
                if (resp.IdUsuario == r.IdUsuario)
                {
                    nombre = resp.Nombre + " " + resp.Apellidos;
                }
                i++;
            }
            i = 0;
            while (i < proyecto.Miembros.Count && nombre == null)
            {
                Miembro m = proyecto.Miembros[i];
                if (m.IdUsuario == r.IdUsuario)
                {
                    nombre = m.NombreCompleto();
                }
                i++;
            }
            if (nombre == null)
            {
                nombre = r.Usuario;   // si no lo encontramos, el nombre de usuario ("sgarcia")
            }
            return nombre;
        }

        private static int CompararPorFecha(RegistroHoras a, RegistroHoras b)
        {
            return a.Fecha.CompareTo(b.Fecha);
        }
    }
}
