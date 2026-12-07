using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Esta parte es de información externa que no sale en los vídeos
    // (CultureInfo.InvariantCulture con decimal.TryParse para leer el coste por hora)
    // Por qué: leer el coste por hora con punto decimal aunque Windows esté en castellano (la coma se cambia antes por punto)
    // D04 · Nuevo usuario  (POST /api/usuarios)
    // D12 · Editar usuario (PUT /api/usuarios/{id})
    // Es la misma ventana: si "usuario" es null se crea uno nuevo; si no, se edita.
    public class FormUsuario : FormDialogo
    {
        private Usuario original;   // null si es un usuario nuevo

        private CampoTexto panelNombre;
        private CampoTexto panelApellidos;
        private CampoTexto panelUsuario;
        private CampoTexto panelCoste;
        private CampoTexto panelEmail;
        private CampoTexto panelPassword;   // solo al crear
        private CampoTexto panelRepetir;    // solo al crear
        private CheckBox checkBoxActivo;       // solo al editar un usuario dado de baja
        private OpcionRol controlOpcionAdmin;
        private OpcionRol controlOpcionTecnico;
        private RoundedPanel panelNota;
        private Aviso controlAvisoPassword = new Aviso();

        public FormUsuario(Usuario usuario)
            : base(TituloDe(usuario), 600, 700, TextoBotonDe(usuario))
        {
            original = usuario;
            int columna2 = 280;
            int anchoCampo = 264;
            int anchoTotal = panelContenido.Width;

            PonerEtiqueta("Nombre *", 0, 0);
            panelNombre = PonerCampo(0, 22, anchoCampo, "Ej. Carlos");
            PonerEtiqueta("Apellidos *", columna2, 0);
            panelApellidos = PonerCampo(columna2, 22, anchoCampo, "Ej. Moreno López");

            PonerEtiqueta("Nombre de usuario *", 0, 82);
            panelUsuario = PonerCampo(0, 104, anchoCampo, "Ej. cmoreno");
            PonerEtiqueta("Coste por hora (€) *", columna2, 82);
            panelCoste = PonerCampo(columna2, 104, anchoCampo, "Ej. 25");

            PonerEtiqueta("Email (opcional)", 0, 164);
            panelEmail = PonerCampo(0, 186, anchoTotal, "Para avisos; no sirve para entrar");

            if (usuario == null)
            {
                PonerContrasenas(columna2, anchoCampo);
            }
            else
            {
                PonerRestablecer(usuario);
            }

            // Las dos opciones de rol, una debajo de otra
            PonerEtiqueta("Rol *", 0, 314);
            controlOpcionAdmin = new OpcionRol("Administrador", "Entra en el escritorio y gestiona todo. En el móvil solo consulta.");
            controlOpcionAdmin.SetBounds(0, 340, anchoTotal, 50);
            controlOpcionAdmin.Click += controlOpcionAdmin_Click;
            controlOpcionTecnico = new OpcionRol("Técnico", "Entra solo en la app móvil: ve sus tareas, cambia su estado y registra horas.");
            controlOpcionTecnico.SetBounds(0, 400, anchoTotal, 50);
            controlOpcionTecnico.Click += controlOpcionTecnico_Click;
            panelContenido.Controls.Add(controlOpcionAdmin);
            panelContenido.Controls.Add(controlOpcionTecnico);

            if (usuario == null)
            {
                panelNota = PonerNota("🔒 Al guardar se genera el hash BCrypt de la contraseña. La app nunca almacena ni envía la contraseña en claro.", 466);
            }
            else
            {
                panelNota = PonerNota("🔒 Restablecer genera una contraseña temporal, guarda solo su hash BCrypt y la muestra una única vez para comunicársela al técnico. En la app móvil no existe «olvidé mi contraseña».", 466);
            }

            // Si estamos editando, rellenamos los campos con los datos del usuario
            if (usuario == null)
            {
                ElegirRol(false);   // por defecto, técnico
            }
            else
            {
                usuarioToForm(usuario);
            }
        }

        // Pasa los datos del usuario a los controles (REGLA-0486-034)
        private void usuarioToForm(Usuario usuario)
        {
            panelNombre.Valor = usuario.Nombre;
            panelApellidos.Valor = usuario.Apellidos;
            panelUsuario.Valor = usuario.NombreUsuario;
            panelCoste.Valor = usuario.CosteHora.ToString("0.##");
            if (usuario.Email != null)
            {
                panelEmail.Valor = usuario.Email;
            }
            ElegirRol(usuario.EsAdmin());
        }

        // Crea un usuario con lo que hay en los controles (REGLA-0486-034).
        // Si el coste no es un número, CosteHora queda en -1 para que Aceptar() lo avise.
        private Usuario FormToUsuario()
        {
            Usuario u = new Usuario();
            u.Nombre = panelNombre.Valor.Trim();
            u.Apellidos = panelApellidos.Valor.Trim();
            u.NombreUsuario = panelUsuario.Valor.Trim();
            u.Email = panelEmail.Valor.Trim();
            if (u.Email == "")
            {
                u.Email = null;   // el email es opcional
            }

            // El coste se puede escribir con coma o con punto: 25,5 o 25.5
            decimal coste;
            string textoCoste = panelCoste.Valor.Trim().Replace(',', '.');
            bool esNumero = decimal.TryParse(textoCoste, NumberStyles.Number, CultureInfo.InvariantCulture, out coste);
            if (esNumero)
            {
                u.CosteHora = coste;
            }
            else
            {
                u.CosteHora = -1;
            }

            u.Rol = "TECNICO";
            if (controlOpcionAdmin.Seleccionada)
            {
                u.Rol = "ADMIN";
            }

            u.Activo = true;
            if (original != null)
            {
                u.Activo = original.Activo;
                if (checkBoxActivo != null && checkBoxActivo.Checked)
                {
                    u.Activo = true;
                }
            }
            return u;
        }

        private static string TituloDe(Usuario usuario)
        {
            if (usuario == null)
            {
                return "Nuevo usuario";
            }
            return "Editar usuario";
        }

        private static string TextoBotonDe(Usuario usuario)
        {
            if (usuario == null)
            {
                return "Crear usuario";
            }
            return "Guardar cambios";
        }

        // Campos de contraseña (solo al crear)
        private void PonerContrasenas(int columna2, int anchoCampo)
        {
            PonerEtiqueta("Contraseña *", 0, 246);
            panelPassword = PonerCampo(0, 268, anchoCampo, "Mínimo 8 caracteres");
            panelPassword.EsContrasena = true;
            PonerEtiqueta("Repetir contraseña *", columna2, 246);
            panelRepetir = PonerCampo(columna2, 268, anchoCampo, "••••••••");
            panelRepetir.EsContrasena = true;
        }

        // Botón "Restablecer contraseña" (solo al editar)
        private void PonerRestablecer(Usuario usuario)
        {
            PonerEtiqueta("Contraseña", 0, 246);
            BotonBlanco buttonRestablecer = Ui.BotonSecundario("🔑 Restablecer contraseña");
            buttonRestablecer.Location = new Point(0, 268);
            buttonRestablecer.Click += buttonRestablecer_Click;
            panelContenido.Controls.Add(buttonRestablecer);

            Label labelAlta = Ui.Texto("Fecha de alta: " + Formato.Fecha(usuario.FechaAlta), Theme.Body(13), Theme.TextMuted, buttonRestablecer.Right + 14, 279);
            panelContenido.Controls.Add(labelAlta);

            // Si el usuario está dado de baja, se puede volver a activar desde aquí
            if (!usuario.Activo)
            {
                checkBoxActivo = new CheckBox();
                checkBoxActivo.Text = "Reactivar usuario";
                checkBoxActivo.Font = Theme.Body(13);
                checkBoxActivo.AutoSize = true;
                checkBoxActivo.Location = new Point(labelAlta.Right + 20, 278);
                panelContenido.Controls.Add(checkBoxActivo);
            }
        }

        // ---------- Elegir rol ----------
        private void controlOpcionAdmin_Click(object sender, EventArgs e)
        {
            ElegirRol(true);
        }

        private void controlOpcionTecnico_Click(object sender, EventArgs e)
        {
            ElegirRol(false);
        }

        private void ElegirRol(bool esAdmin)
        {
            controlOpcionAdmin.Seleccionada = esAdmin;
            controlOpcionTecnico.Seleccionada = !esAdmin;

            // Un ADMIN no imputa horas, así que su coste por hora es 0.
            // Si se vuelve a elegir Técnico, se vacía el 0 para obligar a escribir su coste.
            if (esAdmin)
            {
                panelCoste.Valor = "0";
            }
            else if (panelCoste.Valor == "0")
            {
                panelCoste.Valor = "";
            }
            panelCoste.textBoxCaja.Enabled = !esAdmin;
        }

        // ---------- Guardar ----------
        protected override async Task<bool> Aceptar()
        {
            Usuario datos = FormToUsuario();
            string nombre = datos.Nombre;
            string apellidos = datos.Apellidos;
            string usuario = datos.NombreUsuario;
            string email = datos.Email;

            if (nombre == "" || apellidos == "" || usuario == "")
            {
                Ui.Avisar(this, "Rellena los campos obligatorios (*)");
                return false;
            }

            if (usuario.Contains(" "))
            {
                Ui.Avisar(this, "El nombre de usuario no puede tener espacios");
                return false;
            }

            if (email != null && !email.Contains("@"))
            {
                Ui.Avisar(this, "El email no es correcto (le falta la @)");
                return false;
            }

            // FormToUsuario() deja el coste en -1 si no es un número
            decimal coste = datos.CosteHora;
            if (coste < 0)
            {
                Ui.Avisar(this, "El coste por hora tiene que ser un número igual o mayor que 0");
                return false;
            }

            string rol = datos.Rol;

            // Un técnico imputa horas: con coste 0 los informes de coste saldrían mal
            if (rol == "TECNICO" && coste == 0)
            {
                Ui.Avisar(this, "Un técnico necesita un coste por hora mayor que 0");
                return false;
            }

            // El administrador conectado no puede quitarse a sí mismo el rol ADMIN
            if (original != null && Sesion.Actual != null
                && original.IdUsuario == Sesion.Actual.IdUsuario && rol != "ADMIN")
            {
                Ui.Avisar(this, "No puedes quitarte a ti mismo el rol de administrador");
                return false;
            }

            bool correcto = false;
            if (original == null)
            {
                // Nuevo usuario: comprobamos las contraseñas
                if (panelPassword.Valor.Length < 8)
                {
                    Ui.Avisar(this, "La contraseña tiene que tener al menos 8 caracteres");
                    return false;
                }
                if (panelPassword.Valor != panelRepetir.Valor)
                {
                    Ui.Avisar(this, "Las contraseñas no coinciden");
                    return false;
                }
                HttpStatusCode codigo = await HttpClientUsuarios.PostUsuarioAsync(usuario, nombre, apellidos, email, panelPassword.Valor, rol, coste);
                if (codigo == HttpStatusCode.Created)
                {
                    correcto = true;
                }
            }
            else
            {
                bool activo = datos.Activo;

                // Si se hace ADMIN a un técnico con proyectos, la API responde 409
                // con un mensaje que explica el problema (y la ventana sigue abierta)
                HttpStatusCode codigo = await HttpClientUsuarios.PutUsuarioAsync(original.IdUsuario, usuario, nombre, apellidos, email, rol, coste, activo);
                if (codigo == HttpStatusCode.OK)
                {
                    correcto = true;
                }
            }

            if (!correcto)
            {
                Ui.MostrarError(this);   // la ventana sigue abierta
            }
            return correcto;
        }

        // ---------- Restablecer contraseña ----------
        private async void buttonRestablecer_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(this,
                "Se generará una contraseña temporal para " + original.NombreCompleto() +
                " y la actual dejará de funcionar. ¿Continuar?",
                "Restablecer contraseña", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    string temporal = await HttpClientUsuarios.PostRestablecerPasswordAsync(original.IdUsuario);
                    if (temporal != null)
                    {
                        // 1) PRIMERO se enseña: la API ya la ha cambiado y no se puede volver a ver
                        controlAvisoPassword.Poner("Contraseña restablecida", "Temporal: " + temporal + " · se muestra una sola vez");
                        controlAvisoPassword.Location = new Point(panelContenido.Left, panelContenido.Top + panelNota.Top);
                        Controls.Add(controlAvisoPassword);
                        controlAvisoPassword.BringToFront();

                        // 2) Después se intenta copiar. Si el portapapeles falla, no pasa nada:
                        //    la contraseña ya está en pantalla.
                        try
                        {
                            Clipboard.SetText(temporal);
                        }
                        catch (Exception)
                        {
                            Ui.Avisar(this, "No se ha podido copiar. Apunta la contraseña: " + temporal);
                        }
                    }
                    else
                    {
                        Ui.MostrarError(this);
                    }
                }
                catch (Exception ex)
                {
                    Ui.MostrarErrorInesperado(this, ex);
                }
            }
        }

    }
}
