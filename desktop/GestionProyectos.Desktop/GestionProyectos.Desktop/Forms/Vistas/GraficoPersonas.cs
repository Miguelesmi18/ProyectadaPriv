using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el gráfico de barras de horas estimadas y reales por persona del wireframe no existe como control estándar
    // =====================================================================
    //  Gráfico de barras: horas estimadas (gris) y reales (azul) por persona
    // =====================================================================
    public class GraficoPersonas : Control
    {
        private List<HorasPersona> personas = new List<HorasPersona>();
        private Color grisEstimadas = ColorTranslator.FromHtml("#D5D8E0");

        public GraficoPersonas()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void Poner(List<HorasPersona> lista)
        {
            personas = lista;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            Font pequena = Theme.Body(12);

            if (personas.Count == 0)
            {
                TextRenderer.DrawText(g, "Todavía no hay horas en este proyecto.", pequena, new Point(0, 10), Theme.TextMuted);
            }
            else
            {
                // Valor más alto, para calcular la altura de las barras
                decimal maximo = 1;
                for (int i = 0; i < personas.Count; i++)
                {
                    HorasPersona p = personas[i];
                    if (p.Estimadas > maximo)
                    {
                        maximo = p.Estimadas;
                    }
                    if (p.Reales > maximo)
                    {
                        maximo = p.Reales;
                    }
                }

                int abajo = Height - 40;            // línea de abajo de las barras
                int altoMaximo = abajo - 4;
                int anchoBarra = 26;
                int anchoGrupo = 106;
                int xInicio = (Width - personas.Count * anchoGrupo) / 2;

                for (int i = 0; i < personas.Count; i++)
                {
                    HorasPersona p = personas[i];
                    int centro = xInicio + i * anchoGrupo + anchoGrupo / 2;
                    int altoEstimadas = (int)(p.Estimadas / maximo * altoMaximo);
                    int altoReales = (int)(p.Reales / maximo * altoMaximo);

                    SolidBrush gris = new SolidBrush(grisEstimadas);
                    SolidBrush azul = new SolidBrush(Theme.Primary);
                    g.FillRectangle(gris, centro - anchoBarra - 2, abajo - altoEstimadas, anchoBarra, altoEstimadas);
                    g.FillRectangle(azul, centro + 2, abajo - altoReales, anchoBarra, altoReales);
                    azul.Dispose();
                    gris.Dispose();

                    // Nombre y horas reales debajo
                    Rectangle zonaNombre = new Rectangle(centro - anchoGrupo / 2, abajo + 6, anchoGrupo, 16);
                    TextRenderer.DrawText(g, p.Nombre, pequena, zonaNombre, Theme.TextMuted, TextFormatFlags.HorizontalCenter);
                    Rectangle zonaHoras = new Rectangle(centro - anchoGrupo / 2, abajo + 22, anchoGrupo, 16);
                    TextRenderer.DrawText(g, Formato.Horas(p.Reales), Theme.BodyBold(12), zonaHoras, Theme.Text, TextFormatFlags.HorizontalCenter);
                }
            }
        }

        // La leyenda (■ Estimadas  ■ Reales) va a la altura del título de la tarjeta,
        // así que la dibujamos en la tarjeta que contiene el gráfico (su "Parent")
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (Parent != null)
            {
                Parent.Paint += Padre_Paint;
            }
        }

        private void Padre_Paint(object sender, PaintEventArgs e)
        {
            Control controlPadre = (Control)sender;
            Graphics g = e.Graphics;
            Font pequena = Theme.Body(12);
            int x = controlPadre.Width - 150;
            SolidBrush gris = new SolidBrush(grisEstimadas);
            SolidBrush azul = new SolidBrush(Theme.Primary);
            g.FillRectangle(gris, x, 27, 10, 10);
            g.FillRectangle(azul, x + 82, 27, 10, 10);
            azul.Dispose();
            gris.Dispose();
            TextRenderer.DrawText(g, "Estimadas", pequena, new Point(x + 14, 24), Theme.TextMuted);
            TextRenderer.DrawText(g, "Reales", pequena, new Point(x + 96, 24), Theme.TextMuted);
        }
    }
}
