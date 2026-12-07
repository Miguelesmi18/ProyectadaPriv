using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (GraphicsPath para las esquinas redondeadas, Region para recortar la ventana con esquinas redondeadas)
    // Por qué: el wireframe (D11 y D14) pide ventanas con esquinas redondeadas, y un Form estándar es rectangular
    // D11 · Dar de baja un usuario  y  D14 · Eliminar un proyecto.
    // Ventana centrada con un "!" rojo, una pregunta, una explicación
    // y dos botones del mismo ancho: [Cancelar] [Botón rojo].
    //
    // Se usa así:
    //     FormConfirmar d = new FormConfirmar("¿Dar de baja a Carlos?", "Se desactiva…", "Dar de baja");
    //     if (FormPrincipal.Actual.AbrirDialogo(d) == DialogResult.OK) { ...hacer la acción... }
    //
    // Hecha con el diseñador de Visual Studio, como FormSubtarea: los controles están en
    // FormConfirmar.Designer.cs. Aquí se ponen las fuentes y colores del manual de identidad
    // y los textos, y se colocan los botones debajo (el alto depende de lo largo que sea el texto).
    public partial class FormConfirmar : Form
    {
        public FormConfirmar(string pregunta, string explicacion, string textoBoton)
        {
            InitializeComponent();
            AplicarTema();
            PonerTextos(pregunta, explicacion, textoBoton);
        }

        // Colores y fuentes del manual de identidad (clase Theme)
        private void AplicarTema()
        {
            labelTitulo.Font = Theme.Heading(20);
            labelTitulo.ForeColor = Theme.Text;
            labelTexto.Font = Theme.Body(13);
            labelTexto.ForeColor = Theme.TextMuted;
            buttonAceptar.Font = Theme.BodyBold(14);
            buttonAceptar.BackColor = Theme.Bloqueada;   // botón rojo: la acción es peligrosa
        }

        // Título y explicación centrados, con el alto justo para su texto,
        // y debajo los dos botones iguales que ocupan todo el ancho
        private void PonerTextos(string pregunta, string explicacion, string textoBoton)
        {
            int ancho = 440;

            labelTitulo.Text = pregunta;
            Ui.AjustarParrafo(labelTitulo, ancho - 48);
            labelTexto.Text = explicacion;
            labelTexto.Top = labelTitulo.Bottom + 10;
            Ui.AjustarParrafo(labelTexto, ancho - 48);

            int y = labelTexto.Bottom + 18;
            buttonCancelar.Top = y;          // al pulsarlo se cierra con Cancel (y la tecla Escape = Cancelar)
            buttonAceptar.Top = y;           // al pulsarlo se cierra con OK
            buttonAceptar.Text = textoBoton;

            ClientSize = new Size(ancho, y + 40 + 24);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GraphicsPath forma = Gfx.RoundedRect(new Rectangle(0, 0, Width, Height), 16);
            Region = new Region(forma);
        }

    }
}
