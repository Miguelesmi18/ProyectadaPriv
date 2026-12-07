using System;
using System.Net;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Esta parte es de información externa que no sale en los vídeos
    // (TextRenderer para escribir texto al dibujar, arrastrar y soltar (drag & drop), List.Sort con un método de comparación)
    // Por qué: el wireframe D06 mueve las tarjetas de una columna a otra y ordena las tareas por fecha
    // D06 · Tablero kanban del proyecto.
    // 5 columnas: Por hacer · En progreso · En revisión · Hecho · Bloqueada.
    // Arrastrar una tarjeta a otra columna cambia su estado (PATCH /api/tareas/{id}/estado).
    // No se puede soltar en «Bloqueada»: esa columna la calcula la API.
    // Clic en una tarjeta → editar la tarea (D07).
    // Es un formulario sin borde que FormDetalleProyecto mete en su panel (TopLevel = false).
    public class FormTablero : Form
    {
        private static string[] estados = { "POR_HACER", "EN_PROGRESO", "EN_REVISION", "HECHO", "BLOQUEADA" };

        private FormDetalleProyecto formPantalla;   // la pantalla del proyecto (para abrir tareas y recargar)
        private Proyecto proyecto;
        private List<Tarea> tareas = new List<Tarea>();

        // Filtros de arriba
        private BotonBlanco buttonResponsable;
        private BotonBlanco buttonPrioridad;
        private BotonBlanco buttonFecha;
        private int filtroResponsable = 0;      // 0 = todos; si no, el id del técnico
        private string filtroPrioridad = "";    // "" = todas
        private int ordenFecha = 0;             // 0 = sin ordenar, 1 = más próximas primero, 2 = más lejanas primero

        // Las 5 columnas
        private TableLayoutPanel tableLayoutPanelColumnas = new TableLayoutPanel();
        private List<ListaSuave> listas = new List<ListaSuave>();
        private List<Label> contadores = new List<Label>();

        // Para saber si el usuario hace clic o arrastra una tarjeta
        private Tarea tareaPulsada;
        private Point puntoPulsado;

        public FormTablero(FormDetalleProyecto formPantallaProyecto)
        {
            formPantalla = formPantallaProyecto;

            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: las pestañas Tablero, Cronograma y Estadísticas cambian dentro de la misma pantalla del proyecto, como en el wireframe
            // Formulario metido dentro de un panel, como las pantallas del proyecto de clase
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Theme.Background;

            // ---- Filtros ----
            FlowLayoutPanel flowLayoutPanelFilaFiltros = new FlowLayoutPanel();
            flowLayoutPanelFilaFiltros.Dock = DockStyle.Top;
            flowLayoutPanelFilaFiltros.Height = 54;
            flowLayoutPanelFilaFiltros.BackColor = Theme.Background;

            buttonResponsable = Ui.BotonFiltro("Responsable: Todos");
            buttonPrioridad = Ui.BotonFiltro("Prioridad: Todas");
            buttonFecha = Ui.BotonFiltro("Fecha fin");
            buttonResponsable.Margin = new Padding(0, 0, 10, 0);
            buttonPrioridad.Margin = new Padding(0, 0, 10, 0);
            buttonFecha.Margin = new Padding(0, 0, 10, 0);
            buttonResponsable.Click += buttonResponsable_Click;
            buttonPrioridad.Click += buttonPrioridad_Click;
            buttonFecha.Click += buttonFecha_Click;
            flowLayoutPanelFilaFiltros.Controls.Add(buttonResponsable);
            flowLayoutPanelFilaFiltros.Controls.Add(buttonPrioridad);
            flowLayoutPanelFilaFiltros.Controls.Add(buttonFecha);

            // ---- Columnas del mismo ancho ----
            tableLayoutPanelColumnas.Dock = DockStyle.Fill;
            tableLayoutPanelColumnas.ColumnCount = estados.Length;
            tableLayoutPanelColumnas.RowCount = 1;
            tableLayoutPanelColumnas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < estados.Length; i++)
            {
                tableLayoutPanelColumnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
                Control controlColumna = CrearColumna(estados[i], i);
                tableLayoutPanelColumnas.Controls.Add(controlColumna, i, 0);
            }

            Controls.Add(tableLayoutPanelColumnas);
            Controls.Add(flowLayoutPanelFilaFiltros);
        }

        // Una columna gris: cabecera (● Por hacer      5) y la lista de tarjetas
        private Control CrearColumna(string estado, int numero)
        {
            RoundedPanel panelColumna = new RoundedPanel();
            panelColumna.Dock = DockStyle.Fill;
            panelColumna.FillColor = Theme.Column;
            panelColumna.BackColor = Theme.Background;
            panelColumna.Radius = 12;
            panelColumna.Padding = new Padding(10, 48, 4, 10);
            int izquierda = 6;
            int derecha = 6;
            if (numero == 0)
            {
                izquierda = 0;
            }
            if (numero == estados.Length - 1)
            {
                derecha = 0;
            }
            panelColumna.Margin = new Padding(izquierda, 0, derecha, 0);

            // Punto de color + nombre del estado
            Panel panelPunto = new PanelRedondo(Theme.ColorEstado(estado));
            panelPunto.SetBounds(14, 20, 10, 10);
            Label labelNombre = Ui.Texto(Theme.TextoEstado(estado), Theme.BodyBold(14), Theme.Text, 30, 14);
            labelNombre.BackColor = Theme.Column;

            // Contador en una cajita blanca a la derecha
            Label labelContador = new Label();
            labelContador.Text = "0";
            labelContador.Font = Theme.BodyBold(12);
            labelContador.BackColor = Color.White;
            labelContador.TextAlign = ContentAlignment.MiddleCenter;
            labelContador.Size = new Size(26, 22);
            labelContador.Name = "contador";
            contadores.Add(labelContador);

            ListaSuave flowLayoutPanelLista = new ListaSuave();
            flowLayoutPanelLista.Dock = DockStyle.Fill;
            flowLayoutPanelLista.BackColor = Theme.Column;
            flowLayoutPanelLista.Tag = estado;   // guardamos el estado de la columna
            flowLayoutPanelLista.AllowDrop = true;
            flowLayoutPanelLista.DragOver += flowLayoutPanelLista_DragOver;
            flowLayoutPanelLista.DragDrop += flowLayoutPanelLista_DragDrop;
            flowLayoutPanelLista.Resize += flowLayoutPanelLista_Resize;
            listas.Add(flowLayoutPanelLista);

            panelColumna.Controls.Add(flowLayoutPanelLista);
            panelColumna.Controls.Add(panelPunto);
            panelColumna.Controls.Add(labelNombre);
            panelColumna.Controls.Add(labelContador);
            panelColumna.Resize += panelColumna_Resize;
            return panelColumna;
        }

        // El contador siempre pegado a la derecha de la columna
        private void panelColumna_Resize(object sender, EventArgs e)
        {
            Control controlColumna = (Control)sender;
            Control controlContador = controlColumna.Controls["contador"];
            controlContador.Location = new Point(controlColumna.Width - controlContador.Width - 12, 13);
        }

        // Las tarjetas ocupan todo el ancho de la columna
        private void flowLayoutPanelLista_Resize(object sender, EventArgs e)
        {
            ListaSuave flowLayoutPanelLista = (ListaSuave)sender;
            for (int i = 0; i < flowLayoutPanelLista.Controls.Count; i++)
            {
                Control controlTarjeta = flowLayoutPanelLista.Controls[i];
                controlTarjeta.Width = flowLayoutPanelLista.ClientSize.Width - 8;
            }
        }

        // ---------- Pintar ----------
        public void Mostrar(Proyecto p, List<Tarea> lista)
        {
            proyecto = p;
            tareas = lista;
            Pintar();
        }

        private void Pintar()
        {
            // 1. Aplicamos los filtros
            List<Tarea> filtradas = new List<Tarea>();
            for (int i = 0; i < tareas.Count; i++)
            {
                Tarea t = tareas[i];
                bool pasaResponsable = filtroResponsable == 0 || TieneResponsable(t, filtroResponsable);
                bool pasaPrioridad = filtroPrioridad == "" || t.Prioridad == filtroPrioridad;
                if (pasaResponsable && pasaPrioridad)
                {
                    filtradas.Add(t);
                }
            }

            // 2. Ordenamos
            if (ordenFecha == 1)
            {
                filtradas.Sort(CompararFechaFin);
            }
            else if (ordenFecha == 2)
            {
                filtradas.Sort(CompararFechaFin);
                filtradas.Reverse();
            }
            else
            {
                filtradas.Sort(CompararCriticas);   // las que bloquean a más tareas, arriba
            }

            // 3. Ponemos cada tarea en su columna
            for (int i = 0; i < estados.Length; i++)
            {
                ListaSuave flowLayoutPanelLista = listas[i];
                flowLayoutPanelLista.SuspendLayout();
                flowLayoutPanelLista.Controls.Clear();

                int cuantas = 0;
                for (int j = 0; j < filtradas.Count; j++)
                {
                    Tarea t = filtradas[j];
                    if (t.Columna() == estados[i])
                    {
                        flowLayoutPanelLista.Controls.Add(CrearTarjeta(t, estados[i], flowLayoutPanelLista.ClientSize.Width - 8));
                        cuantas++;
                    }
                }

                // Debajo de "Por hacer" va el botón "+ Añadir tarea"
                if (estados[i] == "POR_HACER")
                {
                    flowLayoutPanelLista.Controls.Add(CrearBotonAnadir(flowLayoutPanelLista.ClientSize.Width - 8));
                }

                contadores[i].Text = cuantas.ToString();
                flowLayoutPanelLista.ResumeLayout();
            }
        }

        private bool TieneResponsable(Tarea t, int idUsuario)
        {
            bool encontrado = false;
            int i = 0;
            while (i < t.Responsables.Count && !encontrado)
            {
                Responsable x = t.Responsables[i];
                if (x.IdUsuario == idUsuario)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        // Para ordenar por fecha de fin (las que no tienen fecha, al final)
        private int CompararFechaFin(Tarea a, Tarea b)
        {
            DateTime fa = DateTime.MaxValue;
            DateTime fb = DateTime.MaxValue;
            if (a.FechaFinPrev != null)
            {
                fa = a.FechaFinPrev.Value;
            }
            if (b.FechaFinPrev != null)
            {
                fb = b.FechaFinPrev.Value;
            }
            return fa.CompareTo(fb);
        }

        private int CompararCriticas(Tarea a, Tarea b)
        {
            if (a.BloqueaA != b.BloqueaA)
            {
                return b.BloqueaA.CompareTo(a.BloqueaA);
            }
            return a.IdTarea.CompareTo(b.IdTarea);
        }

        // ---------- Tarjeta de una tarea ----------
        private Control CrearTarjeta(Tarea t, string columna, int ancho)
        {
            PanelConFranja panelTarjeta = new PanelConFranja(Theme.ColorEstado(columna));
            panelTarjeta.Width = ancho;
            panelTarjeta.Margin = new Padding(0, 0, 0, 12);
            panelTarjeta.Cursor = Cursors.Hand;
            panelTarjeta.Tag = t;

            int anchoTexto = ancho - 30;
            Label labelTitulo = Ui.Parrafo(t.Titulo, Theme.BodyBold(14), Theme.Text, 16, 14, anchoTexto);
            Label labelInfo = Ui.Parrafo(TextoInfo(t, columna), Theme.Body(12), Theme.TextMuted, 16, labelTitulo.Bottom + 6, anchoTexto);

            // Abajo: avatares de los responsables y "⏱ 3,5 / 6 h"
            int yAbajo = labelInfo.Bottom + 28;
            int x = 16;
            for (int i = 0; i < t.Responsables.Count && i < 3; i++)
            {
                Avatar controlAvatar = new Avatar(t.Responsables[i].Iniciales(), 28);
                controlAvatar.Location = new Point(x, yAbajo);
                panelTarjeta.Controls.Add(controlAvatar);
                x = x + 32;
            }

            string textoHoras = "⏱ " + t.HorasReales.ToString("0.##") + " / " + t.HorasEstimadas.ToString("0.##") + " h";
            Color colorHoras = Theme.TextMuted;
            if (t.HorasEstimadas > 0 && t.HorasReales > t.HorasEstimadas)
            {
                colorHoras = Theme.ErrorText;   // se ha pasado de horas
            }
            Label labelHoras = Ui.Texto(textoHoras, Theme.Body(12), colorHoras, 0, yAbajo + 6);
            labelHoras.Left = ancho - TextRenderer.MeasureText(textoHoras, labelHoras.Font).Width - 14;
            labelHoras.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            panelTarjeta.Controls.Add(labelTitulo);
            panelTarjeta.Controls.Add(labelInfo);
            panelTarjeta.Controls.Add(labelHoras);
            panelTarjeta.Height = yAbajo + 28 + 14;

            // Los eventos del ratón van a la tarjeta y a todo lo que hay dentro
            ConectarRaton(panelTarjeta, t);
            for (int i = 0; i < panelTarjeta.Controls.Count; i++)
            {
                Control controlHijo = panelTarjeta.Controls[i];
                ConectarRaton(controlHijo, t);
            }
            return panelTarjeta;
        }

        // Texto gris de la tarjeta según la columna:
        //   "Vence 30/11 · Depende de: Endpoints de tareas"
        //   "Vence 15/10 · ⚠ Bloquea 5 tareas"
        //   "Cerrada 04/10"
        //   "Espera a: Endpoints de usuarios"
        private string TextoInfo(Tarea t, string columna)
        {
            if (columna == "HECHO")
            {
                if (t.FechaFinReal != null)
                {
                    return "Cerrada " + Formato.FechaCorta(t.FechaFinReal);
                }
                return "Terminada";
            }

            if (columna == "BLOQUEADA")
            {
                string espera = "";
                for (int i = 0; i < t.Dependencias.Count; i++)
                {
                    Dependencia d = t.Dependencias[i];
                    if (d.Estado != "HECHO")
                    {
                        if (espera != "")
                        {
                            espera = espera + ", ";
                        }
                        espera = espera + d.Titulo;
                    }
                }
                return "Espera a: " + espera;
            }

            string texto = "Vence " + Formato.FechaCorta(t.FechaFinPrev);
            if (t.BloqueaA > 0)
            {
                texto = texto + " · ⚠ Bloquea " + Formato.Tareas(t.BloqueaA);
            }
            else if (t.Dependencias.Count > 0)
            {
                string previas = "";
                for (int i = 0; i < t.Dependencias.Count; i++)
                {
                    Dependencia d = t.Dependencias[i];
                    if (previas != "")
                    {
                        previas = previas + ", ";
                    }
                    previas = previas + d.Titulo;
                }
                texto = texto + " · Depende de: " + previas;
            }
            return texto;
        }

        private void ConectarRaton(Control control, Tarea t)
        {
            control.Tag = t;
            control.Cursor = Cursors.Hand;
            control.MouseDown += panelTarjeta_MouseDown;
            control.MouseMove += panelTarjeta_MouseMove;
            control.MouseUp += panelTarjeta_MouseUp;

            // También se puede soltar una tarjeta encima de otra tarjeta
            control.AllowDrop = true;
            control.DragOver += panelTarjeta_DragOver;
            control.DragDrop += panelTarjeta_DragDrop;
        }

        // Botón con borde discontinuo "+ Añadir tarea"
        private Control CrearBotonAnadir(int ancho)
        {
            BotonDiscontinuo buttonAnadir = new BotonDiscontinuo();
            buttonAnadir.Text = "+ Añadir tarea";
            buttonAnadir.Size = new Size(ancho, 40);
            buttonAnadir.Click += buttonAnadir_Click;
            return buttonAnadir;
        }

        private void buttonAnadir_Click(object sender, EventArgs e)
        {
            formPantalla.NuevaTarea();
        }

        // ---------- Clic y arrastrar ----------
        private void panelTarjeta_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Control control = (Control)sender;
                tareaPulsada = (Tarea)control.Tag;
                puntoPulsado = Cursor.Position;
            }
        }

        // Si se mueve el ratón con el botón pulsado, empieza a arrastrar
        private void panelTarjeta_MouseMove(object sender, MouseEventArgs e)
        {
            if (tareaPulsada != null && e.Button == MouseButtons.Left)
            {
                int distanciaX = Math.Abs(Cursor.Position.X - puntoPulsado.X);
                int distanciaY = Math.Abs(Cursor.Position.Y - puntoPulsado.Y);
                if (distanciaX > 5 || distanciaY > 5)
                {
                    Tarea arrastrada = tareaPulsada;
                    tareaPulsada = null;   // ya no es un clic
                    DoDragDrop(arrastrada, DragDropEffects.Move);
                }
            }
        }

        // Si se suelta sin haber movido el ratón, es un clic → editar la tarea
        private void panelTarjeta_MouseUp(object sender, MouseEventArgs e)
        {
            if (tareaPulsada != null)
            {
                Tarea t = tareaPulsada;
                tareaPulsada = null;
                formPantalla.EditarTarea(t);
            }
        }

        // Mientras se arrastra por encima de una columna: ¿se puede soltar aquí?
        private void flowLayoutPanelLista_DragOver(object sender, DragEventArgs e)
        {
            string estado = (string)((Control)sender).Tag;
            e.Effect = EfectoParaSoltar(e, estado);
        }

        private void panelTarjeta_DragOver(object sender, DragEventArgs e)
        {
            Control controlTarjeta = (Control)sender;
            Tarea encima = (Tarea)controlTarjeta.Tag;
            e.Effect = EfectoParaSoltar(e, encima.Columna());
        }

        private DragDropEffects EfectoParaSoltar(DragEventArgs e, string estadoColumna)
        {
            Tarea t = (Tarea)e.Data.GetData(typeof(Tarea));
            if (t == null)
            {
                return DragDropEffects.None;
            }
            if (estadoColumna == "BLOQUEADA")
            {
                return DragDropEffects.None;   // no se puede soltar en «Bloqueada»
            }
            if (t.Columna() == estadoColumna)
            {
                return DragDropEffects.None;   // ya está en esa columna
            }
            return DragDropEffects.Move;
        }

        private void flowLayoutPanelLista_DragDrop(object sender, DragEventArgs e)
        {
            string estado = (string)((Control)sender).Tag;
            Soltar(e, estado);
        }

        private void panelTarjeta_DragDrop(object sender, DragEventArgs e)
        {
            Tarea encima = (Tarea)((Control)sender).Tag;
            Soltar(e, encima.Columna());
        }

        // Se ha soltado una tarjeta en otra columna: cambiamos el estado en la API
        private async void Soltar(DragEventArgs e, string estadoNuevo)
        {
            Tarea t = (Tarea)e.Data.GetData(typeof(Tarea));
            if (t != null && estadoNuevo != "BLOQUEADA" && t.Columna() != estadoNuevo)
            {
                try
                {
                    HttpStatusCode codigo = await HttpClientTareas.PatchEstadoAsync(t.IdTarea, estadoNuevo);
                    if (codigo == HttpStatusCode.OK)
                    {
                        FormPrincipal.Actual.Avisar("Estado cambiado", t.Titulo + " → " + Theme.TextoEstado(estadoNuevo));
                    }
                    else
                    {
                        // Por ejemplo, 409 TAREA_BLOQUEADA: "antes tienen que terminarse sus tareas previas"
                        Ui.MostrarError(Ui.VentanaDe(this));
                    }
                }
                catch (Exception ex)
                {
                    Ui.MostrarErrorInesperado(Ui.VentanaDe(this), ex);
                }
                await formPantalla.Recargar();
            }
        }

        // ---------- Filtros ----------
        private void buttonResponsable_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripResponsable = new ContextMenuStrip();
            contextMenuStripResponsable.Font = Theme.Body(13);
            ToolStripItem toolStripItemTodos = contextMenuStripResponsable.Items.Add("Todos");
            toolStripItemTodos.Tag = null;
            toolStripItemTodos.Click += ElegirResponsable_Click;
            if (proyecto != null)
            {
                for (int i = 0; i < proyecto.Miembros.Count; i++)
                {
                    Miembro m = proyecto.Miembros[i];
                    ToolStripItem toolStripItemOpcion = contextMenuStripResponsable.Items.Add(m.NombreCompleto());
                    toolStripItemOpcion.Tag = m;
                    toolStripItemOpcion.Click += ElegirResponsable_Click;
                }
            }
            contextMenuStripResponsable.Show(buttonResponsable, new Point(0, buttonResponsable.Height));
        }

        private void ElegirResponsable_Click(object sender, EventArgs e)
        {
            Miembro m = (Miembro)((ToolStripItem)sender).Tag;
            if (m == null)
            {
                filtroResponsable = 0;
                Ui.CambiarTextoFiltro(buttonResponsable, "Responsable: Todos");
            }
            else
            {
                filtroResponsable = m.IdUsuario;
                Ui.CambiarTextoFiltro(buttonResponsable, "Responsable: " + m.NombreCorto());
            }
            Pintar();
        }

        private void buttonPrioridad_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripPrioridad = new ContextMenuStrip();
            contextMenuStripPrioridad.Font = Theme.Body(13);
            string[] valores = { "", "ALTA", "MEDIA", "BAJA" };
            string[] textos = { "Todas", "Alta", "Media", "Baja" };
            for (int i = 0; i < valores.Length; i++)
            {
                ToolStripItem toolStripItemOpcion = contextMenuStripPrioridad.Items.Add(textos[i]);
                toolStripItemOpcion.Tag = valores[i];
                toolStripItemOpcion.Click += ElegirPrioridad_Click;
            }
            contextMenuStripPrioridad.Show(buttonPrioridad, new Point(0, buttonPrioridad.Height));
        }

        private void ElegirPrioridad_Click(object sender, EventArgs e)
        {
            ToolStripItem toolStripItemOpcion = (ToolStripItem)sender;
            filtroPrioridad = (string)toolStripItemOpcion.Tag;
            Ui.CambiarTextoFiltro(buttonPrioridad, "Prioridad: " + toolStripItemOpcion.Text);
            Pintar();
        }

        private void buttonFecha_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripFecha = new ContextMenuStrip();
            contextMenuStripFecha.Font = Theme.Body(13);
            string[] textos = { "Sin ordenar (críticas primero)", "Más próximas primero", "Más lejanas primero" };
            for (int i = 0; i < textos.Length; i++)
            {
                ToolStripItem toolStripItemOpcion = contextMenuStripFecha.Items.Add(textos[i]);
                toolStripItemOpcion.Tag = i;
                toolStripItemOpcion.Click += ElegirOrden_Click;
            }
            contextMenuStripFecha.Show(buttonFecha, new Point(0, buttonFecha.Height));
        }

        private void ElegirOrden_Click(object sender, EventArgs e)
        {
            ordenFecha = (int)((ToolStripItem)sender).Tag;
            if (ordenFecha == 0)
            {
                Ui.CambiarTextoFiltro(buttonFecha, "Fecha fin");
            }
            if (ordenFecha == 1)
            {
                Ui.CambiarTextoFiltro(buttonFecha, "Fecha fin ↑");
            }
            if (ordenFecha == 2)
            {
                Ui.CambiarTextoFiltro(buttonFecha, "Fecha fin ↓");
            }
            Pintar();
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas)
    // Por qué: la tarjeta del wireframe tiene esquinas redondeadas y una franja de color, que un Panel estándar no tiene
    // Tarjeta blanca redondeada con una franja de color a la izquierda
    public class PanelConFranja : RoundedPanel
    {
        private Color colorFranja;

        public PanelConFranja(Color color)
        {
            colorFranja = color;
            FillColor = Color.White;
            BackColor = Theme.Column;
            Radius = 8;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);   // primero la tarjeta blanca

            // Después la franja, recortada para que respete la esquina redondeada
            GraphicsPath forma = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            SolidBrush pincel = new SolidBrush(colorFranja);
            e.Graphics.SetClip(forma);
            e.Graphics.FillRectangle(pincel, 0, 0, 4, Height);
            e.Graphics.ResetClip();
            pincel.Dispose();
            forma.Dispose();
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas)
    // Por qué: un Panel estándar es rectangular y la cabecera de cada columna lleva un punto redondo del color del estado
    // Panel redondo de un color (el punto de la cabecera de cada columna)
    public class PanelRedondo : Panel
    {
        private Color color;

        public PanelRedondo(Color colorPunto)
        {
            color = colorPunto;
            BackColor = Theme.Column;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            SolidBrush pincel = new SolidBrush(color);
            e.Graphics.FillEllipse(pincel, 0, 0, Width - 1, Height - 1);
            pincel.Dispose();
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el botón "+ Añadir tarea" del wireframe lleva borde discontinuo, que un Button estándar no tiene
    // Botón con borde discontinuo ("+ Añadir tarea")
    public class BotonDiscontinuo : Button
    {
        public BotonDiscontinuo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Theme.Column;
            ForeColor = Theme.TextMuted;
            Font = Theme.Body(13);
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(1, 1, Width - 3, Height - 3), 8);
            Pen lapiz = new Pen(Theme.PorHacer, 1.2f);
            lapiz.DashStyle = DashStyle.Dash;
            g.DrawPath(lapiz, caja);
            lapiz.Dispose();
            caja.Dispose();
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
