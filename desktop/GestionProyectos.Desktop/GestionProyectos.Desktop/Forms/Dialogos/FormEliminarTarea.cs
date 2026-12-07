using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // D15 · Eliminar tarea (confirmación).
    // Se abre desde el botón «🗑 Eliminar tarea» de la Zona de peligro de D07 (solo al editar).
    // Enseña qué se va a borrar junto con la tarea: la subtarea, los responsables y las dependencias.
    //
    // Esta ventana NO llama a la API: solo pregunta. Se usa así (en FormDetalleTarea):
    //     FormEliminarTarea d = new FormEliminarTarea(tarea, proyecto);
    //     if (FormPrincipal.Actual.AbrirDialogo(d) == DialogResult.OK) { ...DELETE /api/tareas/{id}... }
    public class FormEliminarTarea : FormAvisoTarea
    {
        public FormEliminarTarea(Tarea tarea, Proyecto proyecto)
            : base("¿Eliminar esta tarea?",
                   "Esta acción no se puede deshacer. Desaparecerá del tablero, del cronograma y de la app móvil.",
                   "🗑", Theme.Bloqueada, Theme.ErrorBg)
        {
            EmpezarCaja(tarea, proyecto);
            TituloSeccion("TAMBIÉN SE BORRA");

            bool hayAlgoMas = false;

            // ---- La subtarea (una o ninguna) ----
            if (tarea.Subtarea != null)
            {
                FilaCaja("✓", Theme.Primary, "1 subtarea", tarea.Subtarea.Titulo);
                hayAlgoMas = true;
            }

            // ---- Los responsables: "2 responsables · 8 h estimadas" ----
            if (tarea.Responsables.Count > 0)
            {
                decimal total = 0;
                List<string> nombres = new List<string>();
                for (int i = 0; i < tarea.Responsables.Count; i++)
                {
                    Responsable r = tarea.Responsables[i];
                    total = total + r.HorasEstimadas;
                    nombres.Add(r.Nombre + " " + r.Apellidos + " (" + Formato.Horas(r.HorasEstimadas) + ")");
                }

                string titulo = tarea.Responsables.Count + " responsables";
                if (tarea.Responsables.Count == 1)
                {
                    titulo = "1 responsable";
                }
                titulo = titulo + " · " + Formato.Horas(total) + " estimadas";

                FilaCaja("👥", Theme.EnRevision, titulo, UnirConY(nombres));
                hayAlgoMas = true;
            }

            // ---- Las dependencias: "2 dependencias" ----
            if (tarea.Dependencias.Count > 0)
            {
                string previas = "";
                for (int i = 0; i < tarea.Dependencias.Count; i++)
                {
                    Dependencia d = tarea.Dependencias[i];
                    if (previas != "")
                    {
                        previas = previas + " · ";
                    }
                    previas = previas + d.Titulo;
                }

                string titulo = tarea.Dependencias.Count + " dependencias";
                if (tarea.Dependencias.Count == 1)
                {
                    titulo = "1 dependencia";
                }

                FilaCaja("🔗", ColorTranslator.FromHtml("#B26A00"), titulo, previas);
                hayAlgoMas = true;
            }

            // Si no tiene nada de eso, lo decimos para que no quede la sección vacía
            if (!hayAlgoMas)
            {
                FilaCaja("–", Theme.PorHacer, "Nada más", "No tiene subtarea, responsables ni dependencias.");
            }

            TerminarCaja();

            // Nota ámbar: el aviso de las horas registradas (D15b)
            PonerNota("Si ya tiene horas registradas, la API no la borra y verás un aviso con esas horas.",
                      ColorTranslator.FromHtml("#FFF7E6"), ColorTranslator.FromHtml("#F5C26B"), ColorTranslator.FromHtml("#8A5300"));

            // Botones: [Cancelar] [🗑 Eliminar tarea]
            BotonBlanco buttonCancelar = Ui.BotonSecundario("Cancelar");
            buttonCancelar.DialogResult = DialogResult.Cancel;   // al pulsarlo se cierra con Cancel

            RoundedButton buttonEliminar = Ui.BotonRojo("🗑 Eliminar tarea");
            buttonEliminar.DialogResult = DialogResult.OK;       // al pulsarlo se cierra con OK

            PonerBotones(buttonEliminar, buttonCancelar);
            CancelButton = buttonCancelar;   // la tecla Escape = Cancelar
        }
    }
}
