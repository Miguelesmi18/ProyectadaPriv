namespace GestionProyectos.Desktop.Forms.Dialogos
{
    partial class FormConfirmar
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
            this.controlIcono = new GestionProyectos.Desktop.Forms.Dialogos.IconoAviso();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.labelTexto = new System.Windows.Forms.Label();
            this.buttonCancelar = new GestionProyectos.Desktop.UI.BotonBlanco();
            this.buttonAceptar = new GestionProyectos.Desktop.UI.RoundedButton();
            this.SuspendLayout();
            //
            // controlIcono
            //
            this.controlIcono.Location = new System.Drawing.Point(196, 24);
            this.controlIcono.Name = "controlIcono";
            this.controlIcono.Size = new System.Drawing.Size(48, 48);
            this.controlIcono.TabIndex = 0;
            //
            // labelTitulo
            //
            this.labelTitulo.BackColor = System.Drawing.Color.Transparent;
            this.labelTitulo.Location = new System.Drawing.Point(24, 90);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(392, 30);
            this.labelTitulo.TabIndex = 1;
            this.labelTitulo.Text = "¿Pregunta?";
            this.labelTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // labelTexto
            //
            this.labelTexto.BackColor = System.Drawing.Color.Transparent;
            this.labelTexto.Location = new System.Drawing.Point(24, 130);
            this.labelTexto.Name = "labelTexto";
            this.labelTexto.Size = new System.Drawing.Size(392, 40);
            this.labelTexto.TabIndex = 2;
            this.labelTexto.Text = "Explicación";
            this.labelTexto.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // buttonCancelar
            //
            this.buttonCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancelar.Location = new System.Drawing.Point(24, 188);
            this.buttonCancelar.Name = "buttonCancelar";
            this.buttonCancelar.Size = new System.Drawing.Size(190, 40);
            this.buttonCancelar.TabIndex = 3;
            this.buttonCancelar.Text = "Cancelar";
            //
            // buttonAceptar
            //
            this.buttonAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonAceptar.Location = new System.Drawing.Point(226, 188);
            this.buttonAceptar.Name = "buttonAceptar";
            this.buttonAceptar.Size = new System.Drawing.Size(190, 40);
            this.buttonAceptar.TabIndex = 4;
            this.buttonAceptar.Text = "Aceptar";
            //
            // FormConfirmar
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.buttonCancelar;
            this.ClientSize = new System.Drawing.Size(440, 252);
            this.Controls.Add(this.controlIcono);
            this.Controls.Add(this.labelTitulo);
            this.Controls.Add(this.labelTexto);
            this.Controls.Add(this.buttonCancelar);
            this.Controls.Add(this.buttonAceptar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "FormConfirmar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);

        }

        #endregion

        private GestionProyectos.Desktop.Forms.Dialogos.IconoAviso controlIcono;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Label labelTexto;
        private GestionProyectos.Desktop.UI.BotonBlanco buttonCancelar;
        private GestionProyectos.Desktop.UI.RoundedButton buttonAceptar;
    }
}
