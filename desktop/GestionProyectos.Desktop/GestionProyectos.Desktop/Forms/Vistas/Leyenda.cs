using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos, CultureInfo para las fechas en castellano)
    // Por qué: la leyenda del cronograma lleva puntos de color y la fecha de hoy en castellano aunque Windows esté en otro idioma
    // =====================================================================
    //  Leyenda: ● Por hacer  ● En progreso ...  ▭ Tarea crítica  | Hoy (5 oct)
    // =====================================================================
    public class Leyenda : Control
    {
        public Leyenda()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int x = 0;
            int y = 16;
            string[] estados = { "POR_HACER", "EN_PROGRESO", "EN_REVISION", "HECHO", "BLOQUEADA" };
            for (int i = 0; i < estados.Length; i++)
            {
                string estado = estados[i];
                x = DibujarPildora(g, estado, x, y) + 10;
            }

            // Rectángulo con borde rojo: tarea crítica
            Font fuente = Theme.Body(13);
            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(x + 4, y + 5, 22, 14), 3);
            Pen rojo = new Pen(Theme.ErrorText, 2);
            g.DrawPath(rojo, caja);
            rojo.Dispose();
            caja.Dispose();
            TextRenderer.DrawText(g, "Tarea crítica", fuente, new Point(x + 32, y + 3), Theme.TextMuted);
            x = x + 32 + TextRenderer.MeasureText("Tarea crítica", fuente).Width + 18;

            // Línea roja discontinua: inicio y fin del proyecto
            Pen rojoDiscontinuo = new Pen(Theme.ErrorText, 1);
            rojoDiscontinuo.DashStyle = DashStyle.Dash;
            g.DrawLine(rojoDiscontinuo, x, y + 2, x, y + 22);
            rojoDiscontinuo.Dispose();
            TextRenderer.DrawText(g, "Fechas del proyecto", fuente, new Point(x + 8, y + 3), Theme.TextMuted);
            x = x + 8 + TextRenderer.MeasureText("Fechas del proyecto", fuente).Width + 18;

            // Línea azul: hoy
            Pen azul = new Pen(Theme.Primary, 2);
            g.DrawLine(azul, x, y + 2, x, y + 22);
            azul.Dispose();
            string hoy = "Hoy (" + DateTime.Today.ToString("d MMM", new CultureInfo("es-ES")).Replace(".", "") + ")";
            TextRenderer.DrawText(g, hoy, fuente, new Point(x + 8, y + 3), Theme.TextMuted);
        }

        // Dibuja una píldora de estado y devuelve dónde acaba
        private int DibujarPildora(Graphics g, string estado, int x, int y)
        {
            Font fuente = Theme.BodyBold(12);
            string texto = Theme.TextoEstado(estado);
            int ancho = TextRenderer.MeasureText(texto, fuente).Width + 30;
            Rectangle caja = new Rectangle(x, y, ancho, 24);

            GraphicsPath forma = Gfx.RoundedRect(caja, 11);
            SolidBrush fondo = new SolidBrush(Theme.Suave(Theme.ColorEstado(estado)));
            SolidBrush punto = new SolidBrush(Theme.ColorEstado(estado));
            g.FillPath(fondo, forma);
            g.FillEllipse(punto, x + 9, y + 9, 7, 7);
            punto.Dispose();
            fondo.Dispose();
            forma.Dispose();
            TextRenderer.DrawText(g, texto, fuente, new Rectangle(x + 21, y, ancho - 21, 24), Theme.TextoPildora(estado),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            return x + ancho;
        }
    }
}
