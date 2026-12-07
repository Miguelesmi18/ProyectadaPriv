using System;
using System.Net;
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
    // (CultureInfo.InvariantCulture con decimal.TryParse para leer las horas)
    // Por qué: leer las horas con punto decimal aunque Windows esté en castellano (la coma se cambia antes por punto)
    // D07 · Crear o editar tarea.
    // La misma pantalla sirve para crear (POST /api/tareas) y para editar (PUT /api/tareas/{id}).
    // Solo se llega desde un proyecto: el proyecto ya viene elegido.
    //   - Izquierda: datos de la tarea, estado y la subtarea (una o ninguna)
    //   - Derecha arriba: responsables con sus horas estimadas
    //   - Derecha abajo: dependencias (tareas que tienen que terminar antes)
    // «Bloqueada» no se elige: la calcula la API.
    public class FormDetalleTarea : FormPantalla
    {
        private static string[] estados = { "POR_HACER", "EN_PROGRESO", "EN_REVISION", "HECHO" };

        private Proyecto proyecto;
        private int idTarea;               // 0 si es una tarea nueva
        private int pestanaVolver;         // pestaña del proyecto a la que se vuelve al terminar
        private Tarea original;            // la tarea tal como está guardada (null si es nueva)
        private List<Tarea> tareasProyecto = new List<Tarea>();

        // ---- Controles de la izquierda ----
        private RoundedPanel panelTarjetaDatos = Ui.Tarjeta();
        private CampoTexto panelTitulo = new CampoTexto();
        private CampoMultilinea panelDescripcion = new CampoMultilinea();
        private DateTimePicker dateTimePickerInicio = new DateTimePicker();
        private DateTimePicker dateTimePickerFin = new DateTimePicker();
        private RoundedPanel panelCajaPrioridad = new RoundedPanel();
        private Label labelPrioridad;
        private Label labelFinTitulo;
        private Label labelPrioridadTitulo;
        private Label labelEstado;
        private FlowLayoutPanel flowLayoutPanelFilaEstados = new FlowLayoutPanel();
        private Label labelBloqueada;
        private Panel panelSeparador;
        private Label labelSubtareaTitulo;
        private Label labelSubtareaContador;
        private Panel panelZonaSubtarea = new Panel();

        // ---- Zona de peligro (solo al editar) → D15 · Eliminar tarea ----
        private RoundedPanel panelZonaPeligro = new RoundedPanel();
        private Label labelPeligroTexto;
        private BotonPeligro buttonEliminar;

        // ---- Controles de la derecha ----
        private RoundedPanel panelTarjetaResponsables = Ui.Tarjeta();
        private ListaSuave flowLayoutPanelResponsables = new ListaSuave();
        private Label labelTotal;
        private RoundedPanel panelTarjetaDependencias = Ui.Tarjeta();
        private ListaSuave flowLayoutPanelDependencias = new ListaSuave();

        // ---- Lo que hay ahora en la pantalla ----
        private string estado = "POR_HACER";
        private string prioridad = "MEDIA";

        private List<FilaResponsable> responsables = new List<FilaResponsable>();
        private List<Dependencia> dependencias = new List<Dependencia>();
        private string subtareaTitulo = null;     // null = sin subtarea
        private bool subtareaCompletada = false;
        private CheckBox checkBoxSubtarea;

        public FormDetalleTarea(Proyecto p, int id, int pestana)
        {
            proyecto = p;
            idTarea = id;
            pestanaVolver = pestana;

            if (idTarea == 0)
            {
                labelTitulo.Text = "Nueva tarea";
            }
            else
            {
                labelTitulo.Text = "Editar tarea";
            }
            labelSubtitulo.Text = "Proyectos › " + p.Nombre + " › Tarea";

            RoundedButton buttonGuardar = Ui.BotonPrincipal("Guardar tarea");
            buttonGuardar.Click += buttonGuardar_Click;
            BotonBlanco buttonCancelar = Ui.BotonSecundario("Cancelar");
            buttonCancelar.Click += buttonCancelar_Click;
            AnadirAccion(buttonGuardar);
            AnadirAccion(buttonCancelar);

            MontarDatos();
            MontarResponsables();
            MontarDependencias();

            panelCuerpo.Controls.Add(panelTarjetaDatos);
            panelCuerpo.Controls.Add(panelTarjetaResponsables);
            panelCuerpo.Controls.Add(panelTarjetaDependencias);
            panelCuerpo.Resize += panelCuerpo_Resize;
        }

        // Izquierda: 62 % del ancho. Derecha: el resto, con dos tarjetas una encima de otra.
        private void panelCuerpo_Resize(object sender, EventArgs e)
        {
            int anchoIzquierda = (int)(panelCuerpo.Width * 0.62);
            panelTarjetaDatos.SetBounds(0, 0, anchoIzquierda, panelCuerpo.Height);

            int xDerecha = anchoIzquierda + 16;
            int anchoDerecha = panelCuerpo.Width - xDerecha;
            int altoResponsables = (panelCuerpo.Height - 16) / 2 - 20;
            panelTarjetaResponsables.SetBounds(xDerecha, 0, anchoDerecha, altoResponsables);
            panelTarjetaDependencias.SetBounds(xDerecha, altoResponsables + 16, anchoDerecha, panelCuerpo.Height - altoResponsables - 16);
        }

        // =====================================================================
        //  Tarjeta "Datos de la tarea"
        // =====================================================================
        private void MontarDatos()
        {
            panelTarjetaDatos.Controls.Add(Ui.Texto("Datos de la tarea", Theme.Heading(20), Theme.Text, 20, 22));

            panelTarjetaDatos.Controls.Add(Ui.Etiqueta("Título *", 20, 68));
            panelTitulo.TextoAyuda = "Ej. Pantalla de estadísticas (app móvil)";
            panelTitulo.Location = new Point(20, 90);
            panelTarjetaDatos.Controls.Add(panelTitulo);

            panelTarjetaDatos.Controls.Add(Ui.Etiqueta("Descripción", 20, 152));
            panelDescripcion.TextoAyuda = "Qué hay que hacer…";
            panelDescripcion.Location = new Point(20, 174);
            panelDescripcion.Height = 94;
            panelTarjetaDatos.Controls.Add(panelDescripcion);

            // Fechas y prioridad en la misma fila
            panelTarjetaDatos.Controls.Add(Ui.Etiqueta("Fecha inicio (orientativa)", 20, 288));
            dateTimePickerInicio.Format = DateTimePickerFormat.Short;   // dd/mm/aaaa
            dateTimePickerInicio.Font = Theme.Body(14);
            dateTimePickerInicio.Location = new Point(20, 310);
            dateTimePickerFin.Format = DateTimePickerFormat.Short;
            dateTimePickerFin.Font = Theme.Body(14);
            panelTarjetaDatos.Controls.Add(dateTimePickerInicio);
            labelFinTitulo = Ui.Etiqueta("Fecha fin (orientativa)", 0, 288);
            panelTarjetaDatos.Controls.Add(labelFinTitulo);
            panelTarjetaDatos.Controls.Add(dateTimePickerFin);
            labelPrioridadTitulo = Ui.Etiqueta("Prioridad", 0, 288);
            panelTarjetaDatos.Controls.Add(labelPrioridadTitulo);

            // Caja gris que funciona como desplegable: "Alta ▾"
            panelCajaPrioridad.FillColor = Theme.InputFill;
            panelCajaPrioridad.BackColor = Color.White;
            panelCajaPrioridad.Radius = 8;
            panelCajaPrioridad.Cursor = Cursors.Hand;
            labelPrioridad = Ui.Texto("Media ▾", Theme.Body(14), Theme.Text, 12, 11);
            labelPrioridad.Cursor = Cursors.Hand;
            labelPrioridad.Click += labelPrioridad_Click;
            panelCajaPrioridad.Click += labelPrioridad_Click;
            panelCajaPrioridad.Controls.Add(labelPrioridad);
            panelTarjetaDatos.Controls.Add(panelCajaPrioridad);

            // Estado: 4 píldoras
            labelEstado = Ui.Etiqueta("Estado inicial", 20, 372);
            panelTarjetaDatos.Controls.Add(labelEstado);
            flowLayoutPanelFilaEstados.Location = new Point(20, 396);
            flowLayoutPanelFilaEstados.AutoSize = true;
            // Que encoja al alto de las píldoras: si no, se queda con 100 px y tapa el aviso de bloqueo y el título de la subtarea
            flowLayoutPanelFilaEstados.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelFilaEstados.BackColor = Color.White;
            for (int i = 0; i < estados.Length; i++)
            {
                string e = estados[i];
                Pildora controlPildora = new Pildora(e);
                controlPildora.Height = 26;
                controlPildora.Cursor = Cursors.Hand;
                controlPildora.Margin = new Padding(0, 0, 8, 0);
                controlPildora.Tag = e;   // guardamos el estado
                controlPildora.Click += controlPildora_Click;
                flowLayoutPanelFilaEstados.Controls.Add(controlPildora);
            }
            panelTarjetaDatos.Controls.Add(flowLayoutPanelFilaEstados);

            labelBloqueada = Ui.Texto("", Theme.BodyBold(12), Theme.ErrorText, 20, 430);
            panelTarjetaDatos.Controls.Add(labelBloqueada);

            panelSeparador = Ui.Separador(20, 456, 100);
            panelTarjetaDatos.Controls.Add(panelSeparador);

            // Subtarea
            labelSubtareaTitulo = Ui.Texto("Subtarea (extra) · una o ninguna", Theme.Heading(16), Theme.Text, 20, 474);
            labelSubtareaContador = Ui.Texto("0 / 0", Theme.Body(13), Theme.TextMuted, 0, 476);
            panelZonaSubtarea.Location = new Point(20, 508);
            panelZonaSubtarea.Size = new Size(400, 60);
            panelZonaSubtarea.BackColor = Color.White;
            panelTarjetaDatos.Controls.Add(labelSubtareaTitulo);
            panelTarjetaDatos.Controls.Add(labelSubtareaContador);
            panelTarjetaDatos.Controls.Add(panelZonaSubtarea);

            // Zona de peligro: solo tiene sentido al editar (una tarea nueva todavía no existe)
            if (idTarea != 0)
            {
                MontarZonaPeligro();
            }

            panelTarjetaDatos.Resize += panelTarjetaDatos_Resize;
            ElegirEstado("POR_HACER");
            PintarSubtarea();
        }

        // Los campos se estiran con la tarjeta
        private void panelTarjetaDatos_Resize(object sender, EventArgs e)
        {
            int ancho = panelTarjetaDatos.Width - 40;
            panelTitulo.Width = ancho;
            panelDescripcion.Width = ancho;

            // Tres columnas: inicio, fin y prioridad
            int anchoColumna = (ancho - 32) / 3;
            dateTimePickerInicio.Width = anchoColumna;
            dateTimePickerFin.SetBounds(20 + anchoColumna + 16, 310, anchoColumna, 42);
            panelCajaPrioridad.SetBounds(20 + 2 * (anchoColumna + 16), 310, anchoColumna, 42);

            labelFinTitulo.Left = dateTimePickerFin.Left;
            labelPrioridadTitulo.Left = panelCajaPrioridad.Left;

            panelSeparador.Width = ancho;
            panelZonaSubtarea.Width = ancho;
            labelSubtareaContador.Left = panelTarjetaDatos.Width - 20 - labelSubtareaContador.Width;

            ColocarZonaPeligro(ancho);
        }

        // =====================================================================
        //  Zona de peligro (solo al editar) → D15 · Eliminar tarea
        // =====================================================================
        // Caja rosa abajo de la tarjeta:
        //   [🗑]  Zona de peligro · solo al editar                 [🗑 Eliminar tarea]
        //         Eliminar la tarea borra también su subtarea, responsables y dependencias.
        private void MontarZonaPeligro()
        {
            panelZonaPeligro.FillColor = ColorTranslator.FromHtml("#FFF6F6");
            panelZonaPeligro.BorderColor = ColorTranslator.FromHtml("#F5C2C2");
            panelZonaPeligro.BackColor = Color.White;
            panelZonaPeligro.Radius = 10;
            panelZonaPeligro.Height = 76;

            IconoCuadrado controlPapelera = new IconoCuadrado("🗑", Theme.ErrorBg, Theme.ErrorText, 32);
            controlPapelera.Location = new Point(16, 22);

            Label labelTitulo = Ui.Texto("Zona de peligro · solo al editar", Theme.BodyBold(13), Theme.ErrorText, 60, 14);
            labelPeligroTexto = Ui.Parrafo("Eliminar la tarea borra también su subtarea, responsables y dependencias.",
                                         Theme.Body(12), Theme.TextMuted, 60, 34, 300);

            buttonEliminar = new BotonPeligro("🗑 Eliminar tarea");
            buttonEliminar.Click += buttonEliminar_Click;

            panelZonaPeligro.Controls.Add(controlPapelera);
            panelZonaPeligro.Controls.Add(labelTitulo);
            panelZonaPeligro.Controls.Add(labelPeligroTexto);
            panelZonaPeligro.Controls.Add(buttonEliminar);
            panelTarjetaDatos.Controls.Add(panelZonaPeligro);

            // Si la ventana es muy baja y la zona no cabe, la tarjeta deja hacer scroll
            panelTarjetaDatos.AutoScroll = true;
        }

        // La zona va justo debajo de la subtarea, como en el wireframe
        private void ColocarZonaPeligro(int ancho)
        {
            if (buttonEliminar != null)   // si es null, es una tarea nueva: no hay zona de peligro
            {
                panelZonaPeligro.SetBounds(20, panelZonaSubtarea.Bottom + 12, ancho, panelZonaPeligro.Height);

                // El botón a la derecha, centrado en vertical; el texto ocupa el hueco que queda
                buttonEliminar.Location = new Point(panelZonaPeligro.Width - buttonEliminar.Width - 16, (panelZonaPeligro.Height - buttonEliminar.Height) / 2);
                int anchoTexto = buttonEliminar.Left - 60 - 16;
                if (anchoTexto < 100)
                {
                    anchoTexto = 100;
                }
                Ui.AjustarParrafo(labelPeligroTexto, anchoTexto);
            }
        }

        // «🗑 Eliminar tarea»:
        //   1. D15: preguntamos (enseñando qué más se borra)
        //   2. DELETE /api/tareas/{id}
        //   3a. Si va bien: aviso «Tarea eliminada» y volvemos al proyecto
        //   3b. Si la API responde 409 (ya tiene horas): D15b con esas horas, y nos quedamos en D07
        private async void buttonEliminar_Click(object sender, EventArgs e)
        {
            if (original != null)   // si es null, todavía no se han cargado los datos de la tarea
            {
                // 1. Confirmación (D15). Se enseña la tarea tal como está guardada en la API.
                FormEliminarTarea confirmar = new FormEliminarTarea(original, proyecto);
                if (FormPrincipal.Actual.AbrirDialogo(confirmar) == DialogResult.OK)   // si no, ha pulsado Cancelar
                {
                    // 2. La borramos en la API
                    bool borrada = false;
                    bool tieneHoras = false;
                    buttonEliminar.Enabled = false;
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        HttpStatusCode codigo = await HttpClientTareas.DeleteTareaAsync(idTarea);
                        if (codigo == HttpStatusCode.NoContent)
                        {
                            borrada = true;
                        }
                        else if (codigo == HttpStatusCode.Conflict)
                        {
                            tieneHoras = true;                     // ya tiene horas registradas
                        }
                        else
                        {
                            Ui.MostrarError(Ui.VentanaDe(this));           // otro error (404...)
                        }
                    }
                    catch (Exception ex)
                    {
                        Ui.MostrarErrorInesperado(Ui.VentanaDe(this), ex);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                        buttonEliminar.Enabled = true;
                    }

                    if (borrada)
                    {
                        // 3a. Aviso negro y volvemos a la pestaña del proyecto
                        FormPrincipal.Actual.Avisar("Tarea eliminada", original.Titulo);
                        Volver();
                    }
                    else if (tieneHoras)
                    {
                        // 3b. D15b
                        await EnsenarHorasRegistradas();
                    }
                }
            }
        }

        // D15b: pide las horas de la tarea (GET /api/tareas/{id}/horas) y las enseña.
        // «Entendido» cierra el aviso y nos quedamos en esta pantalla (D07).
        private async Task EnsenarHorasRegistradas()
        {
            List<RegistroHoras> horas = new List<RegistroHoras>();
            try
            {
                List<RegistroHoras> leidas = await HttpClientTareas.GetHorasTareaAsync(idTarea);
                if (leidas != null)
                {
                    horas = leidas;
                }
            }
            catch (Exception)
            {
                // Si no se pueden pedir las horas, el aviso sale igualmente (sin la lista)
            }

            FormTareaConHoras aviso = new FormTareaConHoras(original, proyecto, horas);
            FormPrincipal.Actual.AbrirDialogo(aviso);
        }

        // ---------- Prioridad ----------
        private void labelPrioridad_Click(object sender, EventArgs e)
        {
            ContextMenuStrip contextMenuStripPrioridad = new ContextMenuStrip();
            contextMenuStripPrioridad.Font = Theme.Body(13);
            string[] valores = { "ALTA", "MEDIA", "BAJA" };
            for (int i = 0; i < valores.Length; i++)
            {
                string valor = valores[i];
                ToolStripItem toolStripItemOpcion = contextMenuStripPrioridad.Items.Add(Theme.TextoPrioridad(valor));
                toolStripItemOpcion.Tag = valor;
                toolStripItemOpcion.Click += ElegirPrioridad_Click;
            }
            contextMenuStripPrioridad.Show(panelCajaPrioridad, new Point(0, panelCajaPrioridad.Height));
        }

        private void ElegirPrioridad_Click(object sender, EventArgs e)
        {
            PonerPrioridad((string)((ToolStripItem)sender).Tag);
        }

        private void PonerPrioridad(string valor)
        {
            prioridad = valor;
            labelPrioridad.Text = Theme.TextoPrioridad(valor) + " ▾";
        }

        // ---------- Estado ----------
        private void controlPildora_Click(object sender, EventArgs e)
        {
            Pildora controlPildora = (Pildora)sender;
            ElegirEstado((string)controlPildora.Tag);
        }

        // Marca con un borde la píldora del estado elegido
        private void ElegirEstado(string nuevo)
        {
            estado = nuevo;
            for (int i = 0; i < flowLayoutPanelFilaEstados.Controls.Count; i++)
            {
                Control control = flowLayoutPanelFilaEstados.Controls[i];
                Pildora controlPildora = (Pildora)control;
                controlPildora.ConBorde = (string)controlPildora.Tag == nuevo;
                controlPildora.Invalidate();
            }
        }

        // Si alguna dependencia no está terminada, la tarea está bloqueada
        private void ActualizarAvisoBloqueo()
        {
            bool bloqueada = false;
            for (int i = 0; i < dependencias.Count; i++)
            {
                Dependencia d = dependencias[i];
                if (d.Estado != "HECHO")
                {
                    bloqueada = true;
                }
            }

            if (bloqueada)
            {
                labelBloqueada.Text = "⚠ Bloqueada: tiene tareas previas sin terminar. Solo puede estar en «Por hacer».";
            }
            else
            {
                labelBloqueada.Text = "";
            }
        }

        // ---------- Subtarea ----------
        private void PintarSubtarea()
        {
            panelZonaSubtarea.Controls.Clear();

            if (subtareaTitulo == null)
            {
                labelSubtareaContador.Text = "0 / 0";
                LinkLabel linkLabelAnadir = Ui.Enlace("+ Añadir subtarea", Theme.Primary);
                linkLabelAnadir.Location = new Point(0, 4);
                linkLabelAnadir.LinkClicked += linkLabelAnadirSubtarea_LinkClicked;
                panelZonaSubtarea.Controls.Add(linkLabelAnadir);
            }
            else
            {
                // Casilla con el título y debajo "✕ Quitar subtarea"
                int hechas = 0;
                if (subtareaCompletada)
                {
                    hechas = 1;
                }
                labelSubtareaContador.Text = hechas + " / 1";

                checkBoxSubtarea = new CheckBox();
                checkBoxSubtarea.Text = subtareaTitulo;
                checkBoxSubtarea.Checked = subtareaCompletada;
                checkBoxSubtarea.Font = Theme.Body(14);
                checkBoxSubtarea.ForeColor = Theme.TextMuted;
                checkBoxSubtarea.AutoSize = true;
                checkBoxSubtarea.Location = new Point(0, 2);
                checkBoxSubtarea.CheckedChanged += checkBoxSubtarea_CheckedChanged;

                LinkLabel linkLabelEditar = Ui.Enlace("Editar", Theme.Primary);
                linkLabelEditar.Location = new Point(checkBoxSubtarea.PreferredSize.Width + 14, 4);
                linkLabelEditar.LinkClicked += linkLabelAnadirSubtarea_LinkClicked;

                LinkLabel linkLabelQuitar = Ui.Enlace("✕ Quitar subtarea", Theme.Primary);
                linkLabelQuitar.Location = new Point(0, 36);
                linkLabelQuitar.LinkClicked += linkLabelQuitarSubtarea_LinkClicked;

                panelZonaSubtarea.Controls.Add(checkBoxSubtarea);
                panelZonaSubtarea.Controls.Add(linkLabelEditar);
                panelZonaSubtarea.Controls.Add(linkLabelQuitar);
            }
        }

        private void checkBoxSubtarea_CheckedChanged(object sender, EventArgs e)
        {
            subtareaCompletada = checkBoxSubtarea.Checked;
            int hechas = 0;
            if (subtareaCompletada)
            {
                hechas = 1;
            }
            labelSubtareaContador.Text = hechas + " / 1";
        }

        // Abre la ventana "Subtarea de la tarea" para escribirla o cambiarla
        private void linkLabelAnadirSubtarea_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormSubtarea dialogo = new FormSubtarea(subtareaTitulo);
            if (FormPrincipal.Actual.AbrirDialogo(dialogo) == DialogResult.OK)
            {
                subtareaTitulo = dialogo.Titulo;
                PintarSubtarea();
            }
        }

        private void linkLabelQuitarSubtarea_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            subtareaTitulo = null;
            subtareaCompletada = false;
            PintarSubtarea();
        }

        // =====================================================================
        //  Tarjeta "Responsables y horas"
        // =====================================================================
        private void MontarResponsables()
        {
            panelTarjetaResponsables.Controls.Add(Ui.Texto("Responsables y horas", Theme.Heading(20), Theme.Text, 20, 22));
            flowLayoutPanelResponsables.BackColor = Color.White;
            flowLayoutPanelResponsables.Location = new Point(20, 64);
            panelTarjetaResponsables.Controls.Add(flowLayoutPanelResponsables);
            panelTarjetaResponsables.Resize += panelTarjetaResponsables_Resize;
        }

        private void panelTarjetaResponsables_Resize(object sender, EventArgs e)
        {
            flowLayoutPanelResponsables.Size = new Size(panelTarjetaResponsables.Width - 40, panelTarjetaResponsables.Height - 80);
        }

        private void PintarResponsables()
        {
            flowLayoutPanelResponsables.Controls.Clear();
            int ancho = flowLayoutPanelResponsables.Width - 20;

            for (int i = 0; i < responsables.Count; i++)
            {
                FilaResponsable r = responsables[i];
                Panel panelFila = new Panel();
                panelFila.Size = new Size(ancho, 52);
                panelFila.BackColor = Color.White;
                panelFila.Margin = new Padding(0);

                Avatar controlAvatar = new Avatar(Formato.Iniciales(r.Nombre, r.Apellidos), 32);
                controlAvatar.Location = new Point(0, 8);
                Label labelNombre = Ui.Texto(r.Nombre + " " + r.Apellidos, Theme.BodyBold(14), Theme.Text, 44, 6);
                Label labelRol = Ui.Texto("Técnico", Theme.Body(12), Theme.TextMuted, 44, 26);

                // Cajita con las horas: "6 h"
                r.panelCampoHoras.SetBounds(ancho - 90, 6, 52, 38);
                r.panelCampoHoras.textBoxCaja.TextAlign = HorizontalAlignment.Center;

                Label labelQuitar = Ui.Texto("✕", Theme.Body(14), Theme.TextMuted, ancho - 22, 14);
                labelQuitar.Cursor = Cursors.Hand;
                labelQuitar.Tag = r;   // para saber a quién quitar
                labelQuitar.Click += labelQuitarResponsable_Click;

                panelFila.Controls.Add(controlAvatar);
                panelFila.Controls.Add(labelNombre);
                panelFila.Controls.Add(labelRol);
                panelFila.Controls.Add(r.panelCampoHoras);
                panelFila.Controls.Add(labelQuitar);
                flowLayoutPanelResponsables.Controls.Add(panelFila);
            }

            LinkLabel linkLabelAsignar = Ui.Enlace("+ Asignar usuario", Theme.Primary);
            linkLabelAsignar.Margin = new Padding(0, 6, 0, 10);
            linkLabelAsignar.LinkClicked += linkLabelAsignar_LinkClicked;
            flowLayoutPanelResponsables.Controls.Add(linkLabelAsignar);

            // Línea y "Total estimado ........ 8 h"
            flowLayoutPanelResponsables.Controls.Add(Ui.Separador(0, 0, ancho));
            Panel panelFilaTotal = new Panel();
            panelFilaTotal.Size = new Size(ancho, 40);
            panelFilaTotal.BackColor = Color.White;
            panelFilaTotal.Controls.Add(Ui.Texto("Total estimado", Theme.Body(14), Theme.TextMuted, 0, 12));
            labelTotal = Ui.Texto("", Theme.Heading(16), Theme.Text, 0, 10);
            panelFilaTotal.Controls.Add(labelTotal);
            flowLayoutPanelResponsables.Controls.Add(panelFilaTotal);
            ActualizarTotal();
        }

        // Lee las horas escritas: "6 h", "6", "3,5 h" → 6, 6, 3.5 (si está mal escrito, 0)
        private decimal LeerHoras(CampoTexto panelCampo)
        {
            string texto = panelCampo.Valor.Replace("h", "").Replace(",", ".").Trim();
            decimal horas;
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out horas) && horas >= 0)
            {
                return horas;
            }
            return 0;
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            for (int i = 0; i < responsables.Count; i++)
            {
                FilaResponsable r = responsables[i];
                total = total + LeerHoras(r.panelCampoHoras);
            }

            if (labelTotal != null)
            {
                labelTotal.Text = Formato.Horas(total);
                labelTotal.Left = labelTotal.Parent.Width - labelTotal.PreferredWidth;
            }
        }

        private void panelCampoHoras_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotal();
        }

        // Crea una fila de responsable con su cajita de horas
        private FilaResponsable NuevaFila(int idUsuario, string nombre, string apellidos, decimal horas)
        {
            FilaResponsable r = new FilaResponsable();
            r.IdUsuario = idUsuario;
            r.Nombre = nombre;
            r.Apellidos = apellidos;
            r.panelCampoHoras = new CampoTexto();
            r.panelCampoHoras.Valor = horas.ToString("0.##") + " h";
            r.panelCampoHoras.textBoxCaja.TextChanged += panelCampoHoras_TextChanged;
            return r;
        }

        private void labelQuitarResponsable_Click(object sender, EventArgs e)
        {
            FilaResponsable r = (FilaResponsable)((Label)sender).Tag;
            responsables.Remove(r);
            PintarResponsables();
        }

        // Ventana "Asignar usuario" con los miembros del proyecto que aún no están asignados
        private void linkLabelAsignar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormAsignar dialogo = new FormAsignar("Asignar usuario", "Miembros del proyecto " + proyecto.Nombre, "Asignar");
            for (int i = 0; i < proyecto.Miembros.Count; i++)
            {
                Miembro m = proyecto.Miembros[i];
                if (!EstaAsignado(m.IdUsuario))
                {
                    dialogo.AnadirPersona(m.IdUsuario, m.NombreCompleto(), m.Iniciales());
                }
            }
            FormPrincipal.Actual.AbrirDialogo(dialogo);

            for (int i = 0; i < dialogo.Elegidos.Count; i++)
            {
                int id = dialogo.Elegidos[i];
                for (int j = 0; j < proyecto.Miembros.Count; j++)
                {
                    Miembro m = proyecto.Miembros[j];
                    if (m.IdUsuario == id)
                    {
                        responsables.Add(NuevaFila(m.IdUsuario, m.Nombre, m.Apellidos, 0));
                    }
                }
            }
            PintarResponsables();
        }

        private bool EstaAsignado(int idUsuario)
        {
            bool encontrado = false;
            int i = 0;
            while (i < responsables.Count && !encontrado)
            {
                FilaResponsable x = responsables[i];
                if (x.IdUsuario == idUsuario)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        // =====================================================================
        //  Tarjeta "Dependencias"
        // =====================================================================
        private void MontarDependencias()
        {
            panelTarjetaDependencias.Controls.Add(Ui.Texto("Dependencias", Theme.Heading(20), Theme.Text, 20, 22));
            panelTarjetaDependencias.Controls.Add(Ui.Texto("Esta tarea no puede empezar hasta que terminen:", Theme.Body(13), Theme.TextMuted, 20, 56));
            flowLayoutPanelDependencias.BackColor = Color.White;
            flowLayoutPanelDependencias.Location = new Point(20, 86);
            panelTarjetaDependencias.Controls.Add(flowLayoutPanelDependencias);
            panelTarjetaDependencias.Resize += panelTarjetaDependencias_Resize;
        }

        private void panelTarjetaDependencias_Resize(object sender, EventArgs e)
        {
            flowLayoutPanelDependencias.Size = new Size(panelTarjetaDependencias.Width - 40, panelTarjetaDependencias.Height - 100);
        }

        private void PintarDependencias()
        {
            flowLayoutPanelDependencias.Controls.Clear();
            int ancho = flowLayoutPanelDependencias.Width - 20;

            for (int i = 0; i < dependencias.Count; i++)
            {
                Dependencia d = dependencias[i];
                // Caja gris con el título, la píldora del estado y una ✕ para quitarla
                RoundedPanel panelFila = new RoundedPanel();
                panelFila.FillColor = Theme.InputFill;
                panelFila.BackColor = Color.White;
                panelFila.Radius = 8;
                panelFila.Size = new Size(ancho, 48);
                panelFila.Margin = new Padding(0, 0, 0, 10);

                Label labelQuitar = Ui.Texto("✕", Theme.Body(13), Theme.TextMuted, ancho - 24, 14);
                labelQuitar.Cursor = Cursors.Hand;
                labelQuitar.Tag = d;
                labelQuitar.Click += labelQuitarDependencia_Click;

                Pildora controlEstadoPrevia = new Pildora(d.Estado);
                controlEstadoPrevia.Location = new Point(labelQuitar.Left - controlEstadoPrevia.Width - 8, 12);

                Label labelTitulo = Ui.Texto(d.Titulo, Theme.Body(14), Theme.Text, 12, 14);
                labelTitulo.AutoSize = false;
                labelTitulo.AutoEllipsis = true;
                labelTitulo.Size = new Size(controlEstadoPrevia.Left - 20, 20);

                panelFila.Controls.Add(labelTitulo);
                panelFila.Controls.Add(controlEstadoPrevia);
                panelFila.Controls.Add(labelQuitar);
                flowLayoutPanelDependencias.Controls.Add(panelFila);
            }

            LinkLabel linkLabelAnadir = Ui.Enlace("+ Añadir dependencia", Theme.Primary);
            linkLabelAnadir.Margin = new Padding(0, 4, 0, 0);
            linkLabelAnadir.LinkClicked += linkLabelAnadirDependencia_LinkClicked;
            flowLayoutPanelDependencias.Controls.Add(linkLabelAnadir);

            ActualizarAvisoBloqueo();
        }

        private void labelQuitarDependencia_Click(object sender, EventArgs e)
        {
            Dependencia d = (Dependencia)((Label)sender).Tag;
            dependencias.Remove(d);
            PintarDependencias();
        }

        // Ventana "Añadir dependencia" con las otras tareas del proyecto
        private void linkLabelAnadirDependencia_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            List<Tarea> posibles = new List<Tarea>();
            for (int i = 0; i < tareasProyecto.Count; i++)
            {
                Tarea t = tareasProyecto[i];
                if (t.IdTarea != idTarea && !EsDependencia(t.IdTarea))
                {
                    posibles.Add(t);
                }
            }

            FormDependencia dialogo = new FormDependencia(posibles);
            FormPrincipal.Actual.AbrirDialogo(dialogo);

            for (int i = 0; i < dialogo.Elegidas.Count; i++)
            {
                Tarea t = dialogo.Elegidas[i];
                Dependencia d = new Dependencia();
                d.IdTareaPrevia = t.IdTarea;
                d.Titulo = t.Titulo;
                d.Estado = t.Estado;
                dependencias.Add(d);
            }
            PintarDependencias();
        }

        private bool EsDependencia(int id)
        {
            bool encontrado = false;
            int i = 0;
            while (i < dependencias.Count && !encontrado)
            {
                Dependencia x = dependencias[i];
                if (x.IdTareaPrevia == id)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        // =====================================================================
        //  Cargar
        // =====================================================================
        // Cada llamada solo se hace si la anterior ha ido bien
        public override async Task<bool> Cargar()
        {
            bool correcto = false;
            List<Tarea> leidas = await HttpClientProyectos.GetTareasProyectoAsync(proyecto.IdProyecto);
            if (leidas != null)
            {
                tareasProyecto = leidas;

                if (idTarea == 0)
                {
                    // Tarea nueva: fechas por defecto dentro del proyecto
                    DateTime inicio = DateTime.Today;
                    if (inicio < proyecto.FechaInicio)
                    {
                        inicio = proyecto.FechaInicio;
                    }
                    dateTimePickerInicio.Value = inicio;
                    dateTimePickerFin.Value = inicio.AddDays(7);
                    correcto = true;
                }
                else
                {
                    // Editar: ponemos los datos guardados
                    Tarea leida = await HttpClientTareas.GetTareaAsync(idTarea);
                    if (leida != null)
                    {
                        original = leida;
                        tareaToForm(original);
                        correcto = true;
                    }
                }
            }

            if (correcto)
            {
                PintarResponsables();
                PintarDependencias();
            }
            return correcto;
        }

        // Pasa los datos de la tarea guardada a los controles (REGLA-0486-034)
        private void tareaToForm(Tarea t)
        {
            labelEstado.Text = "Estado";
            panelTitulo.Valor = t.Titulo;
            if (t.Descripcion != null)
            {
                panelDescripcion.Valor = t.Descripcion;
            }
            if (t.FechaInicioPrev != null)
            {
                dateTimePickerInicio.Value = t.FechaInicioPrev.Value;
            }
            if (t.FechaFinPrev != null)
            {
                dateTimePickerFin.Value = t.FechaFinPrev.Value;
            }
            PonerPrioridad(t.Prioridad);
            ElegirEstado(t.Estado);

            for (int i = 0; i < t.Responsables.Count; i++)
            {
                Responsable r = t.Responsables[i];
                responsables.Add(NuevaFila(r.IdUsuario, r.Nombre, r.Apellidos, r.HorasEstimadas));
            }
            for (int i = 0; i < t.Dependencias.Count; i++)
            {
                Dependencia d = t.Dependencias[i];
                dependencias.Add(d);
            }

            if (t.Subtarea != null)
            {
                subtareaTitulo = t.Subtarea.Titulo;
                subtareaCompletada = t.Subtarea.Completada;
            }
            PintarSubtarea();
        }

        // Crea con lo que hay en los controles los datos de la tarea que se envían a la API (REGLA-0486-034)
        private TareaGuardar FormToTarea()
        {
            TareaGuardar datos = new TareaGuardar();
            datos.IdProyecto = proyecto.IdProyecto;
            datos.Titulo = panelTitulo.Valor.Trim();
            datos.Descripcion = panelDescripcion.Valor.Trim();
            if (datos.Descripcion == "")
            {
                datos.Descripcion = null;
            }
            datos.Prioridad = prioridad;
            datos.FechaInicioPrev = Formato.FechaApi(dateTimePickerInicio.Value);
            datos.FechaFinPrev = Formato.FechaApi(dateTimePickerFin.Value);
            datos.FechaFinReal = null;
            if (estado == "HECHO")
            {
                // Al marcarla como hecha, la fecha de cierre es hoy (si no tenía ya una)
                datos.FechaFinReal = Formato.FechaApi(DateTime.Today);
                if (original != null && original.FechaFinReal != null)
                {
                    datos.FechaFinReal = Formato.FechaApi(original.FechaFinReal);
                }
            }
            return datos;
        }

        // =====================================================================
        //  Guardar
        // =====================================================================
        // Se guarda por partes, en este orden:
        //   1. los datos de la tarea      (POST o PUT /api/tareas)
        //   2. los responsables           (PUT y DELETE /asignaciones)
        //   3. las dependencias           (POST y DELETE /dependencias)
        //   4. la subtarea                (POST, PUT o DELETE /subtarea)
        //   5. el estado, al final        (PATCH /estado; si está bloqueada, la API responde 409)
        // Cada parte solo se guarda si la anterior ha ido bien.
        private async void buttonGuardar_Click(object sender, EventArgs e)
        {
            string titulo = panelTitulo.Valor.Trim();
            if (titulo == "")
            {
                Ui.Avisar(Ui.VentanaDe(this), "El título es obligatorio");
            }
            else
            {
                // .Date quita la hora: solo nos interesa el día
                if (dateTimePickerFin.Value.Date < dateTimePickerInicio.Value.Date)
                {
                    Ui.Avisar(Ui.VentanaDe(this), "La fecha de fin no puede ser anterior a la de inicio");
                }
                else
                {
                    TareaGuardar datos = FormToTarea();

                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        // 1. Datos de la tarea
                        bool correcto = false;
                        string estadoGuardado = "POR_HACER";
                        if (original == null)
                        {
                            Tarea creada = await HttpClientTareas.PostTareaAsync(datos);
                            if (creada != null)
                            {
                                idTarea = creada.IdTarea;
                                estadoGuardado = creada.Estado;
                                original = new Tarea();   // a partir de aquí, si algo falla, ya es "editar"
                                original.IdTarea = idTarea;
                                original.Estado = estadoGuardado;
                                correcto = true;
                            }
                        }
                        else
                        {
                            HttpStatusCode codigo = await HttpClientTareas.PutTareaAsync(idTarea, datos);
                            if (codigo == HttpStatusCode.OK)
                            {
                                estadoGuardado = original.Estado;
                                correcto = true;
                            }
                        }

                        if (correcto)
                        {
                            correcto = await GuardarResponsables();
                        }
                        if (correcto)
                        {
                            correcto = await GuardarDependencias();
                        }
                        if (correcto)
                        {
                            correcto = await GuardarSubtarea();
                        }

                        // 5. Estado
                        if (correcto && estado != estadoGuardado)
                        {
                            HttpStatusCode codigo = await HttpClientTareas.PatchEstadoAsync(idTarea, estado);
                            if (codigo == HttpStatusCode.OK)
                            {
                                original.Estado = estado;
                            }
                            else
                            {
                                correcto = false;
                            }
                        }

                        if (correcto)
                        {
                            FormPrincipal.Actual.Avisar("Tarea guardada", titulo);
                            Volver();
                        }
                        else
                        {
                            // Lo que ya se haya guardado se queda guardado; se puede corregir y volver a pulsar Guardar
                            Ui.MostrarError(Ui.VentanaDe(this));
                        }
                    }
                    catch (Exception ex)
                    {
                        // La API no responde. Lo que ya se haya guardado se queda guardado.
                        Ui.MostrarErrorInesperado(Ui.VentanaDe(this), ex);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                }
            }
        }

        // Devuelve false si la API da un error (y no sigue con los que faltan)
        private async Task<bool> GuardarResponsables()
        {
            bool correcto = true;

            // Quitamos a los que ya no están
            int i = 0;
            while (i < original.Responsables.Count && correcto)
            {
                Responsable antes = original.Responsables[i];
                if (!EstaAsignado(antes.IdUsuario))
                {
                    HttpStatusCode codigo = await HttpClientTareas.DeleteAsignacionAsync(idTarea, antes.IdUsuario);
                    if (codigo != HttpStatusCode.NoContent)
                    {
                        correcto = false;
                    }
                }
                i++;
            }

            // Asignamos (o cambiamos las horas de) los que están ahora
            if (correcto)
            {
                original.Responsables.Clear();
                int k = 0;
                while (k < responsables.Count && correcto)
                {
                    FilaResponsable r = responsables[k];
                    decimal horas = LeerHoras(r.panelCampoHoras);
                    // Created si lo asigna; OK si solo le cambia las horas
                    HttpStatusCode codigo = await HttpClientTareas.PutAsignacionAsync(idTarea, r.IdUsuario, horas);
                    if (codigo == HttpStatusCode.Created || codigo == HttpStatusCode.OK)
                    {
                        Responsable guardado = new Responsable();
                        guardado.IdUsuario = r.IdUsuario;
                        guardado.HorasEstimadas = horas;
                        original.Responsables.Add(guardado);
                    }
                    else
                    {
                        correcto = false;
                    }
                    k++;
                }
            }
            return correcto;
        }

        // Devuelve false si la API da un error (y no sigue con las que faltan)
        private async Task<bool> GuardarDependencias()
        {
            bool correcto = true;

            // Quitamos las que ya no están
            int i = 0;
            while (i < original.Dependencias.Count && correcto)
            {
                Dependencia antes = original.Dependencias[i];
                if (!EsDependencia(antes.IdTareaPrevia))
                {
                    HttpStatusCode codigo = await HttpClientTareas.DeleteDependenciaAsync(idTarea, antes.IdTareaPrevia);
                    if (codigo != HttpStatusCode.NoContent)
                    {
                        correcto = false;
                    }
                }
                i++;
            }

            // Añadimos las nuevas (409 si crea un ciclo: A espera a B y B espera a A)
            int k = 0;
            while (k < dependencias.Count && correcto)
            {
                Dependencia d = dependencias[k];
                bool yaEstaba = false;
                for (int j = 0; j < original.Dependencias.Count; j++)
                {
                    Dependencia antes = original.Dependencias[j];
                    if (antes.IdTareaPrevia == d.IdTareaPrevia)
                    {
                        yaEstaba = true;
                    }
                }
                if (!yaEstaba)
                {
                    HttpStatusCode codigo = await HttpClientTareas.PostDependenciaAsync(idTarea, d.IdTareaPrevia);
                    if (codigo == HttpStatusCode.Created)
                    {
                        original.Dependencias.Add(d);
                    }
                    else
                    {
                        correcto = false;
                    }
                }
                k++;
            }
            return correcto;
        }

        // Devuelve false si la API da un error
        private async Task<bool> GuardarSubtarea()
        {
            bool correcto = true;
            Subtarea antes = original.Subtarea;

            if (subtareaTitulo == null && antes != null)
            {
                HttpStatusCode codigo = await HttpClientTareas.DeleteSubtareaAsync(idTarea);
                if (codigo == HttpStatusCode.NoContent)
                {
                    original.Subtarea = null;
                }
                else
                {
                    correcto = false;
                }
            }
            else if (subtareaTitulo != null && antes == null)
            {
                HttpStatusCode codigo = await HttpClientTareas.PostSubtareaAsync(idTarea, subtareaTitulo);
                if (codigo != HttpStatusCode.Created)
                {
                    correcto = false;
                }
                if (correcto && subtareaCompletada)
                {
                    HttpStatusCode codigoCompletada = await HttpClientTareas.PutSubtareaAsync(idTarea, subtareaTitulo, true);
                    if (codigoCompletada != HttpStatusCode.OK)
                    {
                        correcto = false;
                    }
                }
                if (correcto)
                {
                    original.Subtarea = new Subtarea();
                    original.Subtarea.Titulo = subtareaTitulo;
                    original.Subtarea.Completada = subtareaCompletada;
                }
            }
            else if (subtareaTitulo != null && antes != null)
            {
                if (antes.Titulo != subtareaTitulo || antes.Completada != subtareaCompletada)
                {
                    HttpStatusCode codigo = await HttpClientTareas.PutSubtareaAsync(idTarea, subtareaTitulo, subtareaCompletada);
                    if (codigo == HttpStatusCode.OK)
                    {
                        antes.Titulo = subtareaTitulo;
                        antes.Completada = subtareaCompletada;
                    }
                    else
                    {
                        correcto = false;
                    }
                }
            }
            return correcto;
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            Volver();
        }

        // Vuelve a la pestaña del proyecto desde la que se abrió la tarea
        private void Volver()
        {
            FormPrincipal.Actual.AbrirProyecto(proyecto.IdProyecto, pestanaVolver);
        }
    }
}
