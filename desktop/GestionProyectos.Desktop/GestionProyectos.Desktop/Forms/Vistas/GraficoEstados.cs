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
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: la barra de colores apilada por estado del wireframe no existe como control estándar
    // =====================================================================
    //  Tareas por estado: barra de colores apilada y la lista con los números
    // =====================================================================
    public class GraficoEstados : Control
    {
        private string[] estados = { "POR_HACER", "EN_PROGRESO", "EN_REVISION", "HECHO", "BLOQUEADA" };
        private int[] cantidades = new int[5];

        public GraficoEstados()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        // El orden es el del array "estados": Por hacer, En progreso, En revisión, Hecho y Bloqueada.
        // Se cuenta tarea a tarea, como en el tablero: una tarea bloqueada que no está hecha
        // va solo a "Bloqueada" y no también a su estado, para que la suma sea el total de tareas.
        public void Poner(List<ResumenTarea> tareas)
        {
            for (int i = 0; i < cantidades.Length; i++)
            {
                cantidades[i] = 0;
            }
            if (tareas != null)
            {
                for (int i = 0; i < tareas.Count; i++)
                {
                    ResumenTarea t = tareas[i];
                    int columna = 4;
                    if (!t.Bloqueada || t.Estado == "HECHO")
                    {
                        // Busca la posición de su estado en el array (sin salir del bucle a la fuerza)
                        columna = -1;
                        int j = 0;
                        while (j < 4 && columna == -1)
                        {
                            if (estados[j] == t.Estado)
                            {
                                columna = j;
                            }
                            j++;
                        }
                    }
                    if (columna >= 0)
                    {
                        cantidades[columna]++;
                    }
                }
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int total = 0;
            for (int i = 0; i < cantidades.Length; i++)
            {
                int n = cantidades[i];
                total = total + n;
            }

            // Barra apilada: cada estado ocupa una parte proporcional
            Rectangle barra = new Rectangle(0, 2, Width - 1, 12);
            GraphicsPath forma = Gfx.RoundedRect(barra, 6);
            g.SetClip(forma);
            SolidBrush fondo = new SolidBrush(Theme.Border);
            g.FillRectangle(fondo, barra);
            fondo.Dispose();
            float x = 0;
            for (int i = 0; i < estados.Length && total > 0; i++)
            {
                float ancho = barra.Width * cantidades[i] / (float)total;
                SolidBrush pincel = new SolidBrush(Theme.ColorEstado(estados[i]));
                g.FillRectangle(pincel, x, barra.Top, ancho, barra.Height);
                pincel.Dispose();
                x = x + ancho;
            }
            g.ResetClip();
            forma.Dispose();

            // Lista: ● Por hacer ........ 5
            int y = 26;
            for (int i = 0; i < estados.Length; i++)
            {
                SolidBrush punto = new SolidBrush(Theme.ColorEstado(estados[i]));
                g.FillEllipse(punto, 0, y + 5, 9, 9);
                punto.Dispose();
                TextRenderer.DrawText(g, Theme.TextoEstado(estados[i]), Theme.Body(13), new Point(18, y), Theme.Text);
                TextRenderer.DrawText(g, cantidades[i].ToString(), Theme.BodyBold(13),
                    new Rectangle(Width - 40, y, 40, 20), Theme.Text, TextFormatFlags.Right);
                y = y + 28;
            }
        }
    }
}
