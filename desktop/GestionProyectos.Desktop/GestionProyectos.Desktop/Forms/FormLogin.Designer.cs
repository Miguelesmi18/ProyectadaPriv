namespace GestionProyectos.Desktop.Forms
{
    partial class FormLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelIzq = new System.Windows.Forms.Panel();
            this.controlLogo = new GestionProyectos.Desktop.UI.LogoControl();
            this.labelMarca = new System.Windows.Forms.Label();
            this.labelLema = new System.Windows.Forms.Label();
            this.panelDer = new System.Windows.Forms.Panel();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.labelSubtitulo = new System.Windows.Forms.Label();
            this.labelUsuario = new System.Windows.Forms.Label();
            this.panelUsuario = new GestionProyectos.Desktop.UI.RoundedTextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.panelPassword = new GestionProyectos.Desktop.UI.RoundedTextBox();
            this.checkBoxRecordar = new System.Windows.Forms.CheckBox();
            this.labelSinAcceso = new System.Windows.Forms.Label();
            this.buttonEntrar = new GestionProyectos.Desktop.UI.RoundedButton();
            this.panelError = new GestionProyectos.Desktop.UI.RoundedPanel();
            this.labelError = new System.Windows.Forms.Label();
            this.panelIzq.SuspendLayout();
            this.panelDer.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.panelError.SuspendLayout();
            this.SuspendLayout();
            //
            // panelIzq
            //
            this.panelIzq.Controls.Add(this.controlLogo);
            this.panelIzq.Controls.Add(this.labelMarca);
            this.panelIzq.Controls.Add(this.labelLema);
            this.panelIzq.Location = new System.Drawing.Point(0, 0);
            this.panelIzq.Name = "panelIzq";
            this.panelIzq.Size = new System.Drawing.Size(473, 700);
            this.panelIzq.TabIndex = 1;
            //
            // controlLogo
            //
            this.controlLogo.Location = new System.Drawing.Point(181, 220);
            this.controlLogo.Name = "controlLogo";
            this.controlLogo.Size = new System.Drawing.Size(110, 112);
            this.controlLogo.TabIndex = 0;
            //
            // labelMarca
            //
            this.labelMarca.AutoSize = true;
            this.labelMarca.ForeColor = System.Drawing.Color.White;
            this.labelMarca.Location = new System.Drawing.Point(90, 360);
            this.labelMarca.Name = "labelMarca";
            this.labelMarca.TabIndex = 1;
            this.labelMarca.Text = "PROYECTADA";
            //
            // labelLema
            //
            this.labelLema.AutoSize = true;
            this.labelLema.Location = new System.Drawing.Point(110, 440);
            this.labelLema.Name = "labelLema";
            this.labelLema.TabIndex = 2;
            this.labelLema.Text = "Organiza. Colabora. Entrega.";
            //
            // panelDer
            //
            this.panelDer.Controls.Add(this.panelContenido);
            this.panelDer.Location = new System.Drawing.Point(473, 0);
            this.panelDer.Name = "panelDer";
            this.panelDer.Size = new System.Drawing.Size(627, 700);
            this.panelDer.TabIndex = 0;
            //
            // panelContenido
            //
            this.panelContenido.Controls.Add(this.labelTitulo);
            this.panelContenido.Controls.Add(this.labelSubtitulo);
            this.panelContenido.Controls.Add(this.labelUsuario);
            this.panelContenido.Controls.Add(this.panelUsuario);
            this.panelContenido.Controls.Add(this.labelPassword);
            this.panelContenido.Controls.Add(this.panelPassword);
            this.panelContenido.Controls.Add(this.checkBoxRecordar);
            this.panelContenido.Controls.Add(this.labelSinAcceso);
            this.panelContenido.Controls.Add(this.buttonEntrar);
            this.panelContenido.Controls.Add(this.panelError);
            this.panelContenido.Location = new System.Drawing.Point(121, 145);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(385, 410);
            this.panelContenido.TabIndex = 0;
            //
            // labelTitulo
            //
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Location = new System.Drawing.Point(0, 0);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "Inicia sesión";
            //
            // labelSubtitulo
            //
            this.labelSubtitulo.AutoSize = true;
            this.labelSubtitulo.Location = new System.Drawing.Point(0, 66);
            this.labelSubtitulo.Name = "labelSubtitulo";
            this.labelSubtitulo.TabIndex = 1;
            this.labelSubtitulo.Text = "Panel de administración de proyectos";
            //
            // labelUsuario
            //
            this.labelUsuario.AutoSize = true;
            this.labelUsuario.Location = new System.Drawing.Point(0, 102);
            this.labelUsuario.Name = "labelUsuario";
            this.labelUsuario.TabIndex = 2;
            this.labelUsuario.Text = "Usuario";
            //
            // panelUsuario
            //
            this.panelUsuario.Location = new System.Drawing.Point(0, 124);
            this.panelUsuario.Name = "panelUsuario";
            this.panelUsuario.Size = new System.Drawing.Size(385, 42);
            this.panelUsuario.TabIndex = 3;
            //
            // labelPassword
            //
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(0, 186);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.TabIndex = 4;
            this.labelPassword.Text = "Contraseña";
            //
            // panelPassword
            //
            this.panelPassword.IsPassword = true;
            this.panelPassword.Location = new System.Drawing.Point(0, 208);
            this.panelPassword.Name = "panelPassword";
            this.panelPassword.Size = new System.Drawing.Size(385, 42);
            this.panelPassword.TabIndex = 5;
            //
            // checkBoxRecordar
            //
            this.checkBoxRecordar.AutoSize = true;
            this.checkBoxRecordar.Location = new System.Drawing.Point(0, 270);
            this.checkBoxRecordar.Name = "checkBoxRecordar";
            this.checkBoxRecordar.TabIndex = 6;
            this.checkBoxRecordar.Text = "Recordarme";
            //
            // labelSinAcceso
            //
            this.labelSinAcceso.AutoSize = true;
            this.labelSinAcceso.Location = new System.Drawing.Point(115, 273);
            this.labelSinAcceso.Name = "labelSinAcceso";
            this.labelSinAcceso.TabIndex = 7;
            this.labelSinAcceso.Text = "¿Sin acceso? Pídeselo a un administrador";
            //
            // buttonEntrar
            //
            this.buttonEntrar.Location = new System.Drawing.Point(0, 308);
            this.buttonEntrar.Name = "buttonEntrar";
            this.buttonEntrar.Size = new System.Drawing.Size(385, 42);
            this.buttonEntrar.TabIndex = 8;
            this.buttonEntrar.Text = "Entrar";
            this.buttonEntrar.Click += new System.EventHandler(this.Entrar);
            //
            // panelError
            //
            this.panelError.Controls.Add(this.labelError);
            this.panelError.Location = new System.Drawing.Point(0, 368);
            this.panelError.Name = "panelError";
            this.panelError.Radius = 8;
            this.panelError.Size = new System.Drawing.Size(385, 40);
            this.panelError.TabIndex = 9;
            this.panelError.Visible = false;
            //
            // labelError
            //
            this.labelError.AutoSize = true;
            this.labelError.Location = new System.Drawing.Point(0, 0);
            this.labelError.MaximumSize = new System.Drawing.Size(357, 0);
            this.labelError.Name = "labelError";
            this.labelError.TabIndex = 0;
            //
            // FormLogin
            //
            this.AcceptButton = this.buttonEntrar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelDer);
            this.Controls.Add(this.panelIzq);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Proyectada · Iniciar sesión";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.Shown += new System.EventHandler(this.FormLogin_Shown);
            this.panelIzq.ResumeLayout(false);
            this.panelIzq.PerformLayout();
            this.panelDer.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.panelError.ResumeLayout(false);
            this.panelError.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelIzq;
        private GestionProyectos.Desktop.UI.LogoControl controlLogo;
        private System.Windows.Forms.Label labelMarca;
        private System.Windows.Forms.Label labelLema;
        private System.Windows.Forms.Panel panelDer;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Label labelSubtitulo;
        private System.Windows.Forms.Label labelUsuario;
        private GestionProyectos.Desktop.UI.RoundedTextBox panelUsuario;
        private System.Windows.Forms.Label labelPassword;
        private GestionProyectos.Desktop.UI.RoundedTextBox panelPassword;
        private System.Windows.Forms.CheckBox checkBoxRecordar;
        private System.Windows.Forms.Label labelSinAcceso;
        private GestionProyectos.Desktop.UI.RoundedButton buttonEntrar;
        private GestionProyectos.Desktop.UI.RoundedPanel panelError;
        private System.Windows.Forms.Label labelError;
    }
}
