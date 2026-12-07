using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Forms.Dialogos;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Vistas
{
    public class FilaResponsable
    {
        public int IdUsuario;
        public string Nombre;
        public string Apellidos;
        public CampoTexto panelCampoHoras;
    }
}
