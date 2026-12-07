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
    // (SaveFileDialog, Path y File.WriteAllText para exportar el informe CSV)
    // Por qué: el enunciado PROJ_01 pide exportar un informe CSV, y hay que preguntar dónde guardarlo y escribir el archivo
    // D09 · Estadísticas del proyecto.
    // Horas por persona y por tarea, desviaciones, presupuesto (horas estimadas × coste/hora)
    // y coste real (horas imputadas × coste/hora). Se puede exportar a CSV.
    // Es un formulario sin borde que FormDetalleProyecto mete en su panel (TopLevel = false).
    public class FormEstadisticas : Form
    {
        public bool Cargadas = false;

        // Filtros
        private BotonBlanco buttonPeriodo;
        private BotonBlanco buttonCoste;
        private int periodo = 0;          // 0 = todo el proyecto, 1 = este mes, 2 = últimos 7 días
        private bool conCostes = true;

        // Partes de la pantalla
        private TableLayoutPanel tableLayoutPanelFilaIndicadores = new TableLayoutPanel();
        private GraficoPersonas controlGrafico = new GraficoPersonas();
        private GraficoEstados controlEstadosTareas = new GraficoEstados();
        private DataGridView dataGridViewHoras = new DataGridView();
        private RoundedPanel panelTarjetaTabla = Ui.Tarjeta();

        // Datos
        private Proyecto proyecto;
        private List<Tarea> tareas = new List<Tarea>();
        private ResumenProyecto resumen;
        private List<RegistroHoras> registros = new List<RegistroHoras>();   // todas las horas imputadas
        private List<FilaTarea> filasTabla = new List<FilaTarea>();
        private string textoBuscado = "";

        public FormEstadisticas()
        {
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: las pestañas Tablero, Cronograma y Estadísticas cambian dentro de la misma pantalla del proyecto, como en el wireframe
            // Formulario metido dentro de un panel, como las pantallas del proyecto de clase
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Theme.Background;

            // ---- Filtros ----
            FlowLayoutPanel flowLayoutPanelFilaFiltros = new FlowLayoutPanel();
            flowLayoutPanelFilaFiltros.Dock = DockStyle.Top;
            flowLayoutPanelFilaFiltros.Height = 56;
            flowLayoutPanelFilaFiltros.BackColor = Theme.Background;
            buttonPeriodo = Ui.BotonFiltro("Periodo: Todo el proyecto");
            buttonPeriodo.Margin = new Padding(0, 0, 10, 0);
            buttonPeriodo.Click += buttonPeriodo_Click;
            buttonCoste = Ui.BotonFiltro("Coste: coste/hora de cada persona");
            buttonCoste.Margin = new Padding(0, 0, 10, 0);
            buttonCoste.Click += buttonCoste_Click;
            flowLayoutPanelFilaFiltros.Controls.Add(buttonPeriodo);
            flowLayoutPanelFilaFiltros.Controls.Add(buttonCoste);

            // ---- 4 indicadores ----
            tableLayoutPanelFilaIndicadores.Dock = DockStyle.Top;
            tableLayoutPanelFilaIndicadores.Height = 106;
            tableLayoutPanelFilaIndicadores.ColumnCount = 4;
            for (int i = 0; i < 4; i++)
            {
                tableLayoutPanelFilaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }

            // ---- Gráficos ----
            TableLayoutPanel tableLayoutPanelFilaGraficos = new TableLayoutPanel();
            tableLayoutPanelFilaGraficos.Dock = DockStyle.Top;
            tableLayoutPanelFilaGraficos.Height = 266;
            tableLayoutPanelFilaGraficos.ColumnCount = 2;
            tableLayoutPanelFilaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            tableLayoutPanelFilaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            tableLayoutPanelFilaGraficos.Padding = new Padding(0, 20, 0, 0);
            tableLayoutPanelFilaGraficos.Controls.Add(Envolver("Horas por persona", controlGrafico, new Padding(0, 0, 8, 0)), 0, 0);
            tableLayoutPanelFilaGraficos.Controls.Add(Envolver("Tareas por estado", controlEstadosTareas, new Padding(8, 0, 0, 0)), 1, 0);

            // ---- Tabla ----
            ConfigurarTabla();
            panelTarjetaTabla.Padding = new Padding(1);
            panelTarjetaTabla.Controls.Add(dataGridViewHoras);
            Panel panelHueco = new Panel();
            panelHueco.Dock = DockStyle.Fill;
            panelHueco.Padding = new Padding(0, 20, 0, 0);
            panelTarjetaTabla.Dock = DockStyle.Top;
            panelHueco.Controls.Add(panelTarjetaTabla);

            Controls.Add(panelHueco);
            Controls.Add(tableLayoutPanelFilaGraficos);
            Controls.Add(tableLayoutPanelFilaIndicadores);
            Controls.Add(flowLayoutPanelFilaFiltros);
        }

        // Pone un control dentro de una tarjeta blanca con título
        private Control Envolver(string titulo, Control controlDentro, Padding margen)
        {
            RoundedPanel panelTarjeta = Ui.Tarjeta();
            panelTarjeta.Dock = DockStyle.Fill;
            panelTarjeta.Margin = margen;
            panelTarjeta.Padding = new Padding(20, 54, 20, 16);
            panelTarjeta.Controls.Add(Ui.Texto(titulo, Theme.Heading(18), Theme.Text, 20, 20));
            controlDentro.Dock = DockStyle.Fill;
            panelTarjeta.Controls.Add(controlDentro);
            return panelTarjeta;
        }

        private void ConfigurarTabla()
        {
            dataGridViewHoras.Dock = DockStyle.Fill;
            dataGridViewHoras.BackgroundColor = Color.White;
            dataGridViewHoras.BorderStyle = BorderStyle.None;
            dataGridViewHoras.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewHoras.GridColor = Theme.Border;
            dataGridViewHoras.RowHeadersVisible = false;
            dataGridViewHoras.AllowUserToAddRows = false;
            dataGridViewHoras.AllowUserToResizeRows = false;
            dataGridViewHoras.ReadOnly = true;
            dataGridViewHoras.ScrollBars = ScrollBars.Vertical;
            dataGridViewHoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewHoras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewHoras.RowTemplate.Height = 40;
            dataGridViewHoras.EnableHeadersVisualStyles = false;
            dataGridViewHoras.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewHoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewHoras.ColumnHeadersHeight = 38;
            dataGridViewHoras.ColumnHeadersDefaultCellStyle.BackColor = Theme.InputFill;
            dataGridViewHoras.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.InputFill;
            dataGridViewHoras.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dataGridViewHoras.ColumnHeadersDefaultCellStyle.Font = Theme.BodyBold(12);
            dataGridViewHoras.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 0, 0);
            dataGridViewHoras.DefaultCellStyle.Font = Theme.Body(14);
            dataGridViewHoras.DefaultCellStyle.Padding = new Padding(14, 0, 0, 0);
            dataGridViewHoras.DefaultCellStyle.SelectionBackColor = Theme.InputFill;
            dataGridViewHoras.DefaultCellStyle.SelectionForeColor = Theme.Text;

            // Columnas enlazadas a las propiedades de FilaTarea con DataPropertyName,
            // como en el vídeo "M06 P2 07 DataGridView"
            dataGridViewHoras.AutoGenerateColumns = false;
            string[] titulos = { "TAREA", "RESPONSABLE", "ESTIMADAS", "REALES", "DESVIACIÓN", "COSTE REAL" };
            string[] propiedades = { "Tarea", "Responsables", "EstimadasTexto", "RealesTexto", "Desviacion", "CosteTexto" };
            int[] pesos = { 40, 14, 11, 10, 11, 11 };
            for (int i = 0; i < titulos.Length; i++)
            {
                DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
                dataGridViewTextBoxColumn.HeaderText = titulos[i];
                dataGridViewTextBoxColumn.DataPropertyName = propiedades[i];
                dataGridViewTextBoxColumn.FillWeight = pesos[i];
                dataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewHoras.Columns.Add(dataGridViewTextBoxColumn);
            }

            // La desviación positiva (más horas de las previstas) sale en rojo
            dataGridViewHoras.CellFormatting += dataGridViewHoras_CellFormatting;
        }

        private void dataGridViewHoras_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.Value != null && e.Value.ToString().StartsWith("+"))
            {
                e.CellStyle.ForeColor = Theme.ErrorText;
            }
        }

        // ---------- Cargar datos ----------
        // Devuelve false si la API da un error (el motivo queda en HttpClientApi.UltimoError)
        public async Task<bool> Cargar(Proyecto p, List<Tarea> tareasProyecto)
        {
            proyecto = p;
            tareas = tareasProyecto;
            bool correcto = false;
            ResumenProyecto leido = await HttpClientProyectos.GetResumenAsync(p.IdProyecto);
            if (leido != null)
            {
                resumen = leido;
                correcto = true;

                // Todas las horas imputadas, tarea por tarea (para poder filtrar por periodo).
                // Si una petición falla, no se piden las que faltan.
                registros.Clear();
                int i = 0;
                while (i < tareas.Count && correcto)
                {
                    Tarea t = tareas[i];
                    List<RegistroHoras> deLaTarea = await HttpClientTareas.GetHorasTareaAsync(t.IdTarea);
                    if (deLaTarea != null)
                    {
                        registros.AddRange(deLaTarea);
                    }
                    else
                    {
                        correcto = false;
                    }
                    i++;
                }
            }

            if (correcto)
            {
                Cargadas = true;
                Calcular();
            }
            return correcto;
        }

        // ¿Este registro de horas entra en el periodo elegido?
        private bool EnElPeriodo(RegistroHoras r)
        {
            if (periodo == 1)
            {
                return r.Fecha.Year == DateTime.Today.Year && r.Fecha.Month == DateTime.Today.Month;
            }
            if (periodo == 2)
            {
                return r.Fecha >= DateTime.Today.AddDays(-6);
            }
            return true;
        }

        // Coste por hora de una persona: lo buscamos en la lista del resumen
        private decimal CosteDe(int idUsuario)
        {
            decimal coste = 0;
            bool encontrado = false;
            int i = 0;
            while (i < resumen.PorPersona.Count && !encontrado)
            {
                ResumenPersona persona = resumen.PorPersona[i];
                if (persona.IdUsuario == idUsuario && persona.CosteHora != null)
                {
                    coste = persona.CosteHora.Value;
                    encontrado = true;
                }
                i++;
            }
            return coste;
        }

        // Calcula todo y rellena la pantalla
        private void Calcular()
        {
            if (resumen != null)
            {
                // ---- Horas reales (del periodo) y coste real ----
                decimal horasReales = 0;
                decimal costeReal = 0;
                for (int i = 0; i < registros.Count; i++)
                {
                    RegistroHoras r = registros[i];
                    if (EnElPeriodo(r))
                    {
                        horasReales = horasReales + r.Horas;
                        costeReal = costeReal + r.Horas * CosteDe(r.IdUsuario);
                    }
                }

                // ---- Presupuesto: horas estimadas × coste/hora ----
                decimal presupuesto = 0;
                for (int i = 0; i < tareas.Count; i++)
                {
                    Tarea t = tareas[i];
                    for (int j = 0; j < t.Responsables.Count; j++)
                    {
                        Responsable resp = t.Responsables[j];
                        presupuesto = presupuesto + resp.HorasEstimadas * CosteDe(resp.IdUsuario);
                    }
                }

                PintarIndicadores(horasReales, presupuesto, costeReal);
                PintarGraficos();
                CalcularTabla();
                Filtrar(textoBuscado);
            }
        }

        private void PintarIndicadores(decimal horasReales, decimal presupuesto, decimal costeReal)
        {
            int porcentaje = 0;
            if (resumen.TotalTareas > 0)
            {
                porcentaje = resumen.TareasHechas * 100 / resumen.TotalTareas;
            }

            string textoPresupuesto = Formato.Euros(presupuesto);
            string textoCoste = Formato.Euros(costeReal);
            if (!conCostes)
            {
                textoPresupuesto = "—";
                textoCoste = "—";
            }

            tableLayoutPanelFilaIndicadores.Controls.Clear();
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Horas registradas", Formato.Horas(horasReales),
                "de " + Formato.Horas(resumen.HorasEstimadas) + " estimadas", 0), 0, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Presupuesto", textoPresupuesto,
                Formato.Horas(resumen.HorasEstimadas) + " estimadas × coste/hora", 1), 1, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Coste real", textoCoste,
                Formato.Horas(horasReales) + " imputadas × coste/hora", 2), 2, 0);
            tableLayoutPanelFilaIndicadores.Controls.Add(Indicador("Tareas completadas", resumen.TareasHechas + " / " + resumen.TotalTareas,
                porcentaje + " % del total", 3), 3, 0);
        }

        // Tarjeta de indicador (algo más baja que la del Panel)
        private Control Indicador(string titulo, string valor, string detalle, int columna)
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
            panelTarjeta.Controls.Add(Ui.Texto(titulo, Theme.Body(13), Theme.TextMuted, 18, 16));
            panelTarjeta.Controls.Add(Ui.Texto(valor, Theme.Heading(28), Theme.Text, 16, 36));
            panelTarjeta.Controls.Add(Ui.Texto(detalle, Theme.Body(12), Theme.TextMuted, 18, 78));
            return panelTarjeta;
        }

        private void PintarGraficos()
        {
            // Horas por persona: estimadas (del resumen) y reales (del periodo)
            List<HorasPersona> personas = new List<HorasPersona>();
            for (int i = 0; i < resumen.PorPersona.Count; i++)
            {
                ResumenPersona rp = resumen.PorPersona[i];
                HorasPersona hp = new HorasPersona();
                hp.Nombre = rp.Nombre;
                hp.Estimadas = rp.HorasEstimadas;
                hp.Reales = 0;
                for (int j = 0; j < registros.Count; j++)
                {
                    RegistroHoras r = registros[j];
                    if (r.IdUsuario == rp.IdUsuario && EnElPeriodo(r))
                    {
                        hp.Reales = hp.Reales + r.Horas;
                    }
                }
                personas.Add(hp);
            }
            controlGrafico.Poner(personas);

            controlEstadosTareas.Poner(resumen.PorTarea);
        }

        // Calcula las filas de la tabla de tareas
        private void CalcularTabla()
        {
            filasTabla.Clear();
            for (int i = 0; i < resumen.PorTarea.Count; i++)
            {
                ResumenTarea rt = resumen.PorTarea[i];
                FilaTarea fila = new FilaTarea();
                fila.Tarea = rt.Titulo;
                fila.Estimadas = rt.HorasEstimadas;

                // Responsables (iniciales): "BD, SG"
                fila.Responsables = "";
                Tarea t = HttpClientTareas.BuscarTarea(tareas, rt.IdTarea);
                if (t != null)
                {
                    for (int j = 0; j < t.Responsables.Count; j++)
                    {
                        Responsable r = t.Responsables[j];
                        if (fila.Responsables != "")
                        {
                            fila.Responsables = fila.Responsables + ", ";
                        }
                        fila.Responsables = fila.Responsables + r.Iniciales();
                    }
                }

                // Horas reales y coste de esta tarea en el periodo
                fila.Reales = 0;
                fila.Coste = 0;
                for (int j = 0; j < registros.Count; j++)
                {
                    RegistroHoras r = registros[j];
                    if (r.IdTarea == rt.IdTarea && EnElPeriodo(r))
                    {
                        fila.Reales = fila.Reales + r.Horas;
                        fila.Coste = fila.Coste + r.Horas * CosteDe(r.IdUsuario);
                    }
                }

                fila.Desviacion = CalcularDesviacion(rt.Estado, fila.Estimadas, fila.Reales);
                filasTabla.Add(fila);
            }
        }

        // "+20 %" si se ha pasado, "En curso" si no ha terminado y aún no se ha pasado...
        private string CalcularDesviacion(string estado, decimal estimadas, decimal reales)
        {
            if (estado != "HECHO" && reales <= estimadas)
            {
                if (reales > 0)
                {
                    return "En curso";
                }
                return "—";
            }
            if (estimadas == 0)
            {
                return "Sin estimar";
            }

            decimal porcentaje = (reales - estimadas) / estimadas * 100;
            return porcentaje.ToString("+0;-0;0") + " %";
        }

        // Enseña en la tabla solo las tareas que contienen el texto buscado
        public void Filtrar(string buscado)
        {
            textoBuscado = buscado;
            List<FilaTarea> visibles = new List<FilaTarea>();
            for (int i = 0; i < filasTabla.Count; i++)
            {
                FilaTarea f = filasTabla[i];
                if (buscado == "" || f.Tarea.ToLower().Contains(buscado))
                {
                    f.EstimadasTexto = Formato.Horas(f.Estimadas);
                    f.RealesTexto = Formato.Horas(f.Reales);
                    f.CosteTexto = Formato.Euros(f.Coste);
                    if (!conCostes)
                    {
                        f.CosteTexto = "—";
                    }
                    visibles.Add(f);
                }
            }

            // Se enlaza la lista entera a la tabla
            dataGridViewHoras.DataSource = null;
            dataGridViewHoras.DataSource = visibles;
            dataGridViewHoras.ClearSelection();

            // La tarjeta mide lo que ocupan las filas (como mucho, lo que quepa)
            int alto = dataGridViewHoras.ColumnHeadersHeight + dataGridViewHoras.Rows.Count * dataGridViewHoras.RowTemplate.Height + 4;
            if (Parent != null && alto > 400)
            {
                alto = 400;
            }
            panelTarjetaTabla.Height = alto;
        }

        // ---------- Filtros ----------
        private void buttonPeriodo_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripPeriodo = new ContextMenuStrip();
            contextMenuStripPeriodo.Font = Theme.Body(13);
            string[] textos = { "Todo el proyecto", "Este mes", "Últimos 7 días" };
            for (int i = 0; i < textos.Length; i++)
            {
                ToolStripItem toolStripItemOpcion = contextMenuStripPeriodo.Items.Add(textos[i]);
                toolStripItemOpcion.Tag = i;
                toolStripItemOpcion.Click += ElegirPeriodo_Click;
            }
            contextMenuStripPeriodo.Show(buttonPeriodo, new Point(0, buttonPeriodo.Height));
        }

        private void ElegirPeriodo_Click(object sender, EventArgs e)
        {
            ToolStripItem toolStripItemOpcion = (ToolStripItem)sender;
            periodo = (int)toolStripItemOpcion.Tag;
            Ui.CambiarTextoFiltro(buttonPeriodo, "Periodo: " + toolStripItemOpcion.Text);
            Calcular();
        }

        private void buttonCoste_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripCoste = new ContextMenuStrip();
            contextMenuStripCoste.Font = Theme.Body(13);
            ToolStripItem toolStripItemConCoste = contextMenuStripCoste.Items.Add("coste/hora de cada persona");
            toolStripItemConCoste.Tag = true;
            toolStripItemConCoste.Click += ElegirCoste_Click;
            ToolStripItem toolStripItemSinCoste = contextMenuStripCoste.Items.Add("sin costes (solo horas)");
            toolStripItemSinCoste.Tag = false;
            toolStripItemSinCoste.Click += ElegirCoste_Click;
            contextMenuStripCoste.Show(buttonCoste, new Point(0, buttonCoste.Height));
        }

        private void ElegirCoste_Click(object sender, EventArgs e)
        {
            ToolStripItem toolStripItemOpcion = (ToolStripItem)sender;
            conCostes = (bool)toolStripItemOpcion.Tag;
            Ui.CambiarTextoFiltro(buttonCoste, "Coste: " + toolStripItemOpcion.Text);
            Calcular();
        }

        // ---------- Exportar ----------

        // Nombre del archivo: "PROJ_01_informe"
        private string NombreArchivo()
        {
            string nombre = proyecto.Nombre;
            int punto = nombre.IndexOf(" · ");
            if (punto > 0)
            {
                nombre = nombre.Substring(0, punto);   // "PROJ_01 · Gestión…" → "PROJ_01"
            }
            char[] caracteres = Path.GetInvalidFileNameChars();
            for (int i = 0; i < caracteres.Length; i++)
            {
                char c = caracteres[i];
                nombre = nombre.Replace(c, '_');
            }
            return nombre.Replace(' ', '_') + "_informe";
        }

        private string CarpetaDescargas()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        }

        // Pregunta dónde guardar (por defecto en Descargas). Devuelve "" si se cancela.
        private string PreguntarRuta(string extension, string filtro)
        {
            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.FileName = NombreArchivo() + extension;
            dialogo.Filter = filtro;
            dialogo.InitialDirectory = CarpetaDescargas();
            if (dialogo.ShowDialog(Ui.VentanaDe(this)) != DialogResult.OK)
            {
                return "";
            }
            return dialogo.FileName;
        }

        // CSV separado por ";" para que Excel en castellano lo abra bien
        public void ExportarCsv()
        {
            if (resumen != null)
            {
                string ruta = PreguntarRuta(".csv", "CSV (*.csv)|*.csv");
                if (ruta != "")
                {
                    // Vamos juntando el texto línea a línea. "\r\n" es un salto de línea en Windows.
                    string texto = "";
                    texto = texto + "Proyecto;" + proyecto.Nombre + "\r\n";
                    texto = texto + "Fechas;" + proyecto.Fechas() + "\r\n";
                    texto = texto + "\r\n";
                    texto = texto + "Tarea;Responsable;Estimadas;Reales;Desviación;Coste real\r\n";
                    for (int i = 0; i < filasTabla.Count; i++)
                    {
                        FilaTarea f = filasTabla[i];
                        texto = texto + f.Tarea.Replace(";", ",") + ";" + f.Responsables + ";" + f.Estimadas + ";"
                                + f.Reales + ";" + f.Desviacion + ";" + f.Coste + "\r\n";
                    }

                    // UTF-8 con BOM para que Excel respete las tildes
                    File.WriteAllText(ruta, texto, new UTF8Encoding(true));
                    AvisarExportado(ruta);
                }
            }
        }

        // Aviso negro: "✓ Informe exportado — PROJ_01_informe · guardado en Descargas"
        private void AvisarExportado(string ruta)
        {
            string carpeta = Path.GetFileName(Path.GetDirectoryName(ruta));
            if (carpeta == "Downloads")
            {
                carpeta = "Descargas";
            }
            FormPrincipal.Actual.Avisar("Informe exportado", Path.GetFileNameWithoutExtension(ruta) + " · guardado en " + carpeta);
        }

    }
}
