using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (GraphicsPath para las esquinas redondeadas, Region para recortar la ventana con esquinas redondeadas)
    // Por qué: las ventanas emergentes del wireframe tienen las esquinas redondeadas, y un Form estándar es rectangular
    // Clase base de las ventanas emergentes (modales) del Figma:
    //   - fondo blanco con las esquinas redondeadas
    //   - título arriba a la izquierda y una ✕ para cerrar
    //   - el formulario en el medio ("contenido")
    //   - botones "Cancelar" y el principal abajo a la derecha
    //
    // Para hacer un diálogo nuevo se hereda de esta clase, se ponen los campos
    // dentro de "contenido" y se escribe el método Aceptar().
    public class FormDialogo : Form
    {
        protected Label labelTitulo;
        protected Label labelCerrar;
        protected Panel panelContenido = new Panel();
        protected RoundedButton buttonAceptar;
        protected BotonBlanco buttonCancelar;

        // Para poder mover la ventana arrastrando el título (no tiene barra de Windows)
        private Point puntoInicial;

        public FormDialogo(string titulo, int ancho, int alto, string textoBoton)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = Color.White;
            ClientSize = new Size(ancho, alto);
            Font = Theme.Body(13);
            KeyPreview = true;   // para poder cerrar con la tecla Escape

            labelTitulo = Ui.Texto(titulo, Theme.Heading(24), Theme.Text, 28, 26);
            labelTitulo.MouseDown += labelTitulo_MouseDown;
            labelTitulo.MouseMove += labelTitulo_MouseMove;

            labelCerrar = Ui.Texto("✕", Theme.Body(18), Theme.TextMuted, ancho - 46, 28);
            labelCerrar.Cursor = Cursors.Hand;
            labelCerrar.Click += labelCerrar_Click;

            panelContenido.SetBounds(28, 76, ancho - 56, alto - 76 - 80);
            panelContenido.BackColor = Color.White;

            buttonAceptar = Ui.BotonPrincipal(textoBoton);
            buttonAceptar.Click += buttonAceptar_Click;

            buttonCancelar = Ui.BotonSecundario("Cancelar");
            buttonCancelar.Click += buttonCancelar_Click;

            Controls.Add(labelTitulo);
            Controls.Add(labelCerrar);
            Controls.Add(panelContenido);
            Controls.Add(buttonAceptar);
            Controls.Add(buttonCancelar);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Botones abajo a la derecha: [Cancelar] [Botón principal]
            int y = ClientSize.Height - buttonAceptar.Height - 26;
            buttonAceptar.Location = new Point(ClientSize.Width - buttonAceptar.Width - 28, y);
            buttonCancelar.Location = new Point(buttonAceptar.Left - buttonCancelar.Width - 12, y);

            // Esquinas redondeadas de la ventana
            GraphicsPath forma = Gfx.RoundedRect(new Rectangle(0, 0, Width, Height), 16);
            Region = new Region(forma);
        }

        // Botón principal: si Aceptar() devuelve true, la ventana se cierra con OK.
        // Si la API da un error (por ejemplo, usuario repetido), Aceptar() lo enseña y devuelve false:
        // la ventana sigue abierta. Si la API no responde, se avisa aquí.
        private async void buttonAceptar_Click(object sender, EventArgs e)
        {
            buttonAceptar.Enabled = false;
            try
            {
                bool correcto = await Aceptar();
                if (correcto)
                {
                    DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                Ui.MostrarErrorInesperado(this, ex);
            }
            finally
            {
                buttonAceptar.Enabled = true;
            }
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void labelCerrar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
            }
        }

        // Lo que hace el botón principal. Cada diálogo lo escribe a su manera.
        protected virtual async Task<bool> Aceptar()
        {
            await Task.Delay(0);
            return true;
        }

        // ---------- Mover la ventana arrastrando el título ----------
        private void labelTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            puntoInicial = e.Location;
        }

        private void labelTitulo_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Location = new Point(Location.X + e.X - puntoInicial.X, Location.Y + e.Y - puntoInicial.Y);
            }
        }

        // ---------- Ayudas para montar formularios ----------

        // Etiqueta gris encima de un campo
        protected Label PonerEtiqueta(string texto, int x, int y)
        {
            Label labelEtiqueta = Ui.Etiqueta(texto, x, y);
            panelContenido.Controls.Add(labelEtiqueta);
            return labelEtiqueta;
        }

        // Campo de texto gris con texto de ayuda
        protected CampoTexto PonerCampo(int x, int y, int ancho, string ayuda)
        {
            CampoTexto panelCampo = new CampoTexto();
            panelCampo.SetBounds(x, y, ancho, 42);
            panelCampo.TextoAyuda = ayuda;
            panelContenido.Controls.Add(panelCampo);
            return panelCampo;
        }

        // Caja gris con un texto informativo ("🔒 Al guardar se genera el hash…")
        protected RoundedPanel PonerNota(string texto, int y)
        {
            RoundedPanel panelNota = new RoundedPanel();
            panelNota.FillColor = Theme.Nota;
            panelNota.BackColor = Color.White;
            panelNota.Radius = 8;
            Label labelEtiqueta = Ui.Parrafo(texto, Theme.Body(12), Theme.TextMuted, 12, 10, panelContenido.Width - 24);
            panelNota.Controls.Add(labelEtiqueta);
            panelNota.SetBounds(0, y, panelContenido.Width, labelEtiqueta.Height + 20);
            panelContenido.Controls.Add(panelNota);
            return panelNota;
        }
    }
}
