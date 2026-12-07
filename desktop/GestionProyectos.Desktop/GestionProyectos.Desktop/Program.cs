using System;
using System.Windows.Forms;
using GestionProyectos.Desktop.Forms;

namespace GestionProyectos.Desktop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Si el usuario pulsa "Salir" en el menú lateral, se vuelve al login
            bool otraVez = true;
            while (otraVez)
            {
                otraVez = false;
                bool entrar = false;
                FormLogin login = new FormLogin();
                entrar = login.ShowDialog() == DialogResult.OK;
                login.Dispose();

                // Si se cierra el login sin entrar, el bucle acaba y la aplicación también
                if (entrar)
                {
                    FormPrincipal principal = new FormPrincipal();
                    Application.Run(principal);
                    otraVez = principal.CerroSesion;
                    principal.Dispose();
                }
            }
        }
    }
}
