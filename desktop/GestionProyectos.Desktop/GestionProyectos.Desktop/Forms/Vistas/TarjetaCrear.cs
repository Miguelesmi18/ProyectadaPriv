using System;
using System.Net;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Forms.Dialogos;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: la tarjeta "+ Crear proyecto" del wireframe lleva borde discontinuo y esquinas redondeadas
    // Tarjeta gris con borde discontinuo y "+ Crear proyecto" en el centro
    public class TarjetaCrear : Control
    {
        private bool raton;

        public TarjetaCrear()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { raton = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { raton = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Color color = Theme.PorHacer;
            if (raton)
            {
                color = Theme.Primary;
            }

            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(1, 1, Width - 3, Height - 3), 12);
            Pen lapiz = new Pen(color, 1.5f);
            lapiz.DashStyle = DashStyle.Dash;   // línea discontinua
            g.DrawPath(lapiz, caja);
            lapiz.Dispose();
            caja.Dispose();

            TextRenderer.DrawText(g, "+", Theme.Body(26), new Rectangle(0, Height / 2 - 40, Width, 36), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "Crear proyecto", Theme.BodyBold(14), new Rectangle(0, Height / 2, Width, 24), Theme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
