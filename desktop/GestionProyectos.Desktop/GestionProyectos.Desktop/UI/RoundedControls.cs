using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionProyectos.Desktop.UI
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas)
    // Por qué: el manual de identidad usa tarjetas con esquinas redondeadas, y un Panel estándar es rectangular
    // Panel con esquinas redondeadas
    public class RoundedPanel : Panel
    {
        public int Radius { get; set; }
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }

        public RoundedPanel()
        {
            Radius = 10;
            FillColor = Color.White;
            BorderColor = Color.Transparent;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null)
            {
                g.Clear(Parent.BackColor);
            }
            else
            {
                g.Clear(BackColor);
            }

            GraphicsPath path = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            SolidBrush fill = new SolidBrush(FillColor);
            g.FillPath(fill, path);

            if (BorderColor != Color.Transparent)
            {
                Pen pen = new Pen(BorderColor);
                g.DrawPath(pen, path);
                pen.Dispose();
            }
            fill.Dispose();
            path.Dispose();

            base.OnPaint(e);   // avisa a quien esté escuchando el evento Paint
        }
    }

    // Campo de texto redondeado con borde (el del login)
    public class RoundedTextBox : RoundedPanel
    {
        public TextBox textBoxInner = new TextBox();

        public string Value
        {
            get { return textBoxInner.Text; }
            set { textBoxInner.Text = value; }
        }

        public bool IsPassword
        {
            get { return textBoxInner.UseSystemPasswordChar; }
            set { textBoxInner.UseSystemPasswordChar = value; }
        }

        public RoundedTextBox()
        {
            Height = 42;
            Radius = 10;
            FillColor = Theme.InputFill;
            BorderColor = Theme.Border;

            textBoxInner.BorderStyle = BorderStyle.None;
            textBoxInner.BackColor = Theme.InputFill;
            textBoxInner.ForeColor = Theme.Text;
            textBoxInner.Font = Theme.Body(14);
            Controls.Add(textBoxInner);

            // Borde azul al escribir
            textBoxInner.Enter += textBoxInner_Enter;
            textBoxInner.Leave += textBoxInner_Leave;
            Click += Panel_Click;
        }

        private void textBoxInner_Enter(object sender, EventArgs e)
        {
            BorderColor = Theme.Primary;
            Invalidate();
        }

        private void textBoxInner_Leave(object sender, EventArgs e)
        {
            BorderColor = Theme.Border;
            Invalidate();
        }

        // Clic en el borde del campo: el cursor va a la caja de texto
        private void Panel_Click(object sender, EventArgs e)
        {
            textBoxInner.Focus();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            textBoxInner.Left = 14;
            textBoxInner.Width = Width - 28;
            textBoxInner.Top = (Height - textBoxInner.Height) / 2;
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el botón azul del manual de identidad tiene esquinas redondeadas, y un Button estándar no
    // Botón azul redondeado con efecto al pasar el ratón
    public class RoundedButton : Button
    {
        public int Radius { get; set; }
        private bool _hover;

        public RoundedButton()
        {
            Radius = 10;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            BackColor = Theme.Primary;
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null)
            {
                g.Clear(Parent.BackColor);
            }
            else
            {
                g.Clear(Color.White);
            }

            // Color del botón: más oscuro con el ratón encima y gris si está desactivado
            Color color = BackColor;
            if (_hover)
            {
                color = ControlPaint.Dark(BackColor, 0.1f);
            }
            if (!Enabled)
            {
                color = Theme.PorHacer;
            }

            GraphicsPath path = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            SolidBrush brush = new SolidBrush(color);
            g.FillPath(brush, path);
            brush.Dispose();
            path.Dispose();

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: los botones blancos del wireframe tienen esquinas redondeadas y borde gris, y un Button estándar no
    // Botón blanco con borde gris (Cancelar, Exportar CSV, filtros...)
    public class BotonBlanco : Button
    {
        public int Radius = 10;
        private bool raton;

        public BotonBlanco()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            ForeColor = Theme.Text;
            Font = Theme.BodyBold(14);
        }

        protected override void OnMouseEnter(EventArgs e) { raton = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { raton = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null)
            {
                g.Clear(Parent.BackColor);
            }

            Color fondo = BackColor;
            if (raton)
            {
                fondo = Theme.InputFill;
            }

            Rectangle caja = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsPath camino = Gfx.RoundedRect(caja, Radius);
            SolidBrush pincel = new SolidBrush(fondo);
            Pen borde = new Pen(Theme.Border);
            g.FillPath(pincel, camino);
            g.DrawPath(borde, camino);
            borde.Dispose();
            pincel.Dispose();
            camino.Dispose();

            Color colorTexto = ForeColor;
            if (!Enabled)
            {
                colorTexto = Theme.Placeholder;
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, colorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Campo de texto gris sin borde, como los de los formularios del Figma.
    // Tiene un texto de ayuda gris ("Ej. Carlos") que desaparece al escribir.
    public class CampoTexto : RoundedPanel
    {
        public TextBox textBoxCaja = new TextBox();
        private Label labelAyuda = new Label();

        public CampoTexto()
        {
            Height = 42;
            Radius = 8;
            FillColor = Theme.InputFill;
            BackColor = Color.White;

            textBoxCaja.BorderStyle = BorderStyle.None;
            textBoxCaja.BackColor = Theme.InputFill;
            textBoxCaja.ForeColor = Theme.Text;
            textBoxCaja.Font = Theme.Body(14);

            labelAyuda.AutoSize = true;
            labelAyuda.ForeColor = Theme.Placeholder;
            labelAyuda.BackColor = Theme.InputFill;
            labelAyuda.Font = Theme.Body(14);
            labelAyuda.Cursor = Cursors.IBeam;

            Controls.Add(labelAyuda);
            Controls.Add(textBoxCaja);

            textBoxCaja.TextChanged += textBoxCaja_TextChanged;
            textBoxCaja.Enter += textBoxCaja_Enter;     // al entrar en el campo
            textBoxCaja.Leave += textBoxCaja_Leave;     // al salir del campo
            labelAyuda.Click += Campo_Click;
            Click += Campo_Click;
        }

        // Texto de ayuda gris que se ve cuando el campo está vacío
        public string TextoAyuda
        {
            get { return labelAyuda.Text; }
            set { labelAyuda.Text = value; ActualizarAyuda(); }
        }

        // El texto escrito
        public string Valor
        {
            get { return textBoxCaja.Text; }
            set { textBoxCaja.Text = value; ActualizarAyuda(); }
        }

        // Cambia el color de fondo del campo (por ejemplo, blanco para el buscador)
        public void CambiarFondo(Color color)
        {
            FillColor = color;
            textBoxCaja.BackColor = color;
            labelAyuda.BackColor = color;
            Invalidate();
        }

        public bool EsContrasena
        {
            get { return textBoxCaja.UseSystemPasswordChar; }
            set { textBoxCaja.UseSystemPasswordChar = value; }
        }

        private void textBoxCaja_TextChanged(object sender, EventArgs e)
        {
            ActualizarAyuda();
        }

        private void Campo_Click(object sender, EventArgs e)
        {
            textBoxCaja.Focus();
        }

        // Al entrar en el campo escondemos el texto de ayuda,
        // porque si no tapa el cursor que parpadea
        private void textBoxCaja_Enter(object sender, EventArgs e)
        {
            ActualizarAyuda();
        }

        // Al salir, si el campo sigue vacío, se vuelve a ver el texto de ayuda
        private void textBoxCaja_Leave(object sender, EventArgs e)
        {
            ActualizarAyuda();
        }

        private void ActualizarAyuda()
        {
            // Solo se ve el texto de ayuda si no hay nada escrito
            // y el usuario no está escribiendo en este campo
            if (textBoxCaja.Text == "" && !textBoxCaja.Focused)
            {
                labelAyuda.Visible = true;
            }
            else
            {
                labelAyuda.Visible = false;
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            textBoxCaja.Left = 12;
            textBoxCaja.Width = Width - 24;
            textBoxCaja.Top = (Height - textBoxCaja.Height) / 2;
            labelAyuda.Left = 10;
            labelAyuda.Top = textBoxCaja.Top;
            labelAyuda.BringToFront();
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, SetStyle para dibujar sin parpadeos)
    // Por qué: el logo del manual de identidad se dibuja con formas, así no hace falta incluir ninguna imagen
    // Logo dibujado con formas (no hace falta ninguna imagen)
    public class LogoControl : Control
    {
        public LogoControl()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            Size = new Size(110, 112);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            SolidBrush blanco = new SolidBrush(Color.White);
            SolidBrush naranja = new SolidBrush(Theme.Accent);
            Pieza(g, blanco, 0, 0, 30, 112);    // barra alta izquierda
            Pieza(g, blanco, 40, 0, 33, 33);    // cuadrado superior
            Pieza(g, blanco, 82, 0, 27, 62);    // barra derecha
            Pieza(g, naranja, 40, 37, 33, 26);  // cuadrado naranja
            naranja.Dispose();
            blanco.Dispose();
        }

        // Dibuja una pieza redondeada del logo
        private void Pieza(Graphics g, Brush pincel, int x, int y, int ancho, int alto)
        {
            GraphicsPath path = Gfx.RoundedRect(new Rectangle(x, y, ancho, alto), 8);
            g.FillPath(pincel, path);
            path.Dispose();
        }
    }
}
