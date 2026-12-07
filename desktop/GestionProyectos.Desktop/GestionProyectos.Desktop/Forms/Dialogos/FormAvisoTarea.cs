using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (dibujo propio con OnPaint, GraphicsPath para las esquinas redondeadas, Region para recortar la ventana con esquinas redondeadas)
    // Por qué: los avisos D15 del wireframe tienen esquinas redondeadas e icono dibujado, y un Form estándar es rectangular
    // Clase base de los dos avisos de "Eliminar tarea":
    //   D15  · ¿Eliminar esta tarea?            (FormEliminarTarea)
    //   D15b · Esta tarea no se puede eliminar  (FormTareaConHoras)
    //
    // Los dos se parecen mucho, así que lo común está aquí:
    //   - arriba, un degradado de color, un icono cuadrado, la pregunta y una explicación
    //   - en medio, una caja gris con la tarea (título, proyecto, fechas y estado)
    //     y debajo una lista de filas con icono ("1 subtarea", "Sergi García · 2 h"...)
    //   - una nota de color y los botones abajo a la derecha
    //
    // Las clases hijas van llamando a los métodos en orden, de arriba abajo:
    //     EmpezarCaja(...)  →  TituloSeccion(...)  →  FilaCaja(...)  →  TerminarCaja()
    //     →  PonerNota(...)  →  PonerBotones(...)
    // La variable "y" guarda dónde va lo siguiente, igual que al escribir en un papel.
    public class FormAvisoTarea : Form
    {
        protected const int ANCHO = 520;     // ancho de la ventana
        protected const int MARGEN = 28;     // margen a izquierda y derecha

        protected int y;                     // dónde va lo siguiente que se añade a la ventana

        private Color colorArriba;           // color clarito del degradado de arriba
        private RoundedPanel panelCaja;           // caja gris con los datos de la tarea
        private int yCaja;                   // dónde va lo siguiente dentro de la caja

        public FormAvisoTarea(string pregunta, string explicacion, string simbolo,
                                 Color colorIcono, Color colorFondoArriba)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = Theme.Body(13);
            DoubleBuffered = true;
            colorArriba = colorFondoArriba;

            // Icono cuadrado de color, centrado arriba
            IconoCuadrado controlIcono = new IconoCuadrado(simbolo, colorIcono, Color.White, 52);
            controlIcono.Location = new Point((ANCHO - controlIcono.Width) / 2, 26);

            // Pregunta y explicación centradas
            Label labelTitulo = Ui.Parrafo(pregunta, Theme.Heading(22), Theme.Text, MARGEN, 92, ANCHO - 2 * MARGEN);
            labelTitulo.TextAlign = ContentAlignment.MiddleCenter;
            Label labelTexto = Ui.Parrafo(explicacion, Theme.Body(13), Theme.TextMuted, MARGEN + 20, labelTitulo.Bottom + 8, ANCHO - 2 * MARGEN - 40);
            labelTexto.TextAlign = ContentAlignment.TopCenter;

            Controls.Add(controlIcono);
            Controls.Add(labelTitulo);
            Controls.Add(labelTexto);

            y = labelTexto.Bottom + 18;
        }

        // ---------- Caja gris con la tarea ----------

        // Pone la cabecera de la caja:
        //   Pantalla de estadísticas (app móvil)          ● Por hacer
        //   PROJ_01 · Gestión de proyectos · 10/11 → 30/11
        //   ─────────────────────────────────────────────
        protected void EmpezarCaja(Tarea tarea, Proyecto proyecto)
        {
            panelCaja = new RoundedPanel();
            panelCaja.FillColor = ColorTranslator.FromHtml("#F7F8FB");
            panelCaja.BorderColor = Theme.Border;
            panelCaja.BackColor = Color.White;
            panelCaja.Radius = 12;
            panelCaja.SetBounds(MARGEN, y, ANCHO - 2 * MARGEN, 100);   // el alto se ajusta en TerminarCaja()

            Pildora controlEstado = new Pildora(tarea.Columna());
            controlEstado.Location = new Point(panelCaja.Width - controlEstado.Width - 16, 16);

            Label labelTitulo = Ui.Parrafo(tarea.Titulo, Theme.BodyBold(15), Theme.Text, 16, 16, controlEstado.Left - 28);

            string fechas = Formato.FechaCorta(tarea.FechaInicioPrev) + " → " + Formato.FechaCorta(tarea.FechaFinPrev);
            Label labelDatos = Ui.Texto(proyecto.Nombre + " · " + fechas, Theme.Body(12), Theme.TextMuted, 16, labelTitulo.Bottom + 2);

            Panel panelLinea = Ui.Separador(16, labelDatos.Bottom + 14, panelCaja.Width - 32);

            panelCaja.Controls.Add(labelTitulo);
            panelCaja.Controls.Add(controlEstado);
            panelCaja.Controls.Add(labelDatos);
            panelCaja.Controls.Add(panelLinea);
            Controls.Add(panelCaja);

            yCaja = panelLinea.Bottom + 14;
        }

        // Título pequeño dentro de la caja ("TAMBIÉN SE BORRA"). Se escribe ya en mayúsculas.
        protected void TituloSeccion(string texto)
        {
            Label labelEtiqueta = Ui.Texto(texto, Theme.BodyBold(11), Theme.TextMuted, 16, yCaja);
            panelCaja.Controls.Add(labelEtiqueta);
            yCaja = labelEtiqueta.Bottom + 10;
        }

        // Una fila de la caja: icono de color, texto en negrita y debajo un detalle gris
        //   [✓]  1 subtarea
        //        Diseñar el layout del gráfico
        protected void FilaCaja(string simbolo, Color color, string negrita, string detalle)
        {
            IconoCuadrado controlIcono = new IconoCuadrado(simbolo, Theme.Suave(color), color, 28);
            controlIcono.Location = new Point(16, yCaja + 2);

            Label labelNegrita = Ui.Texto(negrita, Theme.BodyBold(13), Theme.Text, 56, yCaja);
            Label labelDetalle = Ui.Parrafo(detalle, Theme.Body(12), Theme.TextMuted, 56, labelNegrita.Bottom + 1, panelCaja.Width - 56 - 16);

            panelCaja.Controls.Add(controlIcono);
            panelCaja.Controls.Add(labelNegrita);
            panelCaja.Controls.Add(labelDetalle);

            yCaja = Math.Max(controlIcono.Bottom, labelDetalle.Bottom) + 10;
        }

        // Ajusta el alto de la caja a lo que se ha puesto dentro
        protected void TerminarCaja()
        {
            panelCaja.Height = yCaja + 6;
            y = panelCaja.Bottom + 14;
        }

        // ---------- Nota de color ("⚠ Si ya tiene horas registradas…") ----------
        protected void PonerNota(string texto, Color fondo, Color borde, Color colorTexto)
        {
            RoundedPanel panelNota = new RoundedPanel();
            panelNota.FillColor = fondo;
            panelNota.BorderColor = borde;
            panelNota.BackColor = Color.White;
            panelNota.Radius = 10;

            int anchoNota = ANCHO - 2 * MARGEN;
            Label labelSigno = Ui.Texto("⚠", Theme.BodyBold(14), colorTexto, 14, 11);
            Label labelTexto = Ui.Parrafo(texto, Theme.Body(13), colorTexto, 40, 12, anchoNota - 40 - 14);
            panelNota.SetBounds(MARGEN, y, anchoNota, labelTexto.Bottom + 12);

            panelNota.Controls.Add(labelSigno);
            panelNota.Controls.Add(labelTexto);
            Controls.Add(panelNota);

            y = panelNota.Bottom + 22;
        }

        // ---------- Botones abajo a la derecha ----------
        // "secundario" puede ser null si solo hay un botón (D15b: «Entendido»)
        protected void PonerBotones(Control controlPrincipal, Control controlSecundario)
        {
            controlPrincipal.Location = new Point(ANCHO - MARGEN - controlPrincipal.Width, y);
            Controls.Add(controlPrincipal);

            if (controlSecundario != null)
            {
                controlSecundario.Location = new Point(controlPrincipal.Left - 12 - controlSecundario.Width, y);
                Controls.Add(controlSecundario);
            }

            // Ahora ya sabemos cuánto mide la ventana
            ClientSize = new Size(ANCHO, y + controlPrincipal.Height + 26);
        }

        // ---------- Dibujo de la ventana ----------

        // Fondo blanco con un degradado de color arriba (rojo en D15, ámbar en D15b)
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            Rectangle arriba = new Rectangle(0, 0, ClientSize.Width, 170);
            LinearGradientBrush degradado = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, 171), colorArriba, Color.White, LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(degradado, arriba);
            degradado.Dispose();
        }

        // Esquinas redondeadas de la ventana (igual que FormConfirmar)
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GraphicsPath forma = Gfx.RoundedRect(new Rectangle(0, 0, Width, Height), 16);
            Region = new Region(forma);
        }

        // ---------- Ayuda para los textos ----------

        // ["Sergi García (6 h)", "Miguel Martín (2 h)"] → "Sergi García (6 h) y Miguel Martín (2 h)"
        protected static string UnirConY(System.Collections.Generic.List<string> partes)
        {
            string resultado = "";
            for (int i = 0; i < partes.Count; i++)
            {
                if (i > 0 && i == partes.Count - 1)
                {
                    resultado = resultado + " y ";
                }
                else if (i > 0)
                {
                    resultado = resultado + ", ";
                }
                resultado = resultado + partes[i];
            }
            return resultado;
        }
    }
}
