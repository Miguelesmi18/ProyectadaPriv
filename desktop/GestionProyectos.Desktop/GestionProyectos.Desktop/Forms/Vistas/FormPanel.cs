using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Forms.Dialogos;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, List.Sort con un método de comparación, CultureInfo para las fechas en castellano)
    // Por qué: el panel lleva líneas dibujadas entre filas, las tareas críticas ordenadas por bloqueos y la fecha de hoy en castellano
    // D02 · Panel (inicio).
    // Arriba, 4 indicadores. Abajo a la izquierda, los proyectos en curso.
    // Abajo a la derecha, las tareas críticas (las que bloquean a otras).
    public class FormPanel : FormPantalla
    {
        private TableLayoutPanel tableLayoutPanelFilaIndicadores = new TableLayoutPanel();
        private TableLayoutPanel tableLayoutPanelFilaAbajo = new TableLayoutPanel();
        private RoundedPanel panelTarjetaProyectos = Ui.Tarjeta();
        private RoundedPanel panelTarjetaCriticas = Ui.Tarjeta();
        private ListaSuave flowLayoutPanelProyectos = new ListaSuave();
        private ListaSuave flowLayoutPanelCriticas = new ListaSuave();
        private LinkLabel linkLabelVerTodos;
        private Label labelExplicacion;

        public FormPanel()
        {
            // "Hola, Laura 👋" y la fecha de hoy: "Lunes, 5 de octubre de 2026"
            string nombre = "";
            if (Sesion.Actual != null)
            {
                nombre = Sesion.Actual.Nombre;
            }
            labelTitulo.Text = "Hola, " + nombre + " 👋";
            string hoy = DateTime.Today.ToString("dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("es-ES"));
            labelSubtitulo.Text = hoy.Substring(0, 1).ToUpper() + hoy.Substring(1);

            RoundedButton buttonNuevo = Ui.BotonPrincipal("+ Nuevo proyecto");
            buttonNuevo.Click += buttonNuevo_Click;
            AnadirAccion(buttonNuevo);
            AnadirBuscador();
            // En el Panel, al pulsar Enter en el buscador se va a Proyectos buscando ese texto
            panelBuscador.textBoxCaja.KeyDown += panelBuscador_KeyDown;

            // Fila de 4 indicadores del mismo ancho
            tableLayoutPanelFilaIndicadores.Dock = DockStyle.Top;
            tableLayoutPanelFilaIndicadores.Height = 122;
            tableLayoutPanelFilaIndicadores.ColumnCount = 4;
            for (int i = 0; i < 4; i++)
            {
                tableLayoutPanelFilaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }

            // Abajo: proyectos (64 %) y tareas críticas (36 %)
            tableLayoutPanelFilaAbajo.Dock = DockStyle.Fill;
            tableLayoutPanelFilaAbajo.ColumnCount = 2;
            tableLayoutPanelFilaAbajo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            tableLayoutPanelFilaAbajo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            tableLayoutPanelFilaAbajo.Padding = new Padding(0, 22, 0, 0);

            MontarTarjetaProyectos();
            MontarTarjetaCriticas();
            tableLayoutPanelFilaAbajo.Controls.Add(panelTarjetaProyectos, 0, 0);
            tableLayoutPanelFilaAbajo.Controls.Add(panelTarjetaCriticas, 1, 0);

            panelCuerpo.Controls.Add(tableLayoutPanelFilaAbajo);
            panelCuerpo.Controls.Add(tableLayoutPanelFilaIndicadores);
        }

        private void MontarTarjetaProyectos()
        {
            panelTarjetaProyectos.Dock = DockStyle.Fill;
            panelTarjetaProyectos.Margin = new Padding(0, 0, 8, 0);
            panelTarjetaProyectos.Controls.Add(Ui.Texto("Proyectos en curso", Theme.Heading(20), Theme.Text, 20, 22));

            linkLabelVerTodos = Ui.Enlace("Ver todos →", Theme.Primary);
            linkLabelVerTodos.LinkClicked += linkLabelVerTodos_LinkClicked;
            panelTarjetaProyectos.Controls.Add(linkLabelVerTodos);

            flowLayoutPanelProyectos.BackColor = Color.White;
            flowLayoutPanelProyectos.Location = new Point(20, 64);
            panelTarjetaProyectos.Controls.Add(flowLayoutPanelProyectos);
            panelTarjetaProyectos.Resize += panelTarjetaProyectos_Resize;
        }

        private void MontarTarjetaCriticas()
        {
            panelTarjetaCriticas.Dock = DockStyle.Fill;
            panelTarjetaCriticas.Margin = new Padding(8, 0, 0, 0);
            panelTarjetaCriticas.Controls.Add(Ui.Texto("Tareas críticas", Theme.Heading(20), Theme.Text, 20, 22));

            labelExplicacion = Ui.Parrafo("Tareas que bloquean el avance de otras. Se priorizan automáticamente.",
                                     Theme.Body(13), Theme.TextMuted, 20, 62, 300);
            panelTarjetaCriticas.Controls.Add(labelExplicacion);

            flowLayoutPanelCriticas.BackColor = Color.White;
            flowLayoutPanelCriticas.Location = new Point(20, 112);
            panelTarjetaCriticas.Controls.Add(flowLayoutPanelCriticas);
            panelTarjetaCriticas.Resize += panelTarjetaCriticas_Resize;
        }

        private void panelTarjetaProyectos_Resize(object sender, EventArgs e)
        {
            linkLabelVerTodos.Location = new Point(panelTarjetaProyectos.Width - linkLabelVerTodos.Width - 20, 28);
            flowLayoutPanelProyectos.Size = new Size(panelTarjetaProyectos.Width - 40, panelTarjetaProyectos.Height - 80);
            for (int i = 0; i < flowLayoutPanelProyectos.Controls.Count; i++)
            {
                Control controlFila = flowLayoutPanelProyectos.Controls[i];
                controlFila.Width = flowLayoutPanelProyectos.Width - 22;
            }
        }

        private void panelTarjetaCriticas_Resize(object sender, EventArgs e)
        {
            Ui.AjustarParrafo(labelExplicacion, panelTarjetaCriticas.Width - 40);
            flowLayoutPanelCriticas.Size = new Size(panelTarjetaCriticas.Width - 40, panelTarjetaCriticas.Height - 126);
            for (int i = 0; i < flowLayoutPanelCriticas.Controls.Count; i++)
            {
                Control controlFila = flowLayoutPanelCriticas.Controls[i];
                controlFila.Width = flowLayoutPanelCriticas.Width - 22;
            }
        }

        // ---------- Cargar datos ----------
        // Cada llamada solo se hace si la anterior ha ido bien
        public override async Task<bool> Cargar()
        {
            bool correcto = false;
            List<Proyecto> proyectos = await HttpClientProyectos.GetProyectosAsync();
            List<Tarea> todasLasTareas = null;
            List<Usuario> tecnicos = null;
            if (proyectos != null)
            {
                todasLasTareas = await HttpClientTareas.GetTareasAsync();
            }
            if (todasLasTareas != null)
            {
                tecnicos = await HttpClientUsuarios.GetTecnicosActivosAsync();
            }

            if (tecnicos != null)
            {
                // Proyectos en curso
                List<Proyecto> enCurso = new List<Proyecto>();
                for (int i = 0; i < proyectos.Count; i++)
                {
                    Proyecto p = proyectos[i];
                    if (p.Estado == "EN_CURSO")
                    {
                        enCurso.Add(p);
                    }
                }

                // Tareas abiertas (sin terminar) de los proyectos en curso
                List<Tarea> abiertas = new List<Tarea>();
                for (int i = 0; i < todasLasTareas.Count; i++)
                {
                    Tarea t = todasLasTareas[i];
                    if (!t.Terminada() && EstaEnLaLista(enCurso, t.IdProyecto))
                    {
                        abiertas.Add(t);
                    }
                }

                // Para saber qué tareas bloquean a otras necesitamos sus dependencias
                bool dependenciasCargadas = await HttpClientTareas.CargarDependenciasAsync(abiertas);
                if (dependenciasCargadas)
                {
                    // Horas imputadas esta semana y la anterior (de lunes a domingo).
                    // SumarHoras devuelve -1 si la API da un error.
                    int diasDesdeLunes = ((int)DateTime.Today.DayOfWeek + 6) % 7;
                    DateTime lunes = DateTime.Today.AddDays(-diasDesdeLunes);
                    decimal horasSemana = await SumarHoras(tecnicos, lunes, lunes.AddDays(6));
                    decimal horasAnterior = -1;
                    if (horasSemana >= 0)
                    {
                        horasAnterior = await SumarHoras(tecnicos, lunes.AddDays(-7), lunes.AddDays(-1));
                    }

                    if (horasAnterior >= 0)
                    {
                        PintarIndicadores(enCurso, abiertas, horasSemana, horasAnterior);
                        PintarProyectos(enCurso);
                        PintarCriticas(abiertas);
                        correcto = true;
                    }
                }
            }
            return correcto;
        }

        private bool EstaEnLaLista(List<Proyecto> lista, int idProyecto)
        {
            bool encontrado = false;
            int i = 0;
            while (i < lista.Count && !encontrado)
            {
                Proyecto x = lista[i];
                if (x.IdProyecto == idProyecto)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        // Suma las horas que han imputado todos los técnicos entre dos fechas.
        // Devuelve -1 si la API da un error (y deja de pedir las que faltan).
        private async Task<decimal> SumarHoras(List<Usuario> tecnicos, DateTime desde, DateTime hasta)
        {
            decimal total = 0;
            bool correcto = true;
            int i = 0;
            while (i < tecnicos.Count && correcto)
            {
                Usuario tecnico = tecnicos[i];
                List<RegistroHoras> registros = await HttpClientUsuarios.GetHorasUsuarioAsync(tecnico.IdUsuario, desde, hasta);
                if (registros != null)
                {
                    for (int j = 0; j < registros.Count; j++)
                    {
                        RegistroHoras r = registros[j];
                        total = total + r.Horas;
                    }
                }
                else
                {
                    correcto = false;
                }
                i++;
            }
            if (!correcto)
            {
                total = -1;
            }
            return total;
        }

        // ---------- Indicadores ----------
        private void PintarIndicadores(List<Proyecto> enCurso, List<Tarea> abiertas, decimal horasSemana, decimal horasAnterior)
        {
            // Cuántos proyectos terminan este mes
            int terminanEsteMes = 0;
            for (int i = 0; i < enCurso.Count; i++)
            {
                Proyecto p = enCurso[i];
                if (p.FechaFin != null && p.FechaFin.Value.Month == DateTime.Today.Month && p.FechaFin.Value.Year == DateTime.Today.Year)
                {
                    terminanEsteMes++;
                }
            }

            int bloqueadas = 0;
            for (int i = 0; i < abiertas.Count; i++)
            {
                Tarea t = abiertas[i];
                if (t.Bloqueada)
                {
                    bloqueadas++;
                }
            }

            // "+12 % vs semana anterior"
            string comparacion = "sin horas la semana anterior";
            if (horasAnterior > 0)
            {
                decimal porcentaje = (horasSemana - horasAnterior) / horasAnterior * 100;
                comparacion = porcentaje.ToString("+0;-0;0") + " % vs semana anterior";
            }

            string textoMes = terminanEsteMes + " terminan este mes";
            if (terminanEsteMes == 1)
            {
                textoMes = "1 termina este mes";
            }

            string textoAbiertas = "en los " + enCurso.Count + " proyectos activos";
            if (enCurso.Count == 1)
            {
                textoAbiertas = "en el proyecto activo";
            }

            Color colorBloqueadas = Theme.Text;
            string textoBloqueadas = "Todo en marcha";
            if (bloqueadas > 0)
            {
                colorBloqueadas = Theme.ErrorText;
                textoBloqueadas = "Requieren atención";
            }

            tableLayoutPanelFilaIndicadores.Controls.Clear();
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Proyectos activos", enCurso.Count.ToString(), textoMes, Theme.Text, 0), 0, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Tareas abiertas", abiertas.Count.ToString(), textoAbiertas, Theme.Text, 1), 1, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Horas esta semana", Formato.Horas(horasSemana), comparacion, Theme.Text, 2), 2, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Tareas bloqueadas", bloqueadas.ToString(), textoBloqueadas, colorBloqueadas, 3), 3, 0);
        }

        // Una tarjeta de indicador: título pequeño, número grande y texto gris
        public static Control Indicador(string titulo, string valor, string detalle, Color colorValor, int columna)
        {
            RoundedPanel panelTarjeta = Ui.Tarjeta();
            panelTarjeta.Dock = DockStyle.Fill;
            int izquierda = 8;
            int derecha = 8;
            if (columna == 0)
            {
                izquierda = 0;
            }
            if (columna == 3)
            {
                derecha = 0;
            }
            panelTarjeta.Margin = new Padding(izquierda, 0, derecha, 0);

            panelTarjeta.Controls.Add(Ui.Texto(titulo, Theme.Body(13), Theme.TextMuted, 20, 20));
            panelTarjeta.Controls.Add(Ui.Texto(valor, Theme.Heading(32), colorValor, 18, 40));
            panelTarjeta.Controls.Add(Ui.Texto(detalle, Theme.Body(12), Theme.TextMuted, 20, 88));
            return panelTarjeta;
        }

        // ---------- Proyectos en curso ----------
        private void PintarProyectos(List<Proyecto> enCurso)
        {
            flowLayoutPanelProyectos.Controls.Clear();
            for (int i = 0; i < enCurso.Count; i++)
            {
                Proyecto p = enCurso[i];
                flowLayoutPanelProyectos.Controls.Add(FilaProyecto(p));
            }

            if (enCurso.Count == 0)
            {
                flowLayoutPanelProyectos.Controls.Add(Ui.Texto("No hay proyectos en curso.", Theme.Body(13), Theme.TextMuted, 0, 0));
            }
        }

        // Una fila: nombre, descripción · miembros, barra de progreso, % y fecha de fin
        private Control FilaProyecto(Proyecto p)
        {
            Panel panelFila = new Panel();
            panelFila.Size = new Size(flowLayoutPanelProyectos.Width - 22, 66);
            panelFila.BackColor = Color.White;
            panelFila.Margin = new Padding(0);
            panelFila.Cursor = Cursors.Hand;
            panelFila.Tag = p;   // guardamos el proyecto para saber cuál abrir al hacer clic
            panelFila.Paint += panelFilaProyecto_Paint;

            string descripcion = "";
            if (p.Descripcion != null)
            {
                descripcion = Formato.Cortar(p.Descripcion, 45) + " · ";
            }

            Label labelNombre = Ui.Texto(p.Nombre, Theme.BodyBold(14), Theme.Text, 0, 14);
            Label labelDetalle = Ui.Texto(descripcion + p.Miembros.Count + " miembros", Theme.Body(12), Theme.TextMuted, 0, 36);

            BarraProgreso controlBarra = new BarraProgreso();
            controlBarra.Valor = p.Progreso;
            controlBarra.Width = 160;
            controlBarra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            controlBarra.Location = new Point(panelFila.Width - 330, 29);

            Label labelPorcentaje = Ui.Texto(p.Progreso + " %", Theme.BodyBold(13), Theme.Text, panelFila.Width - 158, 24);
            labelPorcentaje.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label labelFin = Ui.Texto("Fin " + Formato.Fecha(p.FechaFin), Theme.Body(13), Theme.TextMuted, panelFila.Width - 110, 24);
            labelFin.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            panelFila.Controls.Add(labelNombre);
            panelFila.Controls.Add(labelDetalle);
            panelFila.Controls.Add(controlBarra);
            panelFila.Controls.Add(labelPorcentaje);
            panelFila.Controls.Add(labelFin);

            // Clic en la fila (o en cualquier texto de dentro) → tablero del proyecto
            panelFila.Click += panelFilaProyecto_Click;
            for (int i = 0; i < panelFila.Controls.Count; i++)
            {
                Control controlHijo = panelFila.Controls[i];
                controlHijo.Tag = p;
                controlHijo.Cursor = Cursors.Hand;
                controlHijo.Click += panelFilaProyecto_Click;
            }
            return panelFila;
        }

        // Línea gris encima de cada fila
        private void panelFilaProyecto_Paint(object sender, PaintEventArgs e)
        {
            Panel panelFila = (Panel)sender;
            Pen lapiz = new Pen(Theme.Border);
            e.Graphics.DrawLine(lapiz, 0, 0, panelFila.Width, 0);
            lapiz.Dispose();
        }

        private void panelFilaProyecto_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            Proyecto p = (Proyecto)control.Tag;
            FormPrincipal.Actual.AbrirProyecto(p.IdProyecto, 0);
        }

        // ---------- Tareas críticas ----------
        private void PintarCriticas(List<Tarea> abiertas)
        {
            // Nos quedamos con las que bloquean a alguna otra tarea
            List<Tarea> criticas = new List<Tarea>();
            for (int i = 0; i < abiertas.Count; i++)
            {
                Tarea t = abiertas[i];
                if (t.BloqueaA > 0)
                {
                    criticas.Add(t);
                }
            }

            // Ordenamos: primero las que bloquean a más tareas
            criticas.Sort(CompararPorBloqueos);

            flowLayoutPanelCriticas.Controls.Clear();
            for (int i = 0; i < criticas.Count && i < 6; i++)
            {
                flowLayoutPanelCriticas.Controls.Add(FilaCritica(criticas[i]));
            }

            if (criticas.Count == 0)
            {
                flowLayoutPanelCriticas.Controls.Add(Ui.Texto("Ninguna tarea bloquea a otras.", Theme.Body(13), Theme.TextMuted, 0, 0));
            }
        }

        // Para ordenar la lista: la que bloquea a más tareas va antes
        private int CompararPorBloqueos(Tarea a, Tarea b)
        {
            return b.BloqueaA.CompareTo(a.BloqueaA);
        }

        // Caja gris con el título, la píldora del estado y "⚠ Bloquea 3 tareas"
        private Control FilaCritica(Tarea t)
        {
            RoundedPanel panelCaja = new RoundedPanel();
            panelCaja.FillColor = Theme.InputFill;
            panelCaja.BackColor = Color.White;
            panelCaja.Radius = 10;
            panelCaja.Size = new Size(flowLayoutPanelCriticas.Width - 22, 76);
            panelCaja.Margin = new Padding(0, 0, 0, 14);
            panelCaja.Cursor = Cursors.Hand;
            panelCaja.Tag = t;

            Label labelTitulo = Ui.Texto(Formato.Cortar(t.Titulo, 40), Theme.BodyBold(14), Theme.Text, 14, 12);
            Pildora controlEstado = new Pildora(t.Columna());
            controlEstado.Location = new Point(14, 40);
            string textoBloquea = "⚠ Bloquea " + Formato.Tareas(t.BloqueaA);
            if (t.BloqueaA == 1)
            {
                textoBloquea = "⚠ Bloquea 1 tarea";
            }
            Label labelBloquea = Ui.Texto(textoBloquea, Theme.BodyBold(12), Theme.ErrorText, controlEstado.Right + 8, 44);

            panelCaja.Controls.Add(labelTitulo);
            panelCaja.Controls.Add(controlEstado);
            panelCaja.Controls.Add(labelBloquea);

            panelCaja.Click += panelFilaCritica_Click;
            for (int i = 0; i < panelCaja.Controls.Count; i++)
            {
                Control controlHijo = panelCaja.Controls[i];
                controlHijo.Tag = t;
                controlHijo.Cursor = Cursors.Hand;
                controlHijo.Click += panelFilaCritica_Click;
            }
            return panelCaja;
        }

        private void panelFilaCritica_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            Tarea t = (Tarea)control.Tag;
            FormPrincipal.Actual.AbrirProyecto(t.IdProyecto, 0);
        }

        // ---------- Botones ----------
        private void linkLabelVerTodos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormPrincipal.Actual.IrProyectos();
        }

        private void panelBuscador_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                FormPrincipal.Actual.IrProyectosBuscando(panelBuscador.Valor.Trim());
            }
        }

        private async void buttonNuevo_Click(object sender, EventArgs e)
        {
            FormProyecto dialogo = new FormProyecto(null);
            if (FormPrincipal.Actual.AbrirDialogo(dialogo) == DialogResult.OK)
            {
                FormPrincipal.Actual.Avisar("Proyecto creado", dialogo.NombreGuardado);
                await CargarConAvisos();
            }
        }
    }
}
