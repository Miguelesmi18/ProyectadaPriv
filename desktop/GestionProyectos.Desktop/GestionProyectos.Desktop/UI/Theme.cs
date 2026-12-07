using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace GestionProyectos.Desktop.UI
{
    // Colores y tipografías del Manual de identidad de PROYECTADA.
    // Si hay que cambiar un color, se cambia aquí y cambia en toda la app.
    public static class Theme
    {
        // ---- Colores de la marca ----
        public static Color Primary = ColorTranslator.FromHtml("#3D5AFE");       // Azul Proyecta
        public static Color PrimaryDark = ColorTranslator.FromHtml("#2F49D6");   // azul al pasar el ratón
        public static Color PrimarySoft = ColorTranslator.FromHtml("#E8ECFF");   // azul muy clarito
        public static Color Accent = ColorTranslator.FromHtml("#FFB547");        // Ámbar Impulso

        // ---- Fondos, bordes y textos ----
        public static Color Background = ColorTranslator.FromHtml("#F4F4F8");    // fondo de las pantallas
        public static Color InputFill = ColorTranslator.FromHtml("#F3F4F8");     // fondo de los campos
        public static Color Border = ColorTranslator.FromHtml("#E3E3EE");        // bordes suaves
        public static Color Column = ColorTranslator.FromHtml("#ECECF2");        // columnas del tablero
        public static Color Text = ColorTranslator.FromHtml("#0A0A0A");          // Tinta
        public static Color TextMuted = ColorTranslator.FromHtml("#5B6070");     // Grafito
        public static Color Placeholder = ColorTranslator.FromHtml("#A0A4B0");   // texto de ayuda gris
        public static Color ErrorBg = ColorTranslator.FromHtml("#FDE7E7");
        public static Color ErrorText = ColorTranslator.FromHtml("#C0141C");
        public static Color Nota = ColorTranslator.FromHtml("#F3F4F8");          // cajas de información
        public static Color Oscuro = ColorTranslator.FromHtml("#0B0B0B");        // avisos negros

        // ---- Colores de los estados de una tarea ----
        public static Color PorHacer = ColorTranslator.FromHtml("#94A3B8");
        public static Color EnProgreso = ColorTranslator.FromHtml("#FFB547");
        public static Color EnRevision = ColorTranslator.FromHtml("#8B5CF6");
        public static Color Hecho = ColorTranslator.FromHtml("#22C55E");
        public static Color Bloqueada = ColorTranslator.FromHtml("#EF4444");

        // Color de un estado ("EN_PROGRESO" → ámbar)
        public static Color ColorEstado(string estado)
        {
            if (estado == "EN_PROGRESO")
            {
                return EnProgreso;
            }
            if (estado == "EN_REVISION")
            {
                return EnRevision;
            }
            if (estado == "HECHO")
            {
                return Hecho;
            }
            if (estado == "BLOQUEADA")
            {
                return Bloqueada;
            }
            return PorHacer;
        }

        // Color del texto de la píldora de un estado (un poco más oscuro que el punto)
        public static Color TextoPildora(string estado)
        {
            if (estado == "EN_PROGRESO")
            {
                return ColorTranslator.FromHtml("#B26A00");
            }
            if (estado == "EN_REVISION")
            {
                return ColorTranslator.FromHtml("#6D3FD8");
            }
            if (estado == "HECHO")
            {
                return ColorTranslator.FromHtml("#15803D");
            }
            if (estado == "BLOQUEADA")
            {
                return ColorTranslator.FromHtml("#C0141C");
            }
            return ColorTranslator.FromHtml("#475569");
        }

        // Texto de un estado ("EN_PROGRESO" → "En progreso")
        public static string TextoEstado(string estado)
        {
            if (estado == "POR_HACER")
            {
                return "Por hacer";
            }
            if (estado == "EN_PROGRESO")
            {
                return "En progreso";
            }
            if (estado == "EN_REVISION")
            {
                return "En revisión";
            }
            if (estado == "HECHO")
            {
                return "Hecho";
            }
            if (estado == "BLOQUEADA")
            {
                return "Bloqueada";
            }
            return estado;
        }

        public static string TextoPrioridad(string prioridad)
        {
            if (prioridad == "ALTA")
            {
                return "Alta";
            }
            if (prioridad == "BAJA")
            {
                return "Baja";
            }
            return "Media";
        }

        // Versión muy clarita de un color (para el fondo de las píldoras)
        public static Color Suave(Color c)
        {
            int r = 255 - (255 - c.R) / 5;
            int g = 255 - (255 - c.G) / 5;
            int b = 255 - (255 - c.B) / 5;
            return Color.FromArgb(r, g, b);
        }

        // ---- Tipografías ----
        // Montserrat para los títulos e Inter para el resto.
        // Si el ordenador no las tiene instaladas, se usa Segoe UI.
        public static Font Heading(float tamano)
        {
            return CrearFuente("Montserrat", tamano, FontStyle.Bold);
        }

        public static Font Body(float tamano)
        {
            return CrearFuente("Inter", tamano, FontStyle.Regular);
        }

        public static Font BodyBold(float tamano)
        {
            return CrearFuente("Inter", tamano, FontStyle.Bold);
        }

        // Inter con el estilo que se quiera (lo usa la pantalla de login)
        public static Font Body(float tamano, FontStyle estilo)
        {
            return CrearFuente("Inter", tamano, estilo);
        }

        private static bool fuentesRevisadas = false;
        private static bool hayMontserrat = false;
        private static bool hayInter = false;

        private static Font CrearFuente(string nombre, float tamano, FontStyle estilo)
        {
            // Miramos una sola vez si la fuente está instalada (mirarlo siempre es lento)
            if (!fuentesRevisadas)
            {
                fuentesRevisadas = true;
                // Esta parte es de información externa que no sale en los vídeos
                // Por qué: usar Montserrat e Inter (manual de identidad) si están instaladas y, si no, Segoe UI
                InstalledFontCollection fuentes = new InstalledFontCollection();
                for (int i = 0; i < fuentes.Families.Length; i++)
                {
                    FontFamily familia = fuentes.Families[i];
                    if (familia.Name == "Montserrat")
                    {
                        hayMontserrat = true;
                    }
                    if (familia.Name == "Inter")
                    {
                        hayInter = true;
                    }
                }
            }

            string nombreFinal = "Segoe UI";
            if (nombre == "Montserrat" && hayMontserrat)
            {
                nombreFinal = "Montserrat";
            }
            if (nombre == "Inter" && hayInter)
            {
                nombreFinal = "Inter";
            }

            // GraphicsUnit.Pixel: el tamaño es en píxeles, igual que en Figma
            return new Font(nombreFinal, tamano, estilo, GraphicsUnit.Pixel);
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // (GraphicsPath para las esquinas redondeadas)
    // Por qué: Graphics no tiene un método para rectángulos redondeados, y lo usan todos los controles redondeados
    // Ayuda para dibujar rectángulos con las esquinas redondeadas
    public static class Gfx
    {
        public static GraphicsPath RoundedRect(Rectangle r, int radio)
        {
            GraphicsPath camino = new GraphicsPath();
            if (radio <= 0)
            {
                camino.AddRectangle(r);
                return camino;
            }
            int d = radio * 2;
            camino.AddArc(r.X, r.Y, d, d, 180, 90);                   // esquina de arriba a la izquierda
            camino.AddArc(r.Right - d, r.Y, d, d, 270, 90);           // arriba a la derecha
            camino.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);    // abajo a la derecha
            camino.AddArc(r.X, r.Bottom - d, d, d, 90, 90);           // abajo a la izquierda
            camino.CloseFigure();
            return camino;
        }
    }
}
