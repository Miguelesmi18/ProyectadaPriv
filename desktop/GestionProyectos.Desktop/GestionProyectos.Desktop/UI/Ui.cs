using System;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.Services;

namespace GestionProyectos.Desktop.UI
{
    // Esta parte es de información externa que no sale en los vídeos
    // (TextRenderer para escribir texto al dibujar)
    // Por qué: medir el texto permite ajustar el ancho de etiquetas y botones a lo que ponen
    // Funciones para crear controles con menos líneas de código.
    // Por ejemplo, en vez de escribir 7 líneas para una etiqueta:
    //     Label titulo = Ui.Texto("Usuarios", Theme.Heading(32), Theme.Text, 0, 0);
    public static class Ui
    {
        // Etiqueta de texto de una línea
        public static Label Texto(string texto, Font fuente, Color color, int x, int y)
        {
            Label labelEtiqueta = new Label();
            labelEtiqueta.Text = texto;
            labelEtiqueta.Font = fuente;
            labelEtiqueta.ForeColor = color;
            labelEtiqueta.AutoSize = true;
            labelEtiqueta.BackColor = Color.Transparent;
            labelEtiqueta.Location = new Point(x, y);
            return labelEtiqueta;
        }

        // Texto de varias líneas con un ancho máximo (el alto se calcula solo)
        public static Label Parrafo(string texto, Font fuente, Color color, int x, int y, int ancho)
        {
            Label labelEtiqueta = Texto(texto, fuente, color, x, y);
            labelEtiqueta.AutoSize = false;
            AjustarParrafo(labelEtiqueta, ancho);
            return labelEtiqueta;
        }

        // Cambia el ancho de un párrafo y vuelve a calcular su alto
        public static void AjustarParrafo(Label labelEtiqueta, int ancho)
        {
            Size tamano = TextRenderer.MeasureText(labelEtiqueta.Text, labelEtiqueta.Font, new Size(ancho, 0), TextFormatFlags.WordBreak);
            labelEtiqueta.Size = new Size(ancho, tamano.Height + 2);
        }

        // Tarjeta blanca con borde suave y esquinas redondeadas
        public static RoundedPanel Tarjeta()
        {
            RoundedPanel panelTarjeta = new RoundedPanel();
            panelTarjeta.FillColor = Color.White;
            panelTarjeta.BorderColor = Theme.Border;
            panelTarjeta.Radius = 12;
            panelTarjeta.BackColor = Theme.Background;
            return panelTarjeta;
        }

        // Botón azul ("+ Nuevo proyecto", "Guardar")
        public static RoundedButton BotonPrincipal(string texto)
        {
            RoundedButton buttonPrincipal = new RoundedButton();
            buttonPrincipal.Text = texto;
            buttonPrincipal.Font = Theme.BodyBold(14);
            int ancho = TextRenderer.MeasureText(texto, buttonPrincipal.Font).Width + 40;
            buttonPrincipal.Size = new Size(ancho, 40);
            return buttonPrincipal;
        }

        // Botón azul rojo para acciones peligrosas ("Dar de baja", "Eliminar")
        public static RoundedButton BotonRojo(string texto)
        {
            RoundedButton buttonRojo = BotonPrincipal(texto);
            buttonRojo.BackColor = Theme.Bloqueada;
            return buttonRojo;
        }

        // Botón blanco con borde ("Cancelar", "Exportar CSV")
        public static BotonBlanco BotonSecundario(string texto)
        {
            BotonBlanco buttonSecundario = new BotonBlanco();
            buttonSecundario.Text = texto;
            int ancho = TextRenderer.MeasureText(texto, buttonSecundario.Font).Width + 40;
            buttonSecundario.Size = new Size(ancho, 40);
            return buttonSecundario;
        }

        // Botón de filtro con flechita ("Prioridad: Todas ▾")
        public static BotonBlanco BotonFiltro(string texto)
        {
            BotonBlanco buttonFiltro = new BotonBlanco();
            buttonFiltro.Font = Theme.BodyBold(13);
            buttonFiltro.Radius = 8;
            CambiarTextoFiltro(buttonFiltro, texto);
            buttonFiltro.Height = 36;
            return buttonFiltro;
        }

        public static void CambiarTextoFiltro(BotonBlanco buttonFiltro, string texto)
        {
            buttonFiltro.Text = texto + " ▾";
            buttonFiltro.Width = TextRenderer.MeasureText(buttonFiltro.Text, buttonFiltro.Font).Width + 28;
        }

        // Texto azul que se puede pulsar ("+ Asignar usuario", "Ver todos →")
        public static LinkLabel Enlace(string texto, Color color)
        {
            LinkLabel linkLabelEnlace = new LinkLabel();
            linkLabelEnlace.Text = texto;
            linkLabelEnlace.AutoSize = true;
            linkLabelEnlace.Font = Theme.BodyBold(13);
            linkLabelEnlace.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabelEnlace.LinkColor = color;
            linkLabelEnlace.ActiveLinkColor = color;
            linkLabelEnlace.BackColor = Color.Transparent;
            return linkLabelEnlace;
        }

        // Etiqueta pequeña gris encima de un campo ("Nombre *")
        public static Label Etiqueta(string texto, int x, int y)
        {
            return Texto(texto, Theme.Body(13), Theme.TextMuted, x, y);
        }

        // Línea gris horizontal para separar
        public static Panel Separador(int x, int y, int ancho)
        {
            Panel panelLinea = new Panel();
            panelLinea.BackColor = Theme.Border;
            panelLinea.SetBounds(x, y, ancho, 1);
            return panelLinea;
        }

        // Esta parte es de información externa que no sale en los vídeos
        // (Control.TopLevelControl: la ventana de verdad que contiene un control)
        // Por qué: las pantallas son formularios metidos en un panel (TopLevel = false) y FindForm() las devuelve
        // a ellas mismas; los MessageBox y los diálogos tienen que salir encima de la ventana principal (FormPrincipal)
        // La ventana principal donde está metida una pantalla (o null si todavía no está en ninguna)
        public static IWin32Window VentanaDe(Control control)
        {
            return control.TopLevelControl;
        }

        // Muestra en una ventana de mensaje el último error que ha devuelto la API.
        // Los errores de la API ya traen un mensaje pensado para el usuario.
        public static void MostrarError(IWin32Window ventana)
        {
            MessageBox.Show(ventana, HttpClientApi.UltimoError, "Proyectada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Muestra el aviso del catch (Exception ex) de las llamadas a la API:
        // "no se puede conectar" si la API no responde y, si no, "Error inesperado" con el mensaje
        public static void MostrarErrorInesperado(IWin32Window ventana, Exception ex)
        {
            MessageBox.Show(ventana, HttpClientApi.MensajeErrorInesperado(ex), "Proyectada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Muestra un aviso sin icono de error
        public static void Avisar(IWin32Window ventana, string mensaje)
        {
            MessageBox.Show(ventana, mensaje, "Proyectada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
