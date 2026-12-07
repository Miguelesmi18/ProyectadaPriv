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
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, List.Sort con un método de comparación, CultureInfo para las fechas en castellano)
    // Por qué: el cronograma del wireframe (barras por fechas, tareas ordenadas y meses en castellano) no existe como control estándar
    // =====================================================================
    //  El diagrama: se dibuja entero en OnPaint
    // =====================================================================
    public class Diagrama : PanelSuave
    {
        private const int ANCHO_NOMBRES = 300;   // columna de la izquierda con los nombres
        private const int ALTO_CABECERA = 44;
        private const int ALTO_FILA = 56;
        private const int ALTO_BARRA = 24;

        public int Semanas = 1;
        public bool PorDias = false;

        private FormDetalleProyecto formPantalla;
        private Proyecto proyecto;
        private List<Tarea> filas = new List<Tarea>();
        private DateTime inicio;        // lunes de la primera semana que se ve
        private float anchoDia = 10;    // píxeles que ocupa un día

        public Diagrama(FormDetalleProyecto formPantallaProyecto)
        {
            formPantalla = formPantallaProyecto;
            BackColor = Color.White;
            MouseMove += Diagrama_MouseMove;
            MouseUp += Diagrama_MouseUp;
        }

        public void Datos(Proyecto p, List<Tarea> tareas)
        {
            proyecto = p;

            // Las tareas ordenadas por fecha de inicio
            filas = new List<Tarea>(tareas);
            filas.Sort(CompararInicio);

            // El diagrama empieza el lunes de la semana en la que empieza el proyecto
            // (o antes, si alguna tarea empieza antes) y acaba con la última fecha.
            DateTime desde = p.FechaInicio;
            DateTime hasta = p.FechaInicio.AddMonths(3);
            if (p.FechaFin != null)
            {
                hasta = p.FechaFin.Value;
            }
            for (int i = 0; i < filas.Count; i++)
            {
                Tarea t = filas[i];
                if (t.FechaInicioPrev != null && t.FechaInicioPrev.Value < desde)
                {
                    desde = t.FechaInicioPrev.Value;
                }
                if (t.FechaFinPrev != null && t.FechaFinPrev.Value > hasta)
                {
                    hasta = t.FechaFinPrev.Value;
                }
            }
            int diasDesdeLunes = ((int)desde.DayOfWeek + 6) % 7;
            inicio = desde.Date.AddDays(-diasDesdeLunes);
            Semanas = (int)Math.Ceiling(((hasta.Date - inicio).TotalDays + 1) / 7.0);
            if (Semanas < 1)
            {
                Semanas = 1;
            }
            Invalidate();
        }

        private int CompararInicio(Tarea a, Tarea b)
        {
            DateTime fa = DateTime.MaxValue;
            DateTime fb = DateTime.MaxValue;
            if (a.FechaInicioPrev != null)
            {
                fa = a.FechaInicioPrev.Value;
            }
            if (b.FechaInicioPrev != null)
            {
                fb = b.FechaInicioPrev.Value;
            }
            return fa.CompareTo(fb);
        }

        // Calcula el tamaño: por semanas, las columnas llenan el ancho; por días, 30 px por día
        public void Ajustar(int anchoVisible)
        {
            if (PorDias)
            {
                anchoDia = 30;
            }
            else
            {
                float anchoSemana = (anchoVisible - ANCHO_NOMBRES - 2) / (float)Semanas;
                if (anchoSemana < 70)
                {
                    anchoSemana = 70;
                }
                anchoDia = anchoSemana / 7;
            }
            int ancho = ANCHO_NOMBRES + (int)(anchoDia * 7 * Semanas) + 2;
            int alto = ALTO_CABECERA + filas.Count * ALTO_FILA + 2;
            Size = new Size(ancho, alto);
            Invalidate();
        }

        // Posición x (en píxeles) de una fecha
        private float X(DateTime fecha)
        {
            return ANCHO_NOMBRES + (float)(fecha.Date - inicio).TotalDays * anchoDia;
        }

        // Fechas de inicio y fin de la barra de una tarea (false si no tiene fechas)
        private bool FechasDe(Tarea t, out DateTime desde, out DateTime hasta)
        {
            desde = DateTime.MinValue;
            hasta = DateTime.MinValue;
            if (t.FechaInicioPrev == null || t.FechaFinPrev == null)
            {
                return false;
            }

            desde = t.FechaInicioPrev.Value;
            hasta = t.FechaFinPrev.Value;
            return true;
        }

        // Rectángulo de la barra de la fila número "fila"
        private Rectangle Barra(int fila, DateTime desde, DateTime hasta)
        {
            int x = (int)X(desde);
            int ancho = (int)(X(hasta.AddDays(1)) - X(desde));
            int y = ALTO_CABECERA + fila * ALTO_FILA + (ALTO_FILA - ALTO_BARRA) / 2;
            return new Rectangle(x, y, ancho, ALTO_BARRA);
        }

        // ---------- Dibujar ----------
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            if (proyecto != null)
            {
                DibujarCabecera(g);
                DibujarLimitesProyecto(g);
                for (int i = 0; i < filas.Count; i++)
                {
                    DibujarFila(g, i);
                }
                DibujarHoy(g);
            }
        }

        // Fila de arriba: "TAREA | 28 sep | 5 oct | ..." y líneas verticales
        private void DibujarCabecera(Graphics g)
        {
            SolidBrush gris = new SolidBrush(Theme.InputFill);
            g.FillRectangle(gris, 0, 0, Width, ALTO_CABECERA);
            gris.Dispose();

            Font fuente = Theme.BodyBold(12);
            CultureInfo es = new CultureInfo("es-ES");
            TextRenderer.DrawText(g, "TAREA", fuente, new Point(16, 15), Theme.TextMuted);

            Pen linea = new Pen(Theme.Border);
            int columnas = Semanas;
            int diasPorColumna = 7;
            if (PorDias)
            {
                columnas = Semanas * 7;
                diasPorColumna = 1;
            }

            for (int c = 0; c < columnas; c++)
            {
                DateTime dia = inicio.AddDays(c * diasPorColumna);
                float x = X(dia);
                g.DrawLine(linea, x, 0, x, Height);

                string texto = dia.ToString("d MMM", es).Replace(".", "");
                if (PorDias)
                {
                    texto = dia.ToString("dd");
                }
                TextRenderer.DrawText(g, texto, fuente, new Point((int)x + 8, 15), Theme.TextMuted);
            }
            g.DrawLine(linea, 0, ALTO_CABECERA, Width, ALTO_CABECERA);
            g.DrawLine(linea, ANCHO_NOMBRES, 0, ANCHO_NOMBRES, Height);
            linea.Dispose();
        }

        private void DibujarFila(Graphics g, int i)
        {
            Tarea t = filas[i];
            int y = ALTO_CABECERA + i * ALTO_FILA;

            Pen linea = new Pen(Theme.Border);
            g.DrawLine(linea, 0, y + ALTO_FILA, Width, y + ALTO_FILA);
            linea.Dispose();

            // Nombre de la tarea y texto de debajo
            Rectangle zonaNombre = new Rectangle(16, y + 9, ANCHO_NOMBRES - 30, 20);
            TextRenderer.DrawText(g, t.Titulo, Theme.BodyBold(14), zonaNombre, Theme.Text,
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left);

            Color colorDetalle = Theme.TextMuted;
            string detalle = TextoDetalle(t);
            if (t.BloqueaA > 0 || EstaFueraDeFechas(t))
            {
                colorDetalle = Theme.ErrorText;
            }
            Rectangle zonaDetalle = new Rectangle(16, y + 30, ANCHO_NOMBRES - 30, 18);
            TextRenderer.DrawText(g, detalle, Theme.Body(12), zonaDetalle, colorDetalle,
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left);

            // Barra de colores
            DateTime desde;
            DateTime hasta;
            if (!FechasDe(t, out desde, out hasta))
            {
                TextRenderer.DrawText(g, "Sin fechas", Theme.Body(12), new Point(ANCHO_NOMBRES + 10, y + 20), Theme.TextMuted);
            }
            else
            {
                Rectangle barra = Barra(i, desde, hasta);
                GraphicsPath forma = Gfx.RoundedRect(barra, 6);
                SolidBrush relleno = new SolidBrush(Theme.ColorEstado(t.Columna()));
                g.FillPath(relleno, forma);

                // Las tareas críticas (bloquean a otras) llevan borde rojo
                if (t.BloqueaA > 0)
                {
                    Pen rojo = new Pen(Theme.ErrorText, 2);
                    g.DrawPath(rojo, forma);
                    rojo.Dispose();
                }
                // Las tareas fuera de las fechas del proyecto llevan borde rojo discontinuo
                else if (EstaFueraDeFechas(t))
                {
                    Pen rojo = new Pen(Theme.ErrorText, 2);
                    rojo.DashStyle = DashStyle.Dash;
                    g.DrawPath(rojo, forma);
                    rojo.Dispose();
                }
                relleno.Dispose();
                forma.Dispose();
            }
        }

        // Texto gris de debajo del nombre
        private string TextoDetalle(Tarea t)
        {
            if (EstaFueraDeFechas(t))
            {
                return "⚠ Fuera de las fechas del proyecto";
            }
            if (t.BloqueaA > 0)
            {
                return "Bloquea " + Formato.Tareas(t.BloqueaA);
            }
            if (t.Dependencias.Count > 0)
            {
                return "Depende de: " + t.Dependencias[0].Titulo;
            }
            if (t.Terminada())
            {
                return "—";
            }
            return "Vence " + Formato.FechaCorta(t.FechaFinPrev);
        }

        // Si cambian las fechas del proyecto, las tareas que se salen se avisan aquí
        private bool EstaFueraDeFechas(Tarea t)
        {
            return FormCronograma.EstaFueraDeFechas(proyecto, t);
        }

        // Dos líneas rojas discontinuas: donde empieza y donde acaba el proyecto.
        // Lo que queda fuera de ellas está fuera de las fechas del proyecto.
        private void DibujarLimitesProyecto(Graphics g)
        {
            Pen rojo = new Pen(Theme.ErrorText, 1);
            rojo.DashStyle = DashStyle.Dash;

            float xInicio = X(proyecto.FechaInicio);
            g.DrawLine(rojo, xInicio, ALTO_CABECERA, xInicio, Height);

            if (proyecto.FechaFin != null)
            {
                // El fin es al acabar el último día, por eso sumamos 1
                float xFin = X(proyecto.FechaFin.Value.AddDays(1));
                g.DrawLine(rojo, xFin, ALTO_CABECERA, xFin, Height);
            }
            rojo.Dispose();
        }

        // Línea azul vertical en el día de hoy
        private void DibujarHoy(Graphics g)
        {
            DateTime hoy = DateTime.Today;
            if (hoy >= inicio && hoy <= inicio.AddDays(Semanas * 7))
            {
                float x = X(hoy) + anchoDia / 2;
                Pen azul = new Pen(Theme.Primary, 2);
                g.DrawLine(azul, x, ALTO_CABECERA, x, Height);
                azul.Dispose();
            }
        }

        // ---------- Ratón ----------

        // Número de fila debajo del ratón (-1 si está en la cabecera o fuera)
        private int FilaEn(Point punto)
        {
            if (punto.Y < ALTO_CABECERA)
            {
                return -1;
            }
            int fila = (punto.Y - ALTO_CABECERA) / ALTO_FILA;
            if (fila >= filas.Count)
            {
                return -1;
            }
            return fila;
        }

        // Mano encima de una fila: se puede hacer clic para abrirla
        private void Diagrama_MouseMove(object sender, MouseEventArgs e)
        {
            if (FilaEn(e.Location) >= 0)
            {
                Cursor = Cursors.Hand;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        // Clic en una fila → editar la tarea
        private void Diagrama_MouseUp(object sender, MouseEventArgs e)
        {
            int fila = FilaEn(e.Location);
            if (e.Button == MouseButtons.Left && fila >= 0)
            {
                formPantalla.EditarTarea(filas[fila]);
            }
        }
    }
}
