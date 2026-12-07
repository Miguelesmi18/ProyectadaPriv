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
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar)
    // Por qué: el wireframe D03 pone avatar, píldora de rol y enlaces dentro de la tabla, y el DataGridView solo muestra texto
    // D03 · Gestión de usuarios.
    // Tabla (DataGridView) con los usuarios, filtros Todos/Administradores/Técnicos,
    // buscador y páginas de 7 usuarios. Desde aquí se crean, editan y dan de baja.
    public class FormUsuarios : FormPantalla
    {
        private const int USUARIOS_POR_PAGINA = 7;
        private const int ALTO_FILA = 58;

        private FiltrosPildora controlFiltros;
        private RoundedPanel panelTarjeta = Ui.Tarjeta();
        private DataGridView dataGridViewUsuarios = new DataGridView();
        private FlowLayoutPanel flowLayoutPanelPaginacion = new FlowLayoutPanel();

        // Todos los usuarios que llegan de la API
        private List<Usuario> usuarios = new List<Usuario>();
        // Los usuarios que se ven ahora mismo en la tabla (los de la página actual)
        private List<Usuario> visibles = new List<Usuario>();
        // Todos los proyectos (para contar en cuántos está cada técnico)
        private List<Proyecto> proyectos = new List<Proyecto>();
        private int pagina = 0;

        public FormUsuarios()
        {
            labelTitulo.Text = "Usuarios";
            labelSubtitulo.Text = "Cargando…";

            RoundedButton buttonNuevo = Ui.BotonPrincipal("+ Nuevo usuario");
            buttonNuevo.Click += buttonNuevo_Click;
            AnadirAccion(buttonNuevo);
            AnadirBuscador();

            controlFiltros = new FiltrosPildora(new string[] { "Todos", "Administradores", "Técnicos" });
            controlFiltros.Location = new Point(0, 0);
            controlFiltros.Click += controlFiltros_Click;

            ConfigurarTabla();
            panelTarjeta.Location = new Point(0, 50);
            panelTarjeta.Padding = new Padding(1);
            panelTarjeta.Controls.Add(dataGridViewUsuarios);

            flowLayoutPanelPaginacion.AutoSize = true;
            flowLayoutPanelPaginacion.BackColor = Theme.Background;
            flowLayoutPanelPaginacion.WrapContents = false;

            panelCuerpo.Controls.Add(controlFiltros);
            panelCuerpo.Controls.Add(panelTarjeta);
            panelCuerpo.Controls.Add(flowLayoutPanelPaginacion);
            panelCuerpo.Resize += panelCuerpo_Resize;
        }

        private void panelCuerpo_Resize(object sender, EventArgs e)
        {
            ColocarTabla();
        }

        // La tarjeta mide justo lo que ocupan las filas visibles; la paginación va debajo
        private void ColocarTabla()
        {
            int alto = dataGridViewUsuarios.ColumnHeadersHeight + visibles.Count * ALTO_FILA + 2;
            panelTarjeta.Size = new Size(panelCuerpo.Width, alto);
            flowLayoutPanelPaginacion.Location = new Point(0, panelTarjeta.Bottom + 16);
        }

        // ---------- Tabla ----------
        private void ConfigurarTabla()
        {
            dataGridViewUsuarios.Dock = DockStyle.Fill;
            dataGridViewUsuarios.BackgroundColor = Color.White;
            dataGridViewUsuarios.BorderStyle = BorderStyle.None;
            dataGridViewUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewUsuarios.GridColor = Theme.Border;
            dataGridViewUsuarios.RowHeadersVisible = false;
            dataGridViewUsuarios.AllowUserToAddRows = false;
            dataGridViewUsuarios.AllowUserToDeleteRows = false;
            dataGridViewUsuarios.AllowUserToResizeRows = false;
            dataGridViewUsuarios.AllowUserToResizeColumns = false;
            dataGridViewUsuarios.ReadOnly = true;
            dataGridViewUsuarios.ScrollBars = ScrollBars.None;
            dataGridViewUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsuarios.MultiSelect = false;
            dataGridViewUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUsuarios.RowTemplate.Height = ALTO_FILA;

            // Cabecera gris clarito
            dataGridViewUsuarios.EnableHeadersVisualStyles = false;
            dataGridViewUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewUsuarios.ColumnHeadersHeight = 40;
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Theme.InputFill;
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.InputFill;
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.Font = Theme.BodyBold(12);
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.Padding = new Padding(14, 0, 0, 0);

            // Filas blancas (al seleccionarlas se ponen gris clarito)
            dataGridViewUsuarios.DefaultCellStyle.Font = Theme.Body(14);
            dataGridViewUsuarios.DefaultCellStyle.ForeColor = Theme.Text;
            dataGridViewUsuarios.DefaultCellStyle.SelectionBackColor = Theme.InputFill;
            dataGridViewUsuarios.DefaultCellStyle.SelectionForeColor = Theme.Text;
            dataGridViewUsuarios.DefaultCellStyle.Padding = new Padding(14, 0, 0, 0);

            // Columnas enlazadas a las propiedades de Usuario con DataPropertyName,
            // como en el vídeo "M06 P2 07 DataGridView"
            dataGridViewUsuarios.AutoGenerateColumns = false;
            AnadirColumna("usuario", "USUARIO", "NombreUsuario", 30);
            AnadirColumna("login", "NOMBRE DE USUARIO", "NombreUsuario", 16);
            AnadirColumna("rol", "ROL", "Rol", 16);
            AnadirColumna("estado", "ESTADO", "TextoEstado", 13);
            AnadirColumna("proyectos", "PROYECTOS", "TextoProyectos", 10);
            AnadirColumna("acciones", "ACCIONES", "", 14);

            // Algunas celdas se dibujan a mano (avatar, píldora del rol y enlaces)
            dataGridViewUsuarios.CellPainting += dataGridViewUsuarios_CellPainting;
            dataGridViewUsuarios.CellMouseClick += dataGridViewUsuarios_CellMouseClick;
            dataGridViewUsuarios.CellMouseMove += dataGridViewUsuarios_CellMouseMove;
        }

        private void AnadirColumna(string nombre, string titulo, string propiedad, int peso)
        {
            DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn.Name = nombre;
            dataGridViewTextBoxColumn.HeaderText = titulo;
            dataGridViewTextBoxColumn.DataPropertyName = propiedad;
            dataGridViewTextBoxColumn.FillWeight = peso;
            dataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewUsuarios.Columns.Add(dataGridViewTextBoxColumn);
        }

        // ---------- Cargar datos ----------
        // Cada llamada solo se hace si la anterior ha ido bien
        public override async Task<bool> Cargar()
        {
            bool correcto = false;
            List<Proyecto> proyectosLeidos = null;
            List<Usuario> usuariosLeidos = await HttpClientUsuarios.GetUsuariosAsync();
            if (usuariosLeidos != null)
            {
                usuarios = usuariosLeidos;
                proyectosLeidos = await HttpClientProyectos.GetProyectosAsync();
            }

            if (proyectosLeidos != null)
            {
                proyectos = proyectosLeidos;

                int admins = 0;
                for (int i = 0; i < usuarios.Count; i++)
                {
                    Usuario u = usuarios[i];
                    if (u.EsAdmin())
                    {
                        admins++;
                    }
                }
                int tecnicos = usuarios.Count - admins;

                labelSubtitulo.Text = usuarios.Count + " usuarios · " + admins + " administradores · " + tecnicos + " técnicos";
                controlFiltros.CambiarTextos(new string[]
                {
                    "Todos (" + usuarios.Count + ")",
                    "Administradores (" + admins + ")",
                    "Técnicos (" + tecnicos + ")"
                });
                Pintar();
                correcto = true;
            }
            return correcto;
        }

        // Cuenta en cuántos proyectos (en curso o planificados) está un técnico.
        // Recorre la lista de proyectos con dos bucles for, como en clase.
        private int ContarProyectos(int idUsuario)
        {
            int numero = 0;
            for (int i = 0; i < proyectos.Count; i++)
            {
                Proyecto proyecto = proyectos[i];
                if (proyecto.Estado == "EN_CURSO" || proyecto.Estado == "PLANIFICADO")
                {
                    for (int j = 0; j < proyecto.Miembros.Count; j++)
                    {
                        Miembro miembro = proyecto.Miembros[j];
                        if (miembro.IdUsuario == idUsuario)
                        {
                            numero++;
                        }
                    }
                }
            }
            return numero;
        }

        private void controlFiltros_Click(object sender, EventArgs e)
        {
            pagina = 0;
            Pintar();
        }

        protected override void AlBuscar()
        {
            pagina = 0;
            Pintar();
        }

        // ¿Este usuario se tiene que ver con el filtro y el buscador actuales?
        private bool PasaElFiltro(Usuario u)
        {
            if (controlFiltros.Seleccionado == 1 && !u.EsAdmin())
            {
                return false;
            }
            if (controlFiltros.Seleccionado == 2 && u.EsAdmin())
            {
                return false;
            }

            string buscado = TextoBuscado();
            if (buscado == "")
            {
                return true;
            }

            string email = "";
            if (u.Email != null)
            {
                email = u.Email.ToLower();
            }

            if (u.NombreCompleto().ToLower().Contains(buscado))
            {
                return true;
            }
            if (u.NombreUsuario != null && u.NombreUsuario.ToLower().Contains(buscado))
            {
                return true;
            }
            if (email.Contains(buscado))
            {
                return true;
            }
            return false;
        }

        // Rellena la tabla con los usuarios de la página actual
        private void Pintar()
        {
            List<Usuario> filtrados = new List<Usuario>();
            for (int i = 0; i < usuarios.Count; i++)
            {
                Usuario u = usuarios[i];
                if (PasaElFiltro(u))
                {
                    filtrados.Add(u);
                }
            }

            int paginas = (filtrados.Count + USUARIOS_POR_PAGINA - 1) / USUARIOS_POR_PAGINA;
            if (paginas == 0)
            {
                paginas = 1;
            }
            if (pagina >= paginas)
            {
                pagina = paginas - 1;
            }

            // Los usuarios de esta página
            visibles.Clear();
            int primero = pagina * USUARIOS_POR_PAGINA;
            for (int i = primero; i < filtrados.Count && i < primero + USUARIOS_POR_PAGINA; i++)
            {
                visibles.Add(filtrados[i]);
            }

            // Textos calculados de cada usuario (estado y número de proyectos)
            for (int i = 0; i < visibles.Count; i++)
            {
                Usuario u = visibles[i];
                u.TextoProyectos = "Todos";   // el ADMIN gestiona todos los proyectos
                if (!u.EsAdmin())
                {
                    u.TextoProyectos = ContarProyectos(u.IdUsuario).ToString();
                }

                u.TextoEstado = "Activo";
                if (!u.Activo)
                {
                    u.TextoEstado = "Inactivo";
                }
            }

            // Se enlaza la lista a la tabla. El avatar, el rol y los enlaces se dibujan en CellPainting.
            dataGridViewUsuarios.DataSource = null;
            dataGridViewUsuarios.DataSource = new List<Usuario>(visibles);
            dataGridViewUsuarios.ClearSelection();

            PintarPaginacion(filtrados.Count, paginas);
            ColocarTabla();
        }

        // "Mostrando 1–7 de 12   ‹ 1 2 ›"
        private void PintarPaginacion(int total, int paginas)
        {
            flowLayoutPanelPaginacion.Controls.Clear();

            int desde = 0;
            if (total > 0)
            {
                desde = pagina * USUARIOS_POR_PAGINA + 1;
            }
            int hasta = pagina * USUARIOS_POR_PAGINA + visibles.Count;
            Label labelTexto = Ui.Texto("Mostrando " + desde + "–" + hasta + " de " + total + "   ", Theme.Body(13), Theme.TextMuted, 0, 0);
            flowLayoutPanelPaginacion.Controls.Add(labelTexto);

            LinkLabel linkLabelAnterior = Ui.Enlace("‹", Theme.TextMuted);
            linkLabelAnterior.Tag = pagina - 1;
            linkLabelAnterior.Enabled = pagina > 0;
            linkLabelAnterior.LinkClicked += linkLabelPagina_LinkClicked;
            flowLayoutPanelPaginacion.Controls.Add(linkLabelAnterior);

            for (int i = 0; i < paginas; i++)
            {
                Color color = Theme.TextMuted;
                if (i == pagina)
                {
                    color = Theme.Text;
                }
                LinkLabel linkLabelNumero = Ui.Enlace((i + 1).ToString(), color);
                linkLabelNumero.Tag = i;   // guardamos el número de página en el Tag
                linkLabelNumero.LinkClicked += linkLabelPagina_LinkClicked;
                flowLayoutPanelPaginacion.Controls.Add(linkLabelNumero);
            }

            LinkLabel linkLabelSiguiente = Ui.Enlace("›", Theme.TextMuted);
            linkLabelSiguiente.Tag = pagina + 1;
            linkLabelSiguiente.Enabled = pagina < paginas - 1;
            linkLabelSiguiente.LinkClicked += linkLabelPagina_LinkClicked;
            flowLayoutPanelPaginacion.Controls.Add(linkLabelSiguiente);
        }

        private void linkLabelPagina_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LinkLabel linkLabelEnlace = (LinkLabel)sender;
            pagina = (int)linkLabelEnlace.Tag;
            Pintar();
        }

        // ---------- Dibujar celdas especiales ----------
        private void dataGridViewUsuarios_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < visibles.Count)   // si no, es la cabecera
            {
                string columna = dataGridViewUsuarios.Columns[e.ColumnIndex].Name;
                if (columna == "usuario" || columna == "rol" || columna == "acciones")   // el resto de columnas se dibujan solas
                {
                    // El usuario de la fila, como en el vídeo: DataBoundItem
                    Usuario u = (Usuario)dataGridViewUsuarios.Rows[e.RowIndex].DataBoundItem;
                    Graphics g = e.Graphics;
                    Rectangle celda = e.CellBounds;
                    e.PaintBackground(celda, true);
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    if (columna == "usuario")
                    {
                        DibujarUsuario(g, celda, u);
                    }
                    else if (columna == "rol")
                    {
                        DibujarRol(g, celda, u);
                    }
                    else
                    {
                        DibujarAcciones(g, celda);
                    }

                    e.Handled = true;   // le decimos a la tabla que ya la hemos dibujado
                }
            }
        }

        // Avatar redondo + nombre en negrita + email gris
        private void DibujarUsuario(Graphics g, Rectangle celda, Usuario u)
        {
            Rectangle circulo = new Rectangle(celda.X + 14, celda.Y + (celda.Height - 32) / 2, 32, 32);
            SolidBrush gris = new SolidBrush(Theme.Border);
            g.FillEllipse(gris, circulo);
            gris.Dispose();
            TextRenderer.DrawText(g, u.Iniciales(), Theme.BodyBold(11), circulo, Theme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            string email = u.Email;
            if (email == null)
            {
                email = "sin email";
            }
            TextRenderer.DrawText(g, u.NombreCompleto(), Theme.BodyBold(14), new Point(celda.X + 56, celda.Y + 10), Theme.Text);
            TextRenderer.DrawText(g, email, Theme.Body(12), new Point(celda.X + 56, celda.Y + 31), Theme.TextMuted);
        }

        // Píldora: "Administrador" en azul o "Técnico" en gris
        private void DibujarRol(Graphics g, Rectangle celda, Usuario u)
        {
            Color fondo = Theme.InputFill;
            Color texto = Theme.TextMuted;
            if (u.EsAdmin())
            {
                fondo = Theme.PrimarySoft;
                texto = Theme.Primary;
            }

            Font fuente = Theme.BodyBold(12);
            int ancho = TextRenderer.MeasureText(u.RolTexto(), fuente).Width + 20;
            Rectangle pildora = new Rectangle(celda.X + 14, celda.Y + (celda.Height - 24) / 2, ancho, 24);
            GraphicsPath camino = Gfx.RoundedRect(pildora, 11);
            SolidBrush pincel = new SolidBrush(fondo);
            g.FillPath(pincel, camino);
            pincel.Dispose();
            camino.Dispose();
            TextRenderer.DrawText(g, u.RolTexto(), fuente, pildora, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Enlaces "Editar" (azul) y "Eliminar" (rojo)
        private void DibujarAcciones(Graphics g, Rectangle celda)
        {
            int y = celda.Y + (celda.Height - 18) / 2;
            TextRenderer.DrawText(g, "Editar", Theme.BodyBold(13), new Point(celda.X + 14, y), Theme.Primary);
            TextRenderer.DrawText(g, "Dar de baja", Theme.BodyBold(13), new Point(celda.X + 74, y), Theme.ErrorText);
        }

        // Manita al pasar por encima de los enlaces
        private void dataGridViewUsuarios_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool enAcciones = e.RowIndex >= 0 && dataGridViewUsuarios.Columns[e.ColumnIndex].Name == "acciones";
            if (enAcciones)
            {
                dataGridViewUsuarios.Cursor = Cursors.Hand;
            }
            else
            {
                dataGridViewUsuarios.Cursor = Cursors.Default;
            }
        }

        // Clic en "Editar" o "Dar de baja" (miramos en qué parte de la celda se ha hecho clic)
        private void dataGridViewUsuarios_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewUsuarios.Columns[e.ColumnIndex].Name == "acciones")
            {
                Usuario u = (Usuario)dataGridViewUsuarios.Rows[e.RowIndex].DataBoundItem;
                if (e.X >= 10 && e.X < 66)
                {
                    EditarUsuario(u);
                }
                else if (e.X >= 70 && e.X < 170)   // «Dar de baja» es algo más largo que «Eliminar»
                {
                    DarDeBaja(u);
                }
            }
        }

        // ---------- Acciones ----------
        private void buttonNuevo_Click(object sender, EventArgs e)
        {
            EditarUsuario(null);
        }

        // Abre D04 (nuevo) o D12 (editar). Si se guarda, se recarga la lista.
        private async void EditarUsuario(Usuario u)
        {
            FormUsuario dialogo = new FormUsuario(u);
            DialogResult resultado = FormPrincipal.Actual.AbrirDialogo(dialogo);
            if (resultado == DialogResult.OK)
            {
                if (u == null)
                {
                    FormPrincipal.Actual.Avisar("Usuario creado", "Ya puede entrar en la app");
                }
                else
                {
                    FormPrincipal.Actual.Avisar("Cambios guardados", u.NombreCompleto());
                }
                await CargarConAvisos();
            }
        }

        // D11 · Dar de baja (DELETE /api/usuarios/{id}): no lo borra, lo desactiva
        private async void DarDeBaja(Usuario u)
        {
            if (!u.Activo)
            {
                Ui.Avisar(Ui.VentanaDe(this), u.NombreCompleto() + " ya está dado de baja. Para reactivarlo, pulsa «Editar».");
            }
            else
            {
                // Un administrador no puede darse de baja a sí mismo (se quedaría sin acceso)
                if (Sesion.Actual != null && u.IdUsuario == Sesion.Actual.IdUsuario)
                {
                    Ui.Avisar(Ui.VentanaDe(this), "No puedes darte de baja a ti mismo.");
                }
                else
                {
                    FormConfirmar dialogo = new FormConfirmar(
                        "¿Dar de baja a " + u.NombreCompleto() + "?",
                        "Se desactiva su cuenta y pierde el acceso a la app. Sus asignaciones y las horas que ya registró se conservan en los informes.",
                        "Dar de baja");
                    if (FormPrincipal.Actual.AbrirDialogo(dialogo) == DialogResult.OK)
                    {
                        try
                        {
                            HttpStatusCode codigo = await HttpClientUsuarios.DeleteUsuarioAsync(u.IdUsuario);
                            if (codigo == HttpStatusCode.NoContent)
                            {
                                FormPrincipal.Actual.Avisar("Usuario dado de baja", u.NombreCompleto());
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
            }
        }
    }
}
