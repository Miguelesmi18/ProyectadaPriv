using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace GestionProyectos.Desktop.UI
{
    // =========================================================================
    //  Controles pequeños que se repiten en muchas pantallas del Figma.
    //  Casi todos se dibujan a mano en OnPaint con Graphics.
    // =========================================================================

    // Panel que no parpadea al moverse (DoubleBuffered = dibuja primero en memoria)
    public class PanelSuave : Panel
    {
        public PanelSuave()
        {
            DoubleBuffered = true;
        }
    }

    // Lista que coloca sus controles uno debajo de otro y no parpadea
    public class ListaSuave : FlowLayoutPanel
    {
        public ListaSuave()
        {
            DoubleBuffered = true;
            FlowDirection = FlowDirection.TopDown;
            WrapContents = false;
            AutoScroll = true;
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: el círculo con las iniciales del wireframe no existe como control estándar
    // Círculo gris con las iniciales de una persona ("BD", "MM"...)
    public class Avatar : Control
    {
        public Color Fondo = Theme.Border;

        public Avatar(string iniciales, int tamano)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Text = iniciales;
            Size = new Size(tamano, tamano);
            Font = Theme.BodyBold(tamano * 0.38f);
            ForeColor = Theme.Text;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            SolidBrush pincel = new SolidBrush(Fondo);
            e.Graphics.FillEllipse(pincel, 0, 0, Width - 1, Height - 1);
            pincel.Dispose();
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, SetStyle para dibujar sin parpadeos)
    // Por qué: la ProgressBar estándar no se puede redondear ni pintar con los colores del manual de identidad
    // Barra de progreso fina y redondeada (de 0 a 100)
    public class BarraProgreso : Control
    {
        private int valor;

        public BarraProgreso()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 8;
        }

        public int Valor
        {
            get { return valor; }
            set
            {
                valor = value;
                if (valor < 0)
                {
                    valor = 0;
                }
                if (valor > 100)
                {
                    valor = 100;
                }
                Invalidate();   // vuelve a dibujar la barra
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int radio = Height / 2;

            // Fondo gris
            GraphicsPath fondo = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), radio);
            SolidBrush gris = new SolidBrush(Theme.Border);
            g.FillPath(gris, fondo);
            gris.Dispose();
            fondo.Dispose();

            // Parte azul: tan larga como el porcentaje
            int ancho = (Width - 1) * valor / 100;
            if (ancho < Height && valor > 0)
            {
                ancho = Height;
            }
            if (ancho > 0)
            {
                GraphicsPath lleno = Gfx.RoundedRect(new Rectangle(0, 0, ancho, Height - 1), radio);
                SolidBrush azul = new SolidBrush(Theme.Primary);
                g.FillPath(azul, lleno);
                azul.Dispose();
                lleno.Dispose();
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: las píldoras de color del wireframe (estado, rol) no existen como control estándar
    // Píldora de color con texto ("● En revisión", "Administrador"...)
    public class Pildora : Control
    {
        public Color ColorPunto;
        public Color ColorFondo;
        public bool ConPunto = true;
        public bool ConBorde = false;   // borde oscuro (para marcar la píldora elegida)

        // Píldora de un estado de tarea: "POR_HACER", "EN_PROGRESO"...
        public Pildora(string estado)
        {
            Preparar(Theme.TextoEstado(estado));
            ColorPunto = Theme.ColorEstado(estado);
            ColorFondo = Theme.Suave(ColorPunto);
            ForeColor = Theme.TextoPildora(estado);
        }

        // Píldora con texto y colores a elegir
        public Pildora(string texto, Color fondo, Color colorTexto, bool conPunto)
        {
            ConPunto = conPunto;
            Preparar(texto);
            ColorPunto = colorTexto;
            ColorFondo = fondo;
            ForeColor = colorTexto;
        }

        private void Preparar(string texto)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.BodyBold(12);
            Text = texto;
            int ancho = TextRenderer.MeasureText(texto, Font).Width + 18;
            if (ConPunto)
            {
                ancho = ancho + 12;
            }
            Size = new Size(ancho, 24);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath camino = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), (Height - 1) / 2);
            SolidBrush fondo = new SolidBrush(ColorFondo);
            g.FillPath(fondo, camino);
            if (ConBorde)
            {
                Pen lapiz = new Pen(Theme.TextMuted, 1.5f);
                g.DrawPath(lapiz, camino);
                lapiz.Dispose();
            }
            fondo.Dispose();
            camino.Dispose();

            int x = 9;
            if (ConPunto)
            {
                SolidBrush punto = new SolidBrush(ColorPunto);
                g.FillEllipse(punto, x, Height / 2 - 3, 7, 7);
                punto.Dispose();
                x = x + 12;
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Width - x, Height), ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: las pestañas subrayadas del wireframe no se parecen al TabControl estándar
    // Pestañas de texto subrayadas: "Tablero · Cronograma · Estadísticas"
    public class Pestanas : Control
    {
        private List<string> textos = new List<string>();
        private List<Rectangle> zonas = new List<Rectangle>();
        private int seleccionada = 0;

        public Pestanas(string[] titulos)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.BodyBold(14);
            Height = 30;
            Cursor = Cursors.Hand;
            CambiarTextos(titulos);
        }

        public int Seleccionada
        {
            get { return seleccionada; }
            set { seleccionada = value; Invalidate(); }
        }

        // Cambia los textos (por ejemplo para poner contadores: "En curso (4)")
        public void CambiarTextos(string[] titulos)
        {
            textos.Clear();
            zonas.Clear();
            int x = 0;
            for (int i = 0; i < titulos.Length; i++)
            {
                string titulo = titulos[i];
                int ancho = TextRenderer.MeasureText(titulo, Font).Width;
                textos.Add(titulo);
                zonas.Add(new Rectangle(x, 0, ancho, Height));
                x = x + ancho + 20;
            }
            Width = x;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            for (int i = 0; i < textos.Count; i++)
            {
                Color color = Theme.TextMuted;
                if (i == seleccionada)
                {
                    color = Theme.Primary;
                }

                TextRenderer.DrawText(e.Graphics, textos[i], Font, zonas[i], color,
                    TextFormatFlags.Left | TextFormatFlags.Top);

                // La pestaña elegida lleva una raya azul debajo
                if (i == seleccionada)
                {
                    SolidBrush azul = new SolidBrush(Theme.Primary);
                    e.Graphics.FillRectangle(azul, zonas[i].X, Height - 2, zonas[i].Width, 2);
                    azul.Dispose();
                }
            }
        }

        // Al pulsar el ratón se elige la pestaña que hay debajo.
        // Después Windows lanza el evento Click normal, y la pantalla
        // lee "Seleccionada" para saber qué pestaña se ha elegido.
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            for (int i = 0; i < zonas.Count; i++)
            {
                if (zonas[i].Contains(e.Location))
                {
                    seleccionada = i;
                    Invalidate();
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: los filtros en forma de píldora del wireframe no existen como control estándar
    // Filtros en forma de píldora: "Todos (12)  Administradores (2)  Técnicos (10)"
    // El elegido sale en negro y los demás en blanco con borde.
    public class FiltrosPildora : Control
    {
        private List<string> textos = new List<string>();
        private List<Rectangle> zonas = new List<Rectangle>();
        private int seleccionado = 0;

        public FiltrosPildora(string[] titulos)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.Background;
            Font = Theme.BodyBold(13);
            Height = 34;
            Cursor = Cursors.Hand;
            CambiarTextos(titulos);
        }

        public int Seleccionado
        {
            get { return seleccionado; }
        }

        public void CambiarTextos(string[] titulos)
        {
            textos.Clear();
            zonas.Clear();
            int x = 0;
            for (int i = 0; i < titulos.Length; i++)
            {
                string titulo = titulos[i];
                int ancho = TextRenderer.MeasureText(titulo, Font).Width + 28;
                textos.Add(titulo);
                zonas.Add(new Rectangle(x, 0, ancho, Height - 1));
                x = x + ancho + 8;
            }
            Width = x;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            for (int i = 0; i < textos.Count; i++)
            {
                bool elegido = i == seleccionado;
                Color fondo = Color.White;
                Color texto = Theme.Text;
                if (elegido)
                {
                    fondo = Theme.Oscuro;
                    texto = Color.White;
                }

                GraphicsPath camino = Gfx.RoundedRect(zonas[i], zonas[i].Height / 2);
                SolidBrush pincel = new SolidBrush(fondo);
                Pen borde = new Pen(Theme.Border);
                g.FillPath(pincel, camino);
                if (!elegido)
                {
                    g.DrawPath(borde, camino);
                }
                borde.Dispose();
                pincel.Dispose();
                camino.Dispose();
                TextRenderer.DrawText(g, textos[i], Font, zonas[i], texto,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        // Igual que en Pestanas: al pulsar se elige el filtro y luego llega el Click
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            for (int i = 0; i < zonas.Count; i++)
            {
                if (zonas[i].Contains(e.Location))
                {
                    seleccionado = i;
                    Invalidate();
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, TextRenderer para escribir texto al dibujar, SetStyle para dibujar sin parpadeos)
    // Por qué: las opciones del menú lateral del wireframe tienen fondo redondeado al elegirlas, que un Button estándar no tiene
    // Opción del menú lateral (Panel, Proyectos, Usuarios)
    public class ElementoMenu : Control
    {
        private bool activo;
        private bool raton;

        public ElementoMenu(string texto)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            Text = texto;
            Font = Theme.Body(14);
            Size = new Size(206, 38);
            Cursor = Cursors.Hand;
            BackColor = Color.White;
        }

        public bool Activo
        {
            get { return activo; }
            set { activo = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { raton = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { raton = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            // Fondo azul clarito si es la opción activa (o gris si tiene el ratón encima)
            if (activo || raton)
            {
                Color fondo = Theme.InputFill;
                if (activo)
                {
                    fondo = Theme.PrimarySoft;
                }
                GraphicsPath camino = Gfx.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8);
                SolidBrush pincel = new SolidBrush(fondo);
                g.FillPath(pincel, camino);
                pincel.Dispose();
                camino.Dispose();
            }

            // Cuadradito de la izquierda
            Color cuadrado = Theme.Border;
            if (activo)
            {
                cuadrado = Theme.Primary;
            }
            GraphicsPath caminoCuadrado = Gfx.RoundedRect(new Rectangle(10, Height / 2 - 8, 16, 16), 4);
            SolidBrush pincelCuadrado = new SolidBrush(cuadrado);
            g.FillPath(pincelCuadrado, caminoCuadrado);
            pincelCuadrado.Dispose();
            caminoCuadrado.Dispose();

            Color colorTexto = Theme.TextMuted;
            if (activo)
            {
                colorTexto = Theme.Primary;
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(42, 0, Width - 42, Height), colorTexto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, SetStyle para dibujar sin parpadeos)
    // Por qué: el logo del manual de identidad se dibuja con formas para no depender de ninguna imagen
    // Logo pequeño azul del menú lateral
    public class LogoPequeno : Control
    {
        public LogoPequeno()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
            Size = new Size(30, 32);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            SolidBrush azul = new SolidBrush(Theme.Primary);
            SolidBrush naranja = new SolidBrush(Theme.Accent);
            // Mismas piezas que el logo grande del login, en pequeño
            Pieza(g, azul, 0, 0, 8, 32);
            Pieza(g, azul, 11, 0, 9, 9);
            Pieza(g, azul, 23, 0, 7, 17);
            Pieza(g, naranja, 11, 11, 9, 7);
            naranja.Dispose();
            azul.Dispose();
        }

        private void Pieza(Graphics g, Brush pincel, int x, int y, int ancho, int alto)
        {
            GraphicsPath camino = Gfx.RoundedRect(new Rectangle(x, y, ancho, alto), 2);
            g.FillPath(pincel, camino);
            camino.Dispose();
        }
    }

    // Caja de texto de varias líneas, gris (para las descripciones)
    public class CampoMultilinea : RoundedPanel
    {
        public TextBox textBoxCaja = new TextBox();
        private Label labelAyuda = new Label();

        public CampoMultilinea()
        {
            Radius = 8;
            FillColor = Theme.InputFill;
            BackColor = Color.White;

            textBoxCaja.Multiline = true;
            textBoxCaja.BorderStyle = BorderStyle.None;
            textBoxCaja.BackColor = Theme.InputFill;
            textBoxCaja.Font = Theme.Body(14);
            textBoxCaja.ScrollBars = ScrollBars.None;

            labelAyuda.AutoSize = true;
            labelAyuda.ForeColor = Theme.Placeholder;
            labelAyuda.BackColor = Theme.InputFill;
            labelAyuda.Font = Theme.Body(14);
            labelAyuda.Location = new Point(10, 10);

            Controls.Add(labelAyuda);
            Controls.Add(textBoxCaja);
            textBoxCaja.TextChanged += textBoxCaja_TextChanged;
            labelAyuda.Click += labelAyuda_Click;
        }

        public string TextoAyuda
        {
            get { return labelAyuda.Text; }
            set { labelAyuda.Text = value; }
        }

        public string Valor
        {
            get { return textBoxCaja.Text; }
            set { textBoxCaja.Text = value; labelAyuda.Visible = textBoxCaja.Text == ""; }
        }

        private void textBoxCaja_TextChanged(object sender, EventArgs e)
        {
            labelAyuda.Visible = textBoxCaja.Text == "";
        }

        private void labelAyuda_Click(object sender, EventArgs e)
        {
            textBoxCaja.Focus();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            textBoxCaja.Location = new Point(12, 10);
            textBoxCaja.Size = new Size(Width - 24, Height - 20);
            labelAyuda.BringToFront();
        }
    }
}
