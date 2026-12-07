using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionProyectos.Desktop.Forms.Vistas;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, Timer para el aviso que desaparece solo)
    // Por qué: la línea gris del menú lateral no la tiene ningún control estándar, y el aviso del wireframe desaparece solo a los pocos segundos
    // Ventana principal de la app.
    // A la izquierda está el menú (Panel, Proyectos, Usuarios) y abajo el usuario conectado.
    // A la derecha se ve la pantalla que toque en cada momento.
    public class FormPrincipal : Form
    {
        // Así cualquier pantalla puede usar la ventana principal: FormPrincipal.Actual.IrProyectos()
        public static FormPrincipal Actual;

        // Program lo mira al cerrar la ventana: si es true, vuelve a enseñar el login
        public bool CerroSesion = false;

        private Panel panelMenu = new Panel();
        private Panel panelZona = new Panel();
        private ElementoMenu controlOpcionPanel = new ElementoMenu("Panel");
        private ElementoMenu controlOpcionProyectos = new ElementoMenu("Proyectos");
        private ElementoMenu controlOpcionUsuarios = new ElementoMenu("Usuarios");
        private RoundedPanel panelTarjetaUsuario = new RoundedPanel();

        // La pantalla que se ve ahora mismo
        private FormPantalla formPantallaActual;

        // Aviso negro que sale abajo a la derecha unos segundos ("✓ Informe exportado")
        private Aviso controlAviso = new Aviso();
        private Timer timerAviso = new Timer();

        public FormPrincipal()
        {
            Actual = this;
            Text = "Proyectada";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1280, 800);
            BackColor = Theme.Background;
            Font = Theme.Body(13);
            DoubleBuffered = true;

            ConstruirMenu();

            // Zona de la derecha, con 32 píxeles de margen como en el Figma
            panelZona.Dock = DockStyle.Fill;
            panelZona.Padding = new Padding(32, 30, 32, 28);
            panelZona.BackColor = Theme.Background;

            controlAviso.Visible = false;
            timerAviso.Tick += timerAviso_Tick;

            Controls.Add(controlAviso);
            Controls.Add(panelZona);
            Controls.Add(panelMenu);

            Shown += FormPrincipal_Shown;
            Resize += FormPrincipal_Resize;
        }

        private void FormPrincipal_Shown(object sender, EventArgs e)
        {
            IrPanel();   // al abrir la ventana se ve el Panel
        }

        private void FormPrincipal_Resize(object sender, EventArgs e)
        {
            ColocarAviso();
        }

        // ---------- Menú lateral ----------
        private void ConstruirMenu()
        {
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Width = 248;
            panelMenu.BackColor = Color.White;
            panelMenu.Paint += panelMenu_Paint;

            LogoPequeno controlLogo = new LogoPequeno();
            controlLogo.Location = new Point(20, 22);
            Label labelMarca = Ui.Texto("PROYECTADA", Theme.Heading(18), Theme.Text, 58, 28);
            Label labelTitulo = Ui.Texto("MENÚ", Theme.BodyBold(11), Theme.TextMuted, 20, 90);

            controlOpcionPanel.Location = new Point(20, 108);
            controlOpcionProyectos.Location = new Point(20, 150);
            controlOpcionUsuarios.Location = new Point(20, 192);
            controlOpcionPanel.Click += controlOpcionPanel_Click;
            controlOpcionProyectos.Click += controlOpcionProyectos_Click;
            controlOpcionUsuarios.Click += controlOpcionUsuarios_Click;

            // Tarjeta del usuario conectado (abajo del todo)
            panelTarjetaUsuario.FillColor = Theme.InputFill;
            panelTarjetaUsuario.BackColor = Color.White;
            panelTarjetaUsuario.Radius = 10;
            panelTarjetaUsuario.Size = new Size(208, 60);

            string iniciales = "";
            string nombre = "";
            string rol = "";
            if (Sesion.Actual != null)
            {
                iniciales = Formato.Iniciales(Sesion.Actual.Nombre, Sesion.Actual.Apellidos);
                nombre = Formato.NombreCorto(Sesion.Actual.Nombre, Sesion.Actual.Apellidos);

                // El rol sale de la sesión, no se escribe a mano
                if (Sesion.Actual.Rol == "ADMIN")
                {
                    rol = "Administrador";
                }
                else
                {
                    rol = "Técnico";
                }
            }
            Avatar controlAvatar = new Avatar(iniciales, 36);
            controlAvatar.Location = new Point(12, 12);
            Label labelNombre = Ui.Texto(nombre, Theme.BodyBold(13), Theme.Text, 58, 12);
            Label labelRol = Ui.Texto(rol, Theme.Body(12), Theme.TextMuted, 58, 31);
            LinkLabel linkLabelSalir = Ui.Enlace("Salir", Theme.Primary);
            linkLabelSalir.Location = new Point(166, 21);
            linkLabelSalir.LinkClicked += linkLabelSalir_LinkClicked;
            panelTarjetaUsuario.Controls.Add(controlAvatar);
            panelTarjetaUsuario.Controls.Add(labelNombre);
            panelTarjetaUsuario.Controls.Add(labelRol);
            panelTarjetaUsuario.Controls.Add(linkLabelSalir);

            panelMenu.Controls.Add(controlLogo);
            panelMenu.Controls.Add(labelMarca);
            panelMenu.Controls.Add(labelTitulo);
            panelMenu.Controls.Add(controlOpcionPanel);
            panelMenu.Controls.Add(controlOpcionProyectos);
            panelMenu.Controls.Add(controlOpcionUsuarios);
            panelMenu.Controls.Add(panelTarjetaUsuario);
            panelMenu.Resize += panelMenu_Resize;
        }

        // Línea gris a la derecha del menú
        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {
            Pen lapiz = new Pen(Theme.Border);
            e.Graphics.DrawLine(lapiz, panelMenu.Width - 1, 0, panelMenu.Width - 1, panelMenu.Height);
            lapiz.Dispose();
        }

        // La tarjeta del usuario siempre pegada abajo
        private void panelMenu_Resize(object sender, EventArgs e)
        {
            panelTarjetaUsuario.Location = new Point(20, panelMenu.Height - panelTarjetaUsuario.Height - 20);
        }

        private void controlOpcionPanel_Click(object sender, EventArgs e) { IrPanel(); }
        private void controlOpcionProyectos_Click(object sender, EventArgs e) { IrProyectos(); }
        private void controlOpcionUsuarios_Click(object sender, EventArgs e) { IrUsuarios(); }

        // Marca en azul la opción del menú que está abierta
        private void MarcarMenu(ElementoMenu controlActiva)
        {
            controlOpcionPanel.Activo = controlActiva == controlOpcionPanel;
            controlOpcionProyectos.Activo = controlActiva == controlOpcionProyectos;
            controlOpcionUsuarios.Activo = controlActiva == controlOpcionUsuarios;
        }

        private void linkLabelSalir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            HttpClientAuth.CerrarSesion();
            CerroSesion = true;
            Close();
        }

        // ---------- Cambiar de pantalla ----------

        // Quita la pantalla anterior, pone la nueva y le pide que cargue sus datos.
        // Cada pantalla es un formulario sin borde (TopLevel = false, ver FormPantalla)
        // que se mete dentro de panelZona como si fuera un control más.
        public async void Mostrar(FormPantalla formNueva)
        {
            FormPantalla formAnterior = formPantallaActual;
            formPantallaActual = formNueva;

            panelZona.Controls.Add(formNueva);
            formNueva.Show();      // igual que un formulario no modal: hasta el Show() no se ve
            if (formAnterior != null)
            {
                panelZona.Controls.Remove(formAnterior);
                formAnterior.Dispose();
            }

            await formNueva.CargarConAvisos();
        }

        public void IrPanel()
        {
            MarcarMenu(controlOpcionPanel);
            Mostrar(new FormPanel());
        }

        public void IrProyectos()
        {
            MarcarMenu(controlOpcionProyectos);
            Mostrar(new FormProyectos(""));
        }

        // Proyectos con un texto ya escrito en el buscador (lo usa el buscador del Panel)
        public void IrProyectosBuscando(string texto)
        {
            MarcarMenu(controlOpcionProyectos);
            Mostrar(new FormProyectos(texto));
        }

        public void IrUsuarios()
        {
            MarcarMenu(controlOpcionUsuarios);
            Mostrar(new FormUsuarios());
        }

        // Abre un proyecto en una pestaña: 0 = Tablero, 1 = Cronograma, 2 = Estadísticas
        public void AbrirProyecto(int idProyecto, int pestana)
        {
            MarcarMenu(controlOpcionProyectos);
            Mostrar(new FormDetalleProyecto(idProyecto, pestana));
        }

        // Abre la pantalla de una tarea. Si idTarea es 0, es una tarea nueva.
        public void AbrirTarea(Proyecto proyecto, int idTarea, int pestanaVolver)
        {
            MarcarMenu(controlOpcionProyectos);
            Mostrar(new FormDetalleTarea(proyecto, idTarea, pestanaVolver));
        }

        // ---------- Ventanas emergentes con el fondo oscurecido ----------

        // Abre una ventana emergente (un diálogo) y oscurece la ventana principal detrás,
        // como en el Figma. Devuelve OK si el usuario aceptó.
        public DialogResult AbrirDialogo(Form dialogo)
        {
            // Una ventana negra semitransparente encima de la principal
            Form fondo = new Form();
            fondo.FormBorderStyle = FormBorderStyle.None;
            fondo.StartPosition = FormStartPosition.Manual;
            fondo.ShowInTaskbar = false;
            fondo.BackColor = Color.Black;
            fondo.Opacity = 0.35;
            fondo.Bounds = RectangleToScreen(ClientRectangle);
            fondo.Show(this);

            // El diálogo se abre encima del fondo oscuro
            dialogo.StartPosition = FormStartPosition.CenterParent;
            DialogResult resultado = dialogo.ShowDialog(fondo);

            fondo.Close();
            return resultado;
        }

        // ---------- Aviso negro ----------

        // Muestra el aviso negro abajo a la derecha durante unos segundos
        public void Avisar(string titulo, string detalle)
        {
            AvisarDurante(titulo, detalle, 4);
        }

        public void AvisarDurante(string titulo, string detalle, int segundos)
        {
            controlAviso.Poner(titulo, detalle);
            ColocarAviso();
            controlAviso.Visible = true;
            controlAviso.BringToFront();

            timerAviso.Stop();
            timerAviso.Interval = segundos * 1000;
            timerAviso.Start();
        }

        private void timerAviso_Tick(object sender, EventArgs e)
        {
            controlAviso.Visible = false;
            timerAviso.Stop();
        }

        private void ColocarAviso()
        {
            controlAviso.Location = new Point(ClientSize.Width - controlAviso.Width - 32, ClientSize.Height - controlAviso.Height - 28);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el aviso negro con el círculo verde del wireframe no existe como control estándar
    // El aviso negro con el círculo verde: "✓ Informe exportado"
    public class Aviso : Control
    {
        private string titulo = "";
        private string detalle = "";

        public Aviso()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(350, 66);
        }

        public void Poner(string nuevoTitulo, string nuevoDetalle)
        {
            titulo = nuevoTitulo;
            detalle = nuevoDetalle;

            // El ancho depende del texto más largo
            int anchoTitulo = TextRenderer.MeasureText(titulo, Theme.BodyBold(14)).Width;
            int anchoDetalle = TextRenderer.MeasureText(detalle, Theme.Body(13)).Width;
            int ancho = Math.Max(anchoTitulo, anchoDetalle) + 80;
            if (ancho < 300)
            {
                ancho = 300;
            }
            Width = ancho;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null)
            {
                g.Clear(Parent.BackColor);
            }

            // Caja negra redondeada
            GraphicsPath caja = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12);
            SolidBrush negro = new SolidBrush(Theme.Oscuro);
            g.FillPath(negro, caja);
            negro.Dispose();
            caja.Dispose();

            // Círculo verde con el ✓
            SolidBrush verde = new SolidBrush(Theme.Hecho);
            g.FillEllipse(verde, 20, 22, 22, 22);
            verde.Dispose();
            TextRenderer.DrawText(g, "✓", Theme.BodyBold(13), new Rectangle(20, 22, 22, 22), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(g, titulo, Theme.BodyBold(14), new Point(56, 14), Color.White);
            TextRenderer.DrawText(g, detalle, Theme.Body(13), new Point(56, 36), Theme.Placeholder);
        }
    }
}
