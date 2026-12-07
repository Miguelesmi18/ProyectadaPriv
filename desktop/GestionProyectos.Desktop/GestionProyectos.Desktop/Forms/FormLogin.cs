using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms
{
    // Esta parte es de información externa que no sale en los vídeos
    // (File.Exists, File.ReadAllText, File.WriteAllText y File.Delete para recordar el último usuario del login)
    // Por qué: la casilla «Recordarme» guarda el último nombre de usuario en recordar.txt para la próxima vez que se abra la app
    // Ventana de inicio de sesión. Hecha con el diseñador de Visual Studio, como FormSubtarea:
    // los controles están en FormLogin.Designer.cs. Aquí, después de InitializeComponent(),
    // se ponen las fuentes y los colores del manual de identidad y se colocan los bloques.
    public partial class FormLogin : Form
    {
        // Archivo de texto donde se guarda el último usuario si se marca «Recordarme».
        // Está en la misma carpeta que el .exe (bin\Debug). Solo guarda el NOMBRE de usuario:
        // la contraseña nunca se guarda en el ordenador.
        private string rutaRecordar = Application.StartupPath + "\\recordar.txt";

        // En el diseñador están, entre otras cosas, AcceptButton = buttonEntrar (Enter = pulsar «Entrar»)
        // y labelError.MaximumSize de 357 de ancho (el error salta de línea si es largo).
        public FormLogin()
        {
            InitializeComponent();
            AplicarTema();

            // Se borra el error al volver a escribir
            // (son las cajas de dentro de los campos redondeados, por eso no van en el diseñador)
            panelUsuario.textBoxInner.TextChanged += Campo_TextChanged;
            panelPassword.textBoxInner.TextChanged += Campo_TextChanged;

            Distribuir();
        }

        // Colores y fuentes del manual de identidad (clase Theme)
        private void AplicarTema()
        {
            BackColor = Theme.Background;

            // Lado izquierdo (azul)
            panelIzq.BackColor = Theme.Primary;
            labelMarca.Font = Theme.Heading(44);
            labelLema.Font = Theme.Body(18);
            labelLema.ForeColor = Theme.Accent;

            // Lado derecho (formulario)
            panelDer.BackColor = Theme.Background;
            panelContenido.BackColor = Theme.Background;
            labelTitulo.Font = Theme.Heading(38);
            labelTitulo.ForeColor = Theme.Text;
            labelSubtitulo.Font = Theme.Body(15);
            labelSubtitulo.ForeColor = Theme.TextMuted;
            labelUsuario.Font = Theme.Body(13);
            labelUsuario.ForeColor = Theme.TextMuted;
            labelPassword.Font = Theme.Body(13);
            labelPassword.ForeColor = Theme.TextMuted;
            checkBoxRecordar.Font = Theme.Body(13);
            checkBoxRecordar.ForeColor = Theme.TextMuted;
            labelSinAcceso.Font = Theme.Body(13);
            labelSinAcceso.ForeColor = Theme.TextMuted;
            labelSinAcceso.Location = new Point(385 - labelSinAcceso.PreferredWidth, 273);   // pegado a la derecha
            buttonEntrar.Font = Theme.Body(14, FontStyle.Bold);

            // Aviso de error (oculto hasta que haga falta)
            panelError.FillColor = Theme.ErrorBg;
            labelError.Font = Theme.Body(13);
            labelError.ForeColor = Theme.ErrorText;
            labelError.BackColor = Theme.ErrorBg;
        }

        // ---------- Recordarme ----------

        // Al abrir la ventana: si hay un usuario guardado, lo escribimos y marcamos la casilla
        private void FormLogin_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(rutaRecordar))
                {
                    string guardado = File.ReadAllText(rutaRecordar).Trim();
                    if (guardado != "")
                    {
                        panelUsuario.Value = guardado;
                        checkBoxRecordar.Checked = true;
                    }
                }
            }
            catch (Exception)
            {
                // Si no se puede leer el archivo, simplemente no se rellena nada
            }
        }

        // Cuando ya se ve la ventana: el cursor va a la contraseña si el usuario ya está escrito
        private void FormLogin_Shown(object sender, EventArgs e)
        {
            if (panelUsuario.Value != "")
            {
                panelPassword.textBoxInner.Focus();
            }
            else
            {
                panelUsuario.textBoxInner.Focus();
            }
        }

        // Después de entrar bien: si la casilla está marcada guardamos el usuario;
        // si no, borramos el archivo para que no se recuerde
        private void GuardarRecordar(string usuario)
        {
            try
            {
                if (checkBoxRecordar.Checked)
                {
                    File.WriteAllText(rutaRecordar, usuario);
                }
                else if (File.Exists(rutaRecordar))
                {
                    File.Delete(rutaRecordar);
                }
            }
            catch (Exception)
            {
                // Si no se puede guardar, no pasa nada: se entra igual
            }
        }

        // Al escribir en usuario o contraseña se borra el aviso de error
        private void Campo_TextChanged(object sender, EventArgs e)
        {
            OcultarError();
        }

        // ---------- Colocar todo según el tamaño de la ventana ----------
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Distribuir();
        }

        private void Distribuir()
        {
            int anchoIzq = (int)(ClientSize.Width * 0.43);
            panelIzq.SetBounds(0, 0, anchoIzq, ClientSize.Height);
            panelDer.SetBounds(anchoIzq, 0, ClientSize.Width - anchoIzq, ClientSize.Height);

            // Bloque centrado del lado azul: logo + marca + lema
            int total = controlLogo.Height + 28 + labelMarca.Height + 12 + labelLema.Height;
            int y = (panelIzq.Height - total) / 2;
            controlLogo.Location = new Point((anchoIzq - controlLogo.Width) / 2, y);
            labelMarca.Location = new Point((anchoIzq - labelMarca.Width) / 2, y + controlLogo.Height + 28);
            labelLema.Location = new Point((anchoIzq - labelLema.Width) / 2, labelMarca.Bottom + 12);

            // Formulario centrado en el lado claro
            panelContenido.Location = new Point((panelDer.Width - panelContenido.Width) / 2,
                                           (panelDer.Height - panelContenido.Height) / 2);
        }

        // ---------- Lógica ----------
        // POST /api/auth/login con cliente = ESCRITORIO. La API compara el hash BCrypt
        // y devuelve el token JWT. Si el usuario es TÉCNICO responde 403.
        private async void Entrar(object sender, EventArgs e)
        {
            string usuario = panelUsuario.Value.Trim();
            string password = panelPassword.Value;

            if (usuario.Length == 0 || password.Length == 0)
            {
                MostrarError("Introduce usuario y contraseña");
            }
            else
            {
                buttonEntrar.Enabled = false;
                buttonEntrar.Text = "Entrando…";
                try
                {
                    Sesion sesion = await HttpClientAuth.LoginAsync(usuario, password);
                    if (sesion != null)
                    {
                        GuardarRecordar(usuario);
                        DialogResult = DialogResult.OK;  // login correcto: se cierra y Program abre FormPrincipal
                    }
                    else
                    {
                        // 401: "Usuario o contraseña incorrectos" (mensaje genérico de la API)
                        // 403: técnico intentando entrar en el escritorio
                        string mensaje = HttpClientApi.UltimoError;
                        if (HttpClientApi.UltimoCodigo == HttpStatusCode.Forbidden)
                        {
                            mensaje = "Solo los administradores pueden entrar en el escritorio.";
                        }
                        MostrarFalloLogin(mensaje);
                    }
                }
                catch (Exception ex)
                {
                    // La API no responde
                    MostrarFalloLogin(HttpClientApi.MensajeErrorInesperado(ex));
                }
                finally
                {
                    buttonEntrar.Enabled = true;
                    buttonEntrar.Text = "Entrar";
                }
            }
        }

        // El login no ha ido bien: se vacía la contraseña y se enseña el motivo
        private void MostrarFalloLogin(string mensaje)
        {
            panelPassword.Value = "";      // primero se vacía (esto oculta el error)...
            MostrarError(mensaje);       // ...y luego se muestra
            panelPassword.textBoxInner.Focus();
        }

        private void MostrarError(string mensaje)
        {
            labelError.Text = mensaje;
            panelError.Height = labelError.Height + 22;
            labelError.Location = new Point(14, (panelError.Height - labelError.Height) / 2);
            panelError.Visible = true;
        }

        private void OcultarError()
        {
            panelError.Visible = false;
        }
    }
}
