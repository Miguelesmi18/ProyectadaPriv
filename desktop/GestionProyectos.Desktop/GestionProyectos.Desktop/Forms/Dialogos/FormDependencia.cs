using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Ventana "Añadir dependencia" del Figma.
    // Lista las otras tareas del proyecto en un ListBox enlazado a una BindingList,
    // como en el vídeo "M06 P2 06 Listas y enlace a controles".
    // Al cerrar, en Elegidas están las tareas que se han añadido.
    public class FormDependencia : FormDialogo
    {
        public List<Tarea> Elegidas = new List<Tarea>();

        // Tareas que todavía se pueden elegir (la BindingList avisa al ListBox de los cambios)
        private BindingList<Tarea> tareas = new BindingList<Tarea>();
        private ListBox listBoxTareas = new ListBox();
        private BotonBlanco buttonAnadir;

        public FormDependencia(List<Tarea> tareasPosibles)
            : base("Añadir dependencia", 480, 480, "Listo")
        {
            for (int i = 0; i < tareasPosibles.Count; i++)
            {
                tareas.Add(tareasPosibles[i]);
            }
            buttonCancelar.Visible = false;

            Label labelSub = Ui.Texto("La tarea no podrá empezar hasta que esta termine", Theme.Body(13), Theme.TextMuted, 28, 62);
            Controls.Add(labelSub);
            panelContenido.Top = 96;
            panelContenido.Height = 480 - 96 - 80;

            listBoxTareas.SetBounds(0, 0, panelContenido.Width, panelContenido.Height - 56);
            listBoxTareas.Font = Theme.Body(14);
            listBoxTareas.ItemHeight = 28;
            listBoxTareas.BorderStyle = BorderStyle.FixedSingle;
            listBoxTareas.BackColor = Theme.InputFill;
            listBoxTareas.DoubleClick += buttonAnadir_Click;
            panelContenido.Controls.Add(listBoxTareas);

            buttonAnadir = Ui.BotonSecundario("Añadir");
            buttonAnadir.Location = new Point(panelContenido.Width - buttonAnadir.Width, panelContenido.Height - 44);
            buttonAnadir.Click += buttonAnadir_Click;
            panelContenido.Controls.Add(buttonAnadir);

            RefrescarList();
        }

        // Vuelve a enlazar la lista al ListBox, como el método refrescarList() del vídeo
        private void RefrescarList()
        {
            listBoxTareas.DataSource = null;
            listBoxTareas.DataSource = tareas;
            listBoxTareas.DisplayMember = "Titulo";
            listBoxTareas.ValueMember = "IdTarea";
            buttonAnadir.Enabled = tareas.Count > 0;
        }

        // Añade la tarea seleccionada y la quita de la lista para no elegirla dos veces
        private void buttonAnadir_Click(object sender, EventArgs e)
        {
            if (listBoxTareas.SelectedItem == null)
            {
                MessageBox.Show(this, "Selecciona una tarea de la lista", "Proyectada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Tarea tarea = (Tarea)listBoxTareas.SelectedItem;
                Elegidas.Add(tarea);
                tareas.Remove(tarea);
                RefrescarList();
            }
        }
    }
}
