using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el círculo rojo con el "!" del wireframe no existe como control estándar y hay que dibujarlo
    // Círculo rojo clarito con un "!" en medio
    public class IconoAviso : Control
    {
        public IconoAviso()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
            Size = new Size(48, 48);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(BackColor);
            SolidBrush rosa = new SolidBrush(Theme.ErrorBg);
            e.Graphics.FillEllipse(rosa, 0, 0, 47, 47);
            rosa.Dispose();
            TextRenderer.DrawText(e.Graphics, "!", Theme.Heading(22), ClientRectangle, Theme.ErrorText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
