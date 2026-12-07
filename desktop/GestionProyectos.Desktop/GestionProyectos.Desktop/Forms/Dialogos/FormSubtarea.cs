using System;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Ventana "Subtarea de la tarea" (Figma). Hecha con el diseñador de Visual Studio,
    // como en el vídeo "M06 P1 01 Crear proyecto": los controles están en FormSubtarea.Designer.cs.
    // Aquí, después de InitializeComponent(), se adapta el código generado a la identidad corporativa.
    public partial class FormSubtarea : Form
    {
        // El texto escrito (lo lee quien abrió la ventana)
        public string Titulo = "";

        // Se pasa el texto actual por el constructor, como en el vídeo "Comunicar formularios"
        public FormSubtarea(string tituloActual)
        {
            InitializeComponent();
            AplicarTema();

            if (tituloActual != null)
            {
                textBoxTitulo.Text = tituloActual;
            }
        }

        // Colores y fuentes del manual de identidad (clase Theme)
        private void AplicarTema()
        {
            BackColor = Color.White;
            Font = Theme.Body(13);
            labelTitulo.Font = Theme.Heading(20);
            labelTitulo.ForeColor = Theme.Text;
            labelDescripcion.Font = Theme.Body(13);
            labelDescripcion.ForeColor = Theme.TextMuted;
            textBoxTitulo.Font = Theme.Body(14);
            textBoxTitulo.BackColor = Theme.InputFill;
            buttonGuardar.Font = Theme.BodyBold(14);
            buttonCancelar.Font = Theme.Body(13);
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            string texto = textBoxTitulo.Text.Trim();
            if (texto == "")
            {
                MessageBox.Show("Escribe la descripción de la subtarea", "Proyectada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Titulo = texto;
                DialogResult = DialogResult.OK;
            }
        }
    }
}
