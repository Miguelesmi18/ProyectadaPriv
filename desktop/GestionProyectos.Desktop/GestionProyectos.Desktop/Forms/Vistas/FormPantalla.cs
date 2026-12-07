using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Clase base de todas las pantallas que se ven a la derecha del menú.
    // Todas tienen la misma cabecera:
    //   - a la izquierda, un título grande y un subtítulo gris
    //   - a la derecha, botones (y a veces un buscador)
    // Debajo está el "cuerpo", donde cada pantalla pone lo suyo.
    // Cada pantalla (FormPanel, FormProyectos, FormDetalleProyecto, FormDetalleTarea, FormUsuarios)
    // es un formulario que hereda de este, igual que Form1 hereda de Form en clase.
    public class FormPantalla : Form
    {
        protected Panel panelCabecera = new Panel();
        protected Panel panelCuerpo = new Panel();
        protected Label labelTitulo;
        protected Label labelSubtitulo;

        // Aquí van los botones de arriba a la derecha (se colocan de derecha a izquierda)
        protected FlowLayoutPanel flowLayoutPanelAcciones = new FlowLayoutPanel();

        // Buscador (solo en las pantallas que lo usan)
        protected CampoTexto panelBuscador;

        public FormPantalla()
        {
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: el wireframe tiene un menú fijo a la izquierda y cambia solo la zona de la derecha; en clase los formularios se abren como ventanas (Show / ShowDialog)
            // Un formulario normalmente es una ventana. Con estas 3 propiedades se mete dentro
            // de un panel de FormPrincipal, como las pantallas del proyecto de clase (Topohit):
            TopLevel = false;                          // no es una ventana suelta (va antes de añadirlo al panel)
            FormBorderStyle = FormBorderStyle.None;    // sin barra de título ni bordes
            Dock = DockStyle.Fill;                     // ocupa todo el panel

            BackColor = Theme.Background;
            DoubleBuffered = true;

            labelTitulo = Ui.Texto("", Theme.Heading(32), Theme.Text, 0, 0);
            labelSubtitulo = Ui.Texto("", Theme.Body(14), Theme.TextMuted, 2, 48);

            flowLayoutPanelAcciones.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanelAcciones.WrapContents = false;
            flowLayoutPanelAcciones.AutoSize = true;
            flowLayoutPanelAcciones.BackColor = Theme.Background;

            panelCabecera.Dock = DockStyle.Top;
            panelCabecera.Height = 84;
            panelCabecera.Controls.Add(labelTitulo);
            panelCabecera.Controls.Add(labelSubtitulo);
            panelCabecera.Controls.Add(flowLayoutPanelAcciones);
            panelCabecera.Resize += panelCabecera_Resize;

            panelCuerpo.Dock = DockStyle.Fill;

            Controls.Add(panelCuerpo);
            Controls.Add(panelCabecera);
        }

        private void panelCabecera_Resize(object sender, EventArgs e)
        {
            ColocarAcciones();
        }

        // Pega la fila de botones al borde derecho
        protected void ColocarAcciones()
        {
            flowLayoutPanelAcciones.Location = new Point(panelCabecera.Width - flowLayoutPanelAcciones.Width, 6);
        }

        // Añade un botón arriba a la derecha.
        // El primero que se añade queda más a la derecha.
        protected void AnadirAccion(Control control)
        {
            control.Margin = new Padding(12, 0, 0, 0);
            flowLayoutPanelAcciones.Controls.Add(control);
            ColocarAcciones();
        }

        // Añade el buscador ("Buscar…") arriba a la derecha
        protected void AnadirBuscador()
        {
            panelBuscador = new CampoTexto();
            panelBuscador.Size = new Size(240, 40);
            panelBuscador.BackColor = Theme.Background;
            panelBuscador.CambiarFondo(Color.White);
            panelBuscador.BorderColor = Theme.Border;
            panelBuscador.TextoAyuda = "○  Buscar…";
            panelBuscador.textBoxCaja.TextChanged += panelBuscador_TextChanged;
            AnadirAccion(panelBuscador);
        }

        private void panelBuscador_TextChanged(object sender, EventArgs e)
        {
            AlBuscar();
        }

        // Texto del buscador en minúsculas (o "" si no hay buscador)
        protected string TextoBuscado()
        {
            if (panelBuscador == null)
            {
                return "";
            }
            return panelBuscador.Valor.Trim().ToLower();
        }

        // Cada pantalla que tiene buscador escribe aquí qué hacer al buscar
        protected virtual void AlBuscar()
        {
        }

        // Cada pantalla escribe aquí cómo pide sus datos a la API.
        // Devuelve false si la API ha dado un error (el motivo queda en HttpClientApi.UltimoError).
        public virtual async Task<bool> Cargar()
        {
            await Task.Delay(0);
            return true;
        }

        // Llama a Cargar(). Si la API falla, se enseña el error.
        public async Task CargarConAvisos()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                bool correcto = await Cargar();
                if (!correcto)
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
    }
}
