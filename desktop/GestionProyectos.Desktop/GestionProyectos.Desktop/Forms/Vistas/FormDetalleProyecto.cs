using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Pantalla de un proyecto con tres pestañas:
    //   0 · Tablero (D06)   1 · Cronograma (D08)   2 · Estadísticas (D09)
    // Los botones de arriba a la derecha cambian según la pestaña.
    public class FormDetalleProyecto : FormPantalla
    {
        private int idProyecto;
        private Proyecto proyecto;
        private List<Tarea> tareas = new List<Tarea>();

        private Pestanas controlPestanas;
        private Panel panelHueco = new Panel();
        private FormTablero formTablero;
        private FormCronograma formCronograma;
        private FormEstadisticas formEstadisticas;

        private RoundedButton buttonNuevaTarea;
        private BotonBlanco buttonSemanas;
        private BotonBlanco buttonCsv;

        public FormDetalleProyecto(int id, int pestanaInicial)
        {
            idProyecto = id;
            labelTitulo.Text = "Cargando…";

            // Botones (el primero que se añade queda más a la derecha)
            buttonNuevaTarea = Ui.BotonPrincipal("+ Nueva tarea");
            buttonNuevaTarea.Click += buttonNuevaTarea_Click;
            buttonSemanas = Ui.BotonFiltro("Semanas");
            buttonSemanas.Height = 40;
            buttonSemanas.Click += buttonSemanas_Click;
            buttonCsv = Ui.BotonSecundario("Exportar CSV");
            buttonCsv.Click += buttonCsv_Click;

            AnadirAccion(buttonNuevaTarea);
            AnadirAccion(buttonSemanas);
            AnadirAccion(buttonCsv);
            AnadirBuscador();

            formTablero = new FormTablero(this);
            formCronograma = new FormCronograma(this);
            formEstadisticas = new FormEstadisticas();
            formTablero.Dock = DockStyle.Fill;
            formCronograma.Dock = DockStyle.Fill;
            formEstadisticas.Dock = DockStyle.Fill;

            controlPestanas = new Pestanas(new string[] { "Tablero", "Cronograma", "Estadísticas" });
            controlPestanas.Location = new Point(0, 0);
            controlPestanas.Seleccionada = pestanaInicial;
            controlPestanas.Click += controlPestanas_Click;

            panelHueco.Location = new Point(0, 46);
            // Las tres pestañas son formularios sin borde metidos en panelHueco (como las pantallas
            // en FormPrincipal). Después, MostrarPestana() deja visible solo la elegida.
            panelHueco.Controls.Add(formTablero);
            panelHueco.Controls.Add(formCronograma);
            panelHueco.Controls.Add(formEstadisticas);
            formTablero.Show();
            formCronograma.Show();
            formEstadisticas.Show();

            panelCuerpo.Controls.Add(controlPestanas);
            panelCuerpo.Controls.Add(panelHueco);
            panelCuerpo.Resize += panelCuerpo_Resize;

            MostrarPestana();
        }

        private void panelCuerpo_Resize(object sender, EventArgs e)
        {
            panelHueco.Size = new Size(panelCuerpo.Width, panelCuerpo.Height - 46);
        }

        private void controlPestanas_Click(object sender, EventArgs e)
        {
            MostrarPestana();
        }

        // Enseña la pestaña elegida y los botones que le corresponden
        private void MostrarPestana()
        {
            int p = controlPestanas.Seleccionada;
            formTablero.Visible = p == 0;
            formCronograma.Visible = p == 1;
            formEstadisticas.Visible = p == 2;

            buttonNuevaTarea.Visible = p == 0 || p == 1;
            buttonSemanas.Visible = p == 1;
            buttonCsv.Visible = p == 2;
            ColocarAcciones();
            PonerSubtitulo();

            // Las estadísticas se piden a la API la primera vez que se abren
            if (p == 2 && proyecto != null && !formEstadisticas.Cargadas)
            {
                CargarEstadisticas();
            }
        }

        // El subtítulo cambia un poco en el cronograma ("vista de 12 semanas")
        private void PonerSubtitulo()
        {
            if (proyecto != null)
            {
                if (controlPestanas.Seleccionada == 1)
                {
                    labelSubtitulo.Text = proyecto.Fechas() + " · vista de " + formCronograma.NumeroDeSemanas() + " semanas";
                }
                else
                {
                    labelSubtitulo.Text = proyecto.Fechas() + " · " + proyecto.Progreso + " % completado";
                }
            }
        }

        // ---------- Cargar datos ----------
        // Cada llamada solo se hace si la anterior ha ido bien
        public override async Task<bool> Cargar()
        {
            bool correcto = false;
            List<Tarea> tareasLeidas = null;
            Proyecto leido = await HttpClientProyectos.GetProyectoAsync(idProyecto);
            if (leido != null)
            {
                proyecto = leido;
                tareasLeidas = await HttpClientProyectos.GetTareasProyectoAsync(idProyecto);
            }
            if (tareasLeidas != null)
            {
                tareas = tareasLeidas;
                correcto = await HttpClientTareas.CargarDependenciasAsync(tareas);   // para "Depende de" y "Bloquea N tareas"
            }

            if (correcto)
            {
                labelTitulo.Text = proyecto.Nombre;
                Pintar();
                PonerSubtitulo();

                formEstadisticas.Cargadas = false;
                if (controlPestanas.Seleccionada == 2)
                {
                    CargarEstadisticas();
                }
            }
            return correcto;
        }

        private async void CargarEstadisticas()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                bool correcto = await formEstadisticas.Cargar(proyecto, tareas);
                if (correcto)
                {
                    formEstadisticas.Filtrar(TextoBuscado());
                }
                else
                {
                    Ui.MostrarError(Ui.VentanaDe(this));
                }
            }
            catch (Exception ex)
            {
                Ui.MostrarErrorInesperado(Ui.VentanaDe(this), ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        protected override void AlBuscar()
        {
            Pintar();
            formEstadisticas.Filtrar(TextoBuscado());
        }

        // Pasa al tablero y al cronograma las tareas que coinciden con el buscador
        private void Pintar()
        {
            if (proyecto != null)
            {
                string buscado = TextoBuscado();
                List<Tarea> visibles = new List<Tarea>();
                for (int i = 0; i < tareas.Count; i++)
                {
                    Tarea t = tareas[i];
                    if (buscado == "" || t.Titulo.ToLower().Contains(buscado))
                    {
                        visibles.Add(t);
                    }
                }
                formTablero.Mostrar(proyecto, visibles);
                formCronograma.Mostrar(proyecto, visibles);
            }
        }

        // ---------- Lo usan el tablero y el cronograma ----------

        public void NuevaTarea()
        {
            if (proyecto != null)
            {
                FormPrincipal.Actual.AbrirTarea(proyecto, 0, controlPestanas.Seleccionada);
            }
        }

        public void EditarTarea(Tarea t)
        {
            FormPrincipal.Actual.AbrirTarea(proyecto, t.IdTarea, controlPestanas.Seleccionada);
        }

        // Vuelve a pedir los datos (después de mover una tarea, por ejemplo)
        public async Task Recargar()
        {
            await CargarConAvisos();
        }

        // ---------- Botones ----------
        private void buttonNuevaTarea_Click(object sender, EventArgs e)
        {
            NuevaTarea();
        }

        // Menú "Semanas ▾": ver el cronograma por semanas o por días
        private void buttonSemanas_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripSemanas = new ContextMenuStrip();
            contextMenuStripSemanas.Font = Theme.Body(13);
            ToolStripItem toolStripItemSemanas = contextMenuStripSemanas.Items.Add("Semanas");
            toolStripItemSemanas.Click += toolStripItemSemanas_Click;
            ToolStripItem toolStripItemDias = contextMenuStripSemanas.Items.Add("Días");
            toolStripItemDias.Click += toolStripItemDias_Click;
            contextMenuStripSemanas.Show(buttonSemanas, new Point(0, buttonSemanas.Height));
        }

        private void toolStripItemSemanas_Click(object sender, EventArgs e)
        {
            formCronograma.CambiarEscala(false);
            Ui.CambiarTextoFiltro(buttonSemanas, "Semanas");
            ColocarAcciones();
        }

        private void toolStripItemDias_Click(object sender, EventArgs e)
        {
            formCronograma.CambiarEscala(true);
            Ui.CambiarTextoFiltro(buttonSemanas, "Días");
            ColocarAcciones();
        }

        private void buttonCsv_Click(object sender, EventArgs e)
        {
            formEstadisticas.ExportarCsv();
        }
    }
}
