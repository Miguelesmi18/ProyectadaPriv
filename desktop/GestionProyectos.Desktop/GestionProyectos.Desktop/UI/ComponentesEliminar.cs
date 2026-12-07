using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionProyectos.Desktop.UI
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: los cuadraditos de color con símbolo de la Zona de peligro y de D15 no existen como control estándar
    // Cuadradito de color con las esquinas redondeadas y un símbolo en medio.
    // Se usa en la "Zona de peligro" de D07 y en los avisos D15 y D15b:
    //     IconoCuadrado papelera = new IconoCuadrado("🗑", Theme.ErrorBg, Theme.ErrorText, 32);
    public class IconoCuadrado : Control
    {
        private string simbolo;
        private Color fondo;
        private Color colorSimbolo;

        public IconoCuadrado(string simboloDentro, Color colorFondo, Color colorDelSimbolo, int tamano)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;   // así las esquinas dejan ver lo que hay detrás
            simbolo = simboloDentro;
            fondo = colorFondo;
            colorSimbolo = colorDelSimbolo;
            Size = new Size(tamano, tamano);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath cuadrado = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Width / 4);
            SolidBrush pincel = new SolidBrush(fondo);
            g.FillPath(pincel, cuadrado);
            pincel.Dispose();
            cuadrado.Dispose();

            // El símbolo ocupa más o menos la mitad del cuadrado
            Font fuente = Theme.BodyBold(Height * 0.45f);
            TextRenderer.DrawText(g, simbolo, fuente, ClientRectangle, colorSimbolo,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: un Button estándar no tiene las esquinas redondeadas ni el borde rojo del wireframe
    // Botón blanco con borde y texto rojos: "🗑 Eliminar tarea" de la Zona de peligro.
    // Es como BotonBlanco, pero en rojo, para que se vea que la acción es peligrosa.
    public class BotonPeligro : Button
    {
        private bool raton;   // true mientras el ratón está encima

        public BotonPeligro(string texto)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            ForeColor = Theme.ErrorText;
            Font = Theme.BodyBold(14);
            Text = texto;
            int ancho = TextRenderer.MeasureText(texto, Font).Width + 36;
            Size = new Size(ancho, 40);
        }

        protected override void OnMouseEnter(EventArgs e) { raton = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { raton = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null)
            {
                g.Clear(Parent.BackColor);
            }

            // Con el ratón encima, el fondo se pone rosa clarito
            Color colorFondo = BackColor;
            if (raton)
            {
                colorFondo = Theme.ErrorBg;
            }

            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(1, 1, Width - 3, Height - 3), 10);
            SolidBrush pincel = new SolidBrush(colorFondo);
            Pen borde = new Pen(Theme.ErrorText, 1.5f);
            g.FillPath(pincel, caja);
            g.DrawPath(borde, caja);
            borde.Dispose();
            pincel.Dispose();
            caja.Dispose();

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
