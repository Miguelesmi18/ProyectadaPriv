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
    // D08 · Cronograma (diagrama de Gantt) del proyecto.
    // Cada tarea es una fila con una barra desde su fecha de inicio hasta su fecha de fin.
    // Las tareas que bloquean a otras (críticas) llevan un borde rojo.
    //   - Clic en una fila → editar la tarea (D07), donde se cambian sus fechas
    // Es un formulario sin borde que FormDetalleProyecto mete en su panel (TopLevel = false).
    public class FormCronograma : Form
    {
        private FormDetalleProyecto formPantalla;
        private PanelSuave panelZonaScroll = new PanelSuave();
        private Diagrama panelDiagrama;

        // Franja roja de arriba: "⚠ 2 tareas fuera de las fechas del proyecto…"
        private Label labelFueraDeFechas = new Label();

        public FormCronograma(FormDetalleProyecto formPantallaProyecto)
        {
            formPantalla = formPantallaProyecto;

            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: las pestañas Tablero, Cronograma y Estadísticas cambian dentro de la misma pantalla del proyecto, como en el wireframe
            // Formulario metido dentro de un panel, como las pantallas del proyecto de clase
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Theme.Background;

            // Tarjeta blanca con el diagrama dentro (con barras de desplazamiento si no cabe)
            RoundedPanel panelTarjeta = Ui.Tarjeta();
            panelTarjeta.Dock = DockStyle.Fill;
            panelTarjeta.Padding = new Padding(1, 1, 1, 1);

            panelDiagrama = new Diagrama(formPantalla);
            panelZonaScroll.Dock = DockStyle.Fill;
            panelZonaScroll.AutoScroll = true;
            panelZonaScroll.BackColor = Color.White;
            panelZonaScroll.Controls.Add(panelDiagrama);
            panelZonaScroll.Resize += panelZonaScroll_Resize;
            panelTarjeta.Controls.Add(panelZonaScroll);

            // Leyenda de abajo
            Leyenda controlLeyenda = new Leyenda();
            controlLeyenda.Dock = DockStyle.Bottom;
            controlLeyenda.Height = 48;

            // Aviso de tareas fuera de fechas (oculto hasta que haga falta)
            labelFueraDeFechas.Dock = DockStyle.Top;
            labelFueraDeFechas.Height = 40;
            labelFueraDeFechas.AutoSize = false;
            labelFueraDeFechas.AutoEllipsis = true;   // si el texto es largo, acaba en "…"
            labelFueraDeFechas.TextAlign = ContentAlignment.MiddleLeft;
            labelFueraDeFechas.Padding = new Padding(14, 0, 14, 0);
            labelFueraDeFechas.Font = Theme.BodyBold(13);
            labelFueraDeFechas.ForeColor = Theme.ErrorText;
            labelFueraDeFechas.BackColor = Theme.ErrorBg;
            labelFueraDeFechas.Visible = false;

            Controls.Add(panelTarjeta);
            Controls.Add(controlLeyenda);
            Controls.Add(labelFueraDeFechas);
        }

        private void panelZonaScroll_Resize(object sender, EventArgs e)
        {
            panelDiagrama.Ajustar(panelZonaScroll.ClientSize.Width);
        }

        public void Mostrar(Proyecto proyecto, List<Tarea> tareas)
        {
            panelDiagrama.Datos(proyecto, tareas);
            panelDiagrama.Ajustar(panelZonaScroll.ClientSize.Width);
            AvisarFueraDeFechas(proyecto, tareas);
        }

        // Cuenta las tareas que se salen de las fechas del proyecto y, si hay alguna,
        // enseña la franja roja con sus nombres.
        private void AvisarFueraDeFechas(Proyecto proyecto, List<Tarea> tareas)
        {
            int cuantas = 0;
            string nombres = "";
            for (int i = 0; i < tareas.Count; i++)
            {
                Tarea t = tareas[i];
                if (EstaFueraDeFechas(proyecto, t))
                {
                    cuantas++;
                    if (nombres != "")
                    {
                        nombres = nombres + ", ";
                    }
                    nombres = nombres + t.Titulo;
                }
            }

            if (cuantas == 0)
            {
                labelFueraDeFechas.Visible = false;
            }
            else
            {
                string texto = "⚠ " + Formato.Tareas(cuantas) + " fuera de las fechas del proyecto ("
                               + proyecto.Fechas() + "): " + nombres
                               + ". Ábrelas y cambia sus fechas.";
                if (cuantas == 1)
                {
                    texto = "⚠ 1 tarea fuera de las fechas del proyecto (" + proyecto.Fechas() + "): "
                            + nombres + ". Ábrela y cambia sus fechas.";
                }
                labelFueraDeFechas.Text = texto;
                labelFueraDeFechas.Visible = true;
            }
        }

        // ¿La tarea empieza antes que el proyecto o acaba después?
        // Es "static" para poder usarla también desde el Diagrama.
        public static bool EstaFueraDeFechas(Proyecto proyecto, Tarea t)
        {
            if (t.FechaInicioPrev != null && t.FechaInicioPrev.Value.Date < proyecto.FechaInicio.Date)
            {
                return true;
            }
            if (t.FechaFinPrev != null && proyecto.FechaFin != null && t.FechaFinPrev.Value.Date > proyecto.FechaFin.Value.Date)
            {
                return true;
            }
            return false;
        }

        public int NumeroDeSemanas()
        {
            return panelDiagrama.Semanas;
        }

        // porDias = true → una columna por día; false → una columna por semana
        public void CambiarEscala(bool porDias)
        {
            panelDiagrama.PorDias = porDias;
            panelDiagrama.Ajustar(panelZonaScroll.ClientSize.Width);
        }

    }
}
