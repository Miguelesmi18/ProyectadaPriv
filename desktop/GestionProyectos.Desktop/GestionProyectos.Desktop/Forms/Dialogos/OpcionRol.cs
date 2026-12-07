using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: la tarjeta para elegir rol del wireframe (círculo, título y explicación) no existe como control estándar
    // Tarjeta para elegir el rol: círculo, título en negrita y explicación
    public class OpcionRol : Control
    {
        private bool seleccionada;
        private string titulo;
        private string explicacion;

        public OpcionRol(string tituloRol, string explicacionRol)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            titulo = tituloRol;
            explicacion = explicacionRol;
            Cursor = Cursors.Hand;
            BackColor = Color.White;
        }

        public bool Seleccionada
        {
            get { return seleccionada; }
            set { seleccionada = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Color fondo = Color.White;
            Color borde = Theme.Border;
            if (seleccionada)
            {
                fondo = Theme.PrimarySoft;
                borde = Theme.Primary;
            }

            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8);
            SolidBrush pincel = new SolidBrush(fondo);
            Pen lapiz = new Pen(borde);
            g.FillPath(pincel, caja);
            g.DrawPath(lapiz, caja);
            lapiz.Dispose();
            pincel.Dispose();
            caja.Dispose();

            // Círculo de opción
            int y = Height / 2 - 8;
            Color colorCirculo = Theme.TextMuted;
            if (seleccionada)
            {
                colorCirculo = Theme.Primary;
            }
            Pen lapizCirculo = new Pen(colorCirculo, 1.6f);
            g.DrawEllipse(lapizCirculo, 14, y, 16, 16);
            lapizCirculo.Dispose();
            if (seleccionada)
            {
                SolidBrush azul = new SolidBrush(Theme.Primary);
                g.FillEllipse(azul, 18, y + 4, 8, 8);
                azul.Dispose();
            }

            TextRenderer.DrawText(g, titulo, Theme.BodyBold(14), new Point(42, 8), Theme.Text);
            TextRenderer.DrawText(g, explicacion, Theme.Body(12), new Point(42, 28), Theme.TextMuted);
        }
    }
}
