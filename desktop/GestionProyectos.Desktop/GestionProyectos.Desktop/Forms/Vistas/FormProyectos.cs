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
    // D05 · Proyectos.
    // Tarjetas de los proyectos en 3 columnas, separadas en pestañas:
    // En curso · Planificados · Finalizados (los cancelados también salen en Finalizados).
    // Clic en una tarjeta → tablero (D06). Menú ⋯ → editar (D13) o eliminar (D14).
    public class FormProyectos : FormPantalla
    {
        private const int SEPARACION = 18;   // espacio entre tarjetas
        private const int ALTO_TARJETA = 250;

        private Pestanas controlPestanas;
        private FlowLayoutPanel flowLayoutPanelRejilla = new FlowLayoutPanel();
        private List<Proyecto> proyectos = new List<Proyecto>();
        private string busquedaInicial;

        public FormProyectos(string busqueda)
        {
            busquedaInicial = busqueda;
            labelTitulo.Text = "Proyectos";
            labelSubtitulo.Text = "Cargando…";

            RoundedButton buttonNuevo = Ui.BotonPrincipal("+ Nuevo proyecto");
            buttonNuevo.Click += buttonNuevo_Click;
            AnadirAccion(buttonNuevo);
            AnadirBuscador();

            controlPestanas = new Pestanas(new string[] { "En curso", "Planificados", "Finalizados" });
            controlPestanas.Location = new Point(0, 0);
            controlPestanas.Click += controlPestanas_Click;

            flowLayoutPanelRejilla.Location = new Point(0, 46);
            flowLayoutPanelRejilla.AutoScroll = true;
            flowLayoutPanelRejilla.BackColor = Theme.Background;

            panelCuerpo.Controls.Add(controlPestanas);
            panelCuerpo.Controls.Add(flowLayoutPanelRejilla);
            panelCuerpo.Resize += panelCuerpo_Resize;
        }

        private void panelCuerpo_Resize(object sender, EventArgs e)
        {
            flowLayoutPanelRejilla.Size = new Size(panelCuerpo.Width + SEPARACION, panelCuerpo.Height - 46);
            AjustarAnchos();
        }

        // Las tarjetas ocupan todo el ancho en 3 columnas
        private int AnchoTarjeta()
        {
            return (panelCuerpo.Width - 2 * SEPARACION) / 3;
        }

        private void AjustarAnchos()
        {
            for (int i = 0; i < flowLayoutPanelRejilla.Controls.Count; i++)
            {
                Control controlTarjeta = flowLayoutPanelRejilla.Controls[i];
                controlTarjeta.Width = AnchoTarjeta();
            }
        }

        // ---------- Cargar datos ----------
        public override async Task<bool> Cargar()
        {
            bool correcto = false;
            List<Proyecto> leidos = await HttpClientProyectos.GetProyectosAsync();
            if (leidos != null)
            {
                proyectos = leidos;

                int enCurso = 0;
                int planificados = 0;
                int finalizados = 0;
                for (int i = 0; i < proyectos.Count; i++)
                {
                    Proyecto p = proyectos[i];
                    if (p.Estado == "EN_CURSO")
                    {
                        enCurso++;
                    }
                    else if (p.Estado == "PLANIFICADO")
                    {
                        planificados++;
                    }
                    else
                    {
                        finalizados++;   // FINALIZADO o CANCELADO
                    }
                }

                labelSubtitulo.Text = enCurso + " en curso · " + planificados + " planificados · " + finalizados + " finalizados";
                controlPestanas.CambiarTextos(new string[]
                {
                    "En curso (" + enCurso + ")",
                    "Planificados (" + planificados + ")",
                    "Finalizados (" + finalizados + ")"
                });

                // Si venimos del buscador del Panel, escribimos el texto en el buscador
                if (busquedaInicial != "" && panelBuscador.Valor == "")
                {
                    panelBuscador.Valor = busquedaInicial;   // esto llama a AlBuscar()
                }
                else
                {
                    Pintar();
                }
                correcto = true;
            }
            return correcto;
        }

        private void controlPestanas_Click(object sender, EventArgs e)
        {
            Pintar();
        }

        protected override void AlBuscar()
        {
            Pintar();
        }

        // ¿Este proyecto va en la pestaña elegida?
        private bool VaEnLaPestana(Proyecto p)
        {
            if (controlPestanas.Seleccionada == 0)
            {
                return p.Estado == "EN_CURSO";
            }
            if (controlPestanas.Seleccionada == 1)
            {
                return p.Estado == "PLANIFICADO";
            }
            return p.Estado == "FINALIZADO" || p.Estado == "CANCELADO";
        }

        private void Pintar()
        {
            string buscado = TextoBuscado();

            flowLayoutPanelRejilla.SuspendLayout();
            flowLayoutPanelRejilla.Controls.Clear();
            for (int i = 0; i < proyectos.Count; i++)
            {
                Proyecto p = proyectos[i];
                // Si se está buscando, se busca en todas las pestañas
                bool mostrar;
                if (buscado == "")
                {
                    mostrar = VaEnLaPestana(p);
                }
                else
                {
                    mostrar = p.Nombre.ToLower().Contains(buscado);
                }

                if (mostrar)
                {
                    flowLayoutPanelRejilla.Controls.Add(CrearTarjeta(p));
                }
            }

            // La tarjeta "+ Crear proyecto" sale al final (menos en Finalizados)
            if (buscado == "" && controlPestanas.Seleccionada < 2)
            {
                flowLayoutPanelRejilla.Controls.Add(CrearTarjetaNueva());
            }

            flowLayoutPanelRejilla.ResumeLayout();
        }

        // ---------- Tarjeta de un proyecto ----------
        private Control CrearTarjeta(Proyecto p)
        {
            RoundedPanel panelTarjeta = Ui.Tarjeta();
            panelTarjeta.Size = new Size(AnchoTarjeta(), ALTO_TARJETA);
            panelTarjeta.Margin = new Padding(0, 0, SEPARACION, SEPARACION);
            panelTarjeta.Cursor = Cursors.Hand;
            panelTarjeta.Tag = p;
            panelTarjeta.Resize += panelTarjeta_Resize;

            // Cuadradito azul clarito de arriba a la izquierda
            RoundedPanel panelIcono = new RoundedPanel();
            panelIcono.FillColor = Theme.PrimarySoft;
            panelIcono.BackColor = Color.White;
            panelIcono.Radius = 6;
            panelIcono.SetBounds(20, 20, 36, 36);
            panelIcono.Name = "icono";

            // Píldora del estado y menú ⋯ arriba a la derecha
            Pildora controlEstado = CrearPildoraEstado(p);
            controlEstado.Name = "estado";
            Label labelMenu = Ui.Texto("⋯", Theme.Heading(18), Theme.TextMuted, 0, 18);
            labelMenu.Name = "menu";
            labelMenu.Cursor = Cursors.Hand;
            labelMenu.Tag = p;
            labelMenu.Click += labelMenu_Click;

            Label labelNombre = Ui.Texto(p.Nombre, Theme.Heading(19), Theme.Text, 20, 70);
            labelNombre.AutoSize = false;
            labelNombre.AutoEllipsis = true;
            labelNombre.Name = "nombre";

            string descripcion = "";
            if (p.Descripcion != null)
            {
                descripcion = p.Descripcion;
            }
            Label labelDesc = Ui.Texto(descripcion, Theme.Body(13), Theme.TextMuted, 20, 98);
            labelDesc.AutoSize = false;
            labelDesc.AutoEllipsis = true;
            labelDesc.Name = "desc";

            Label labelFechas = Ui.Texto("📅 " + p.Fechas(), Theme.Body(13), Theme.Text, 20, 126);

            BarraProgreso controlBarra = new BarraProgreso();
            controlBarra.Valor = p.Progreso;
            controlBarra.Location = new Point(20, 162);
            controlBarra.Name = "barra";
            Label labelPorcentaje = Ui.Texto(p.Progreso + " %", Theme.BodyBold(13), Theme.Text, 0, 155);
            labelPorcentaje.Name = "porcentaje";

            Panel panelLinea = Ui.Separador(20, 188, 100);
            panelLinea.Name = "linea";

            panelTarjeta.Controls.Add(panelIcono);
            panelTarjeta.Controls.Add(controlEstado);
            panelTarjeta.Controls.Add(labelMenu);
            panelTarjeta.Controls.Add(labelNombre);
            panelTarjeta.Controls.Add(labelDesc);
            panelTarjeta.Controls.Add(labelFechas);
            panelTarjeta.Controls.Add(controlBarra);
            panelTarjeta.Controls.Add(labelPorcentaje);
            panelTarjeta.Controls.Add(panelLinea);

            // Avatares de los miembros (como mucho 4)
            int x = 20;
            for (int i = 0; i < p.Miembros.Count && i < 4; i++)
            {
                Avatar controlAvatar = new Avatar(p.Miembros[i].Iniciales(), 30);
                controlAvatar.Location = new Point(x, 202);
                panelTarjeta.Controls.Add(controlAvatar);
                x = x + 34;
            }
            if (p.Miembros.Count > 4)
            {
                panelTarjeta.Controls.Add(Ui.Texto("+" + (p.Miembros.Count - 4), Theme.Body(12), Theme.TextMuted, x + 2, 209));
            }
            if (p.Miembros.Count == 0)
            {
                panelTarjeta.Controls.Add(Ui.Texto("Sin miembros", Theme.Body(12), Theme.TextMuted, 20, 209));
            }

            string textoTareas = p.TotalTareas + " tareas";
            if (p.TotalTareas == 0)
            {
                textoTareas = "Sin tareas aún";
            }
            Label labelTareas = Ui.Texto(textoTareas, Theme.Body(13), Theme.TextMuted, 0, 208);
            labelTareas.Name = "tareas";
            panelTarjeta.Controls.Add(labelTareas);

            // Clic en cualquier parte de la tarjeta (menos en ⋯) → tablero
            panelTarjeta.Click += panelTarjeta_Click;
            for (int i = 0; i < panelTarjeta.Controls.Count; i++)
            {
                Control controlHijo = panelTarjeta.Controls[i];
                if (controlHijo != labelMenu)
                {
                    controlHijo.Tag = p;
                    controlHijo.Cursor = Cursors.Hand;
                    controlHijo.Click += panelTarjeta_Click;
                }
            }

            ColocarElementos(panelTarjeta);
            return panelTarjeta;
        }

        // "En curso" en azul, "Planificado" en gris, "Finalizado" en verde, "Cancelado" en rojo
        private Pildora CrearPildoraEstado(Proyecto p)
        {
            Color fondo = Theme.InputFill;
            Color texto = Theme.TextMuted;
            if (p.Estado == "EN_CURSO")
            {
                fondo = Theme.PrimarySoft;
                texto = Theme.Primary;
            }
            else if (p.Estado == "FINALIZADO")
            {
                fondo = Theme.Suave(Theme.Hecho);
                texto = Theme.TextoPildora("HECHO");
            }
            else if (p.Estado == "CANCELADO")
            {
                fondo = Theme.ErrorBg;
                texto = Theme.ErrorText;
            }
            return new Pildora(p.EstadoTexto(), fondo, texto, false);
        }

        // Cuando cambia el ancho de la tarjeta, colocamos lo que va a la derecha
        private void panelTarjeta_Resize(object sender, EventArgs e)
        {
            ColocarElementos((Control)sender);
        }

        private void ColocarElementos(Control controlTarjeta)
        {
            int ancho = controlTarjeta.Width;
            Control controlMenu = controlTarjeta.Controls["menu"];
            Control controlEstado = controlTarjeta.Controls["estado"];
            Control controlNombre = controlTarjeta.Controls["nombre"];
            Control controlDesc = controlTarjeta.Controls["desc"];
            Control controlBarra = controlTarjeta.Controls["barra"];
            Control controlPorcentaje = controlTarjeta.Controls["porcentaje"];
            Control controlLinea = controlTarjeta.Controls["linea"];
            Control controlTareas = controlTarjeta.Controls["tareas"];

            controlMenu.Left = ancho - 36;
            controlEstado.Location = new Point(controlMenu.Left - controlEstado.Width - 6, 24);
            controlNombre.Size = new Size(ancho - 40, 26);
            controlDesc.Size = new Size(ancho - 40, 20);
            controlBarra.Width = ancho - 110;
            controlPorcentaje.Left = controlBarra.Right + 14;
            controlLinea.Width = ancho - 40;
            controlTareas.Left = ancho - controlTareas.Width - 20;
        }

        // Tarjeta con borde discontinuo: "+ Crear proyecto"
        private Control CrearTarjetaNueva()
        {
            TarjetaCrear controlTarjeta = new TarjetaCrear();
            controlTarjeta.Size = new Size(AnchoTarjeta(), ALTO_TARJETA);
            controlTarjeta.Margin = new Padding(0, 0, SEPARACION, SEPARACION);
            controlTarjeta.Click += buttonNuevo_Click;
            return controlTarjeta;
        }

        // ---------- Clics ----------
        private void panelTarjeta_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            Proyecto p = (Proyecto)control.Tag;
            FormPrincipal.Actual.AbrirProyecto(p.IdProyecto, 0);
        }

        // Menú ⋯: Abrir tablero · Editar proyecto y miembros · Eliminar proyecto
        private void labelMenu_Click(object sender, EventArgs e)
        {
            Label labelMenu = (Label)sender;
            Proyecto p = (Proyecto)labelMenu.Tag;

            ContextMenuStrip contextMenuStripOpciones = new ContextMenuStrip();
            contextMenuStripOpciones.Font = Theme.Body(13);

            ToolStripItem toolStripItemAbrir = contextMenuStripOpciones.Items.Add("Abrir tablero");
            toolStripItemAbrir.Tag = p;
            toolStripItemAbrir.Click += toolStripItemAbrir_Click;

            ToolStripItem toolStripItemEditar = contextMenuStripOpciones.Items.Add("Editar proyecto y miembros");
            toolStripItemEditar.Tag = p;
            toolStripItemEditar.Click += toolStripItemEditar_Click;

            contextMenuStripOpciones.Items.Add(new ToolStripSeparator());

            ToolStripItem toolStripItemEliminar = contextMenuStripOpciones.Items.Add("Eliminar proyecto");
            toolStripItemEliminar.Tag = p;
            toolStripItemEliminar.ForeColor = Theme.ErrorText;
            toolStripItemEliminar.Click += toolStripItemEliminar_Click;

            contextMenuStripOpciones.Show(labelMenu, new Point(0, labelMenu.Height));
        }

        private void toolStripItemAbrir_Click(object sender, EventArgs e)
        {
            Proyecto p = (Proyecto)((ToolStripItem)sender).Tag;
            FormPrincipal.Actual.AbrirProyecto(p.IdProyecto, 0);
        }

        private async void toolStripItemEditar_Click(object sender, EventArgs e)
        {
            Proyecto p = (Proyecto)((ToolStripItem)sender).Tag;
            FormProyecto dialogo = new FormProyecto(p);
            if (FormPrincipal.Actual.AbrirDialogo(dialogo) == DialogResult.OK)
            {
                if (dialogo.Eliminado)
                {
                    AvisarEliminado(dialogo.NombreGuardado, dialogo.Cancelado);
                }
                else
                {
                    FormPrincipal.Actual.Avisar("Cambios guardados", dialogo.NombreGuardado);
                }
                await CargarConAvisos();
            }
        }

        // D14 · Eliminar proyecto (desde el menú ⋯)
        private async void toolStripItemEliminar_Click(object sender, EventArgs e)
        {
            Proyecto p = (Proyecto)((ToolStripItem)sender).Tag;
            FormConfirmar confirmar = new FormConfirmar(
                "¿Eliminar el proyecto " + p.Nombre + "?",
                "Se borrarán sus tareas, subtareas, dependencias y asignaciones (DELETE /proyectos/{id}). Si el proyecto ya tiene horas registradas no se borra: pasará a estado CANCELADO y se conservará en los informes.",
                "Eliminar");
            if (FormPrincipal.Actual.AbrirDialogo(confirmar) == DialogResult.OK)
            {
                try
                {
                    HttpStatusCode statusCode = await HttpClientProyectos.DeleteProyectoAsync(p.IdProyecto);
                    if (statusCode == HttpStatusCode.NoContent || statusCode == HttpStatusCode.OK)
                    {
                        bool cancelado = statusCode == HttpStatusCode.OK;   // OK = tenía horas y se ha cancelado; NoContent = borrado
                        AvisarEliminado(p.Nombre, cancelado);
                        await CargarConAvisos();
                    }
                    else
                    {
                        Ui.MostrarError(Ui.VentanaDe(this));
                    }
                }
                catch (Exception ex)
                {
                    Ui.MostrarErrorInesperado(Ui.VentanaDe(this), ex);
                }
            }
        }

        private void AvisarEliminado(string nombre, bool cancelado)
        {
            if (cancelado)
            {
                FormPrincipal.Actual.Avisar("Proyecto cancelado", "Tenía horas registradas: se conserva en los informes");
            }
            else
            {
                FormPrincipal.Actual.Avisar("Proyecto eliminado", nombre);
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
