using System;
using System.Net;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionProyectos.Desktop.Models;
using GestionProyectos.Desktop.Services;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // D10 · Nuevo proyecto              (POST /api/proyectos)
    // D13 · Editar proyecto y miembros  (PUT /api/proyectos/{id})
    // Desde D13 también se puede eliminar el proyecto (D14).
    public class FormProyecto : FormDialogo
    {
        private Proyecto original;   // null si es un proyecto nuevo

        private CampoTexto panelNombre;
        private DateTimePicker dateTimePickerInicio;
        private DateTimePicker dateTimePickerFin;
        private CampoMultilinea panelDescripcion;
        private FlowLayoutPanel flowLayoutPanelChips = new FlowLayoutPanel();

        // Los técnicos que serán miembros del proyecto
        private List<Miembro> miembros = new List<Miembro>();

        // Datos para quien abrió la ventana
        public string NombreGuardado = "";
        public bool Eliminado = false;     // true si se ha pulsado "Eliminar proyecto"
        public bool Cancelado = false;     // true si no se borró porque tenía horas (pasa a CANCELADO)

        public FormProyecto(Proyecto proyecto)
            : base(TituloDe(proyecto), 600, 640, TextoBotonDe(proyecto))
        {
            original = proyecto;
            int anchoTotal = panelContenido.Width;
            int anchoFecha = (anchoTotal - 16) / 2;   // dos columnas con 16 px de separación
            int columna2 = anchoFecha + 16;

            PonerEtiqueta("Nombre del proyecto *", 0, 0);
            panelNombre = PonerCampo(0, 22, anchoTotal, "Ej. Tienda online cerámica");

            PonerEtiqueta("Fecha de inicio *", 0, 82);
            dateTimePickerInicio = new DateTimePicker();
            dateTimePickerInicio.Format = DateTimePickerFormat.Short;   // dd/mm/aaaa
            dateTimePickerInicio.Font = Theme.Body(14);
            dateTimePickerInicio.SetBounds(0, 104, anchoFecha, 42);
            PonerEtiqueta("Fecha de fin *", columna2, 82);
            dateTimePickerFin = new DateTimePicker();
            dateTimePickerFin.Format = DateTimePickerFormat.Short;
            dateTimePickerFin.Font = Theme.Body(14);
            dateTimePickerFin.SetBounds(columna2, 104, anchoFecha, 42);
            panelContenido.Controls.Add(dateTimePickerInicio);
            panelContenido.Controls.Add(dateTimePickerFin);

            PonerEtiqueta("Descripción", 0, 164);
            panelDescripcion = new CampoMultilinea();
            panelDescripcion.TextoAyuda = "Objetivo y alcance del proyecto…";
            panelDescripcion.SetBounds(0, 186, anchoTotal, 78);
            panelContenido.Controls.Add(panelDescripcion);

            PonerEtiqueta("Miembros del proyecto", 0, 282);
            flowLayoutPanelChips.SetBounds(0, 306, anchoTotal, 76);
            flowLayoutPanelChips.BackColor = Color.White;
            panelContenido.Controls.Add(flowLayoutPanelChips);

            if (proyecto == null)
            {
                PonerNota("ℹ La fecha de fin debe ser posterior a la de inicio. Solo se añaden técnicos como miembros; un técnico puede estar en varios proyectos.", 390);
            }
            else
            {
                PonerNota("ℹ PUT /proyectos/{id}. Si cambian las fechas, las tareas que queden fuera del rango se avisan en el cronograma. No se puede quitar a un miembro con tareas asignadas en el proyecto (409): antes hay que reasignarlas.", 390);
            }

            if (proyecto == null)
            {
                dateTimePickerInicio.Value = DateTime.Today;
                dateTimePickerFin.Value = DateTime.Today.AddMonths(1);   // un mes, para empezar
            }
            else
            {
                // Editar: rellenamos los campos con los datos del proyecto
                proyectoToForm(proyecto);

                // "🗑 Eliminar proyecto" abajo a la izquierda
                // (el icono va en su propia etiqueta para que el texto no se corte)
                Label labelIcono = Ui.Texto("🗑", Theme.Body(13), Theme.ErrorText, 28, 640 - 56);
                Controls.Add(labelIcono);
                LinkLabel linkLabelEliminar = Ui.Enlace("Eliminar proyecto", Theme.ErrorText);
                linkLabelEliminar.LinkClicked += linkLabelEliminar_LinkClicked;
                linkLabelEliminar.Location = new Point(50, 640 - 56);
                Controls.Add(linkLabelEliminar);
            }
            PintarMiembros();
        }

        // Pasa los datos del proyecto a los controles (REGLA-0486-034)
        private void proyectoToForm(Proyecto proyecto)
        {
            panelNombre.Valor = proyecto.Nombre;
            dateTimePickerInicio.Value = proyecto.FechaInicio;
            if (proyecto.FechaFin != null)
            {
                dateTimePickerFin.Value = proyecto.FechaFin.Value;
            }
            if (proyecto.Descripcion != null)
            {
                panelDescripcion.Valor = proyecto.Descripcion;
            }
            for (int i = 0; i < proyecto.Miembros.Count; i++)
            {
                Miembro m = proyecto.Miembros[i];
                miembros.Add(m);
            }
        }

        // Crea con lo que hay en los controles los datos que se envían a la API (REGLA-0486-034)
        private ProyectoGuardar FormToProyecto()
        {
            ProyectoGuardar datos = new ProyectoGuardar();
            datos.Nombre = panelNombre.Valor.Trim();
            datos.Descripcion = panelDescripcion.Valor.Trim();
            if (datos.Descripcion == "")
            {
                datos.Descripcion = null;
            }
            datos.FechaInicio = Formato.FechaApi(dateTimePickerInicio.Value);
            datos.FechaFin = Formato.FechaApi(dateTimePickerFin.Value);
            datos.Miembros = new List<int>();
            for (int i = 0; i < miembros.Count; i++)
            {
                Miembro m = miembros[i];
                datos.Miembros.Add(m.IdUsuario);
            }
            datos.Estado = CalcularEstado(dateTimePickerInicio.Value.Date);
            return datos;
        }

        private static string TituloDe(Proyecto proyecto)
        {
            if (proyecto == null)
            {
                return "Nuevo proyecto";
            }
            return "Editar proyecto";
        }

        private static string TextoBotonDe(Proyecto proyecto)
        {
            if (proyecto == null)
            {
                return "Crear proyecto";
            }
            return "Guardar cambios";
        }

        // ---------- Miembros ----------

        // Dibuja una "chapita" por miembro y el enlace "+ Añadir miembro"
        private void PintarMiembros()
        {
            flowLayoutPanelChips.Controls.Clear();
            for (int i = 0; i < miembros.Count; i++)
            {
                Miembro m = miembros[i];
                flowLayoutPanelChips.Controls.Add(CrearChip(m));
            }

            LinkLabel linkLabelAnadir = Ui.Enlace("+ Añadir miembro", Theme.Primary);
            linkLabelAnadir.Margin = new Padding(4, 9, 0, 0);
            linkLabelAnadir.LinkClicked += linkLabelAnadir_LinkClicked;
            flowLayoutPanelChips.Controls.Add(linkLabelAnadir);
        }

        // Chapita gris: [BD] Borja D. ✕
        private Control CrearChip(Miembro m)
        {
            RoundedPanel panelChip = new RoundedPanel();
            panelChip.FillColor = Theme.InputFill;
            panelChip.BorderColor = Theme.Border;
            panelChip.BackColor = Color.White;
            panelChip.Radius = 17;
            panelChip.Margin = new Padding(0, 0, 8, 8);

            Avatar controlAvatar = new Avatar(m.Iniciales(), 26);
            controlAvatar.Location = new Point(4, 4);
            Label labelNombre = Ui.Texto(m.NombreCorto(), Theme.Body(13), Theme.Text, 36, 9);
            Label labelQuitar = Ui.Texto("✕", Theme.Body(12), Theme.TextMuted, 36 + labelNombre.PreferredWidth + 4, 9);
            labelQuitar.Cursor = Cursors.Hand;
            labelQuitar.Tag = m;   // guardamos el miembro para saber cuál quitar
            labelQuitar.Click += labelQuitar_Click;

            panelChip.Controls.Add(controlAvatar);
            panelChip.Controls.Add(labelNombre);
            panelChip.Controls.Add(labelQuitar);
            panelChip.Size = new Size(labelQuitar.Left + 22, 34);
            return panelChip;
        }

        private void labelQuitar_Click(object sender, EventArgs e)
        {
            Label labelQuitar = (Label)sender;
            Miembro m = (Miembro)labelQuitar.Tag;
            miembros.Remove(m);
            PintarMiembros();
        }

        // Abre la lista de técnicos activos que todavía no están en el proyecto
        private async void linkLabelAnadir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                List<Usuario> tecnicos = await HttpClientUsuarios.GetTecnicosActivosAsync();
                if (tecnicos != null)
                {
                    List<Usuario> disponibles = new List<Usuario>();
                    for (int i = 0; i < tecnicos.Count; i++)
                    {
                        Usuario t = tecnicos[i];
                        if (!EsMiembro(t.IdUsuario))
                        {
                            disponibles.Add(t);
                        }
                    }

                    FormAsignar dialogo = new FormAsignar("Añadir miembro", "Técnicos activos", "Añadir");
                    for (int i = 0; i < disponibles.Count; i++)
                    {
                        Usuario t = disponibles[i];
                        dialogo.AnadirPersona(t.IdUsuario, t.NombreCompleto(), t.Iniciales());
                    }
                    dialogo.ShowDialog(this);

                    // Añadimos los que se han elegido
                    for (int i = 0; i < dialogo.Elegidos.Count; i++)
                    {
                        int id = dialogo.Elegidos[i];
                        for (int j = 0; j < disponibles.Count; j++)
                        {
                            Usuario t = disponibles[j];
                            if (t.IdUsuario == id)
                            {
                                Miembro nuevo = new Miembro();
                                nuevo.IdUsuario = t.IdUsuario;
                                nuevo.Usuario = t.NombreUsuario;
                                nuevo.Nombre = t.Nombre;
                                nuevo.Apellidos = t.Apellidos;
                                miembros.Add(nuevo);
                            }
                        }
                    }
                    PintarMiembros();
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

        private bool EsMiembro(int idUsuario)
        {
            bool encontrado = false;
            int i = 0;
            while (i < miembros.Count && !encontrado)
            {
                Miembro x = miembros[i];
                if (x.IdUsuario == idUsuario)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        // ---------- Guardar ----------
        protected override async Task<bool> Aceptar()
        {
            string nombre = panelNombre.Valor.Trim();
            if (nombre == "")
            {
                Ui.Avisar(this, "El nombre del proyecto es obligatorio");
                return false;
            }
            // .Date quita la hora: solo nos interesa el día
            if (dateTimePickerFin.Value.Date < dateTimePickerInicio.Value.Date)
            {
                Ui.Avisar(this, "La fecha de fin no puede ser anterior a la de inicio");
                return false;
            }

            ProyectoGuardar datos = FormToProyecto();

            bool correcto = false;
            if (original == null)
            {
                HttpStatusCode codigo = await HttpClientProyectos.PostProyectoAsync(datos);
                if (codigo == HttpStatusCode.Created)
                {
                    correcto = true;
                }
            }
            else
            {
                HttpStatusCode codigo = await HttpClientProyectos.PutProyectoAsync(original.IdProyecto, datos);   // 409 si se quita a alguien con tareas
                if (codigo == HttpStatusCode.OK)
                {
                    correcto = true;
                }
            }

            if (correcto)
            {
                NombreGuardado = nombre;
            }
            else
            {
                Ui.MostrarError(this);   // la ventana sigue abierta
            }
            return correcto;
        }

        // El estado no se elige en esta pantalla:
        //   - si el proyecto ya está finalizado o cancelado, se queda igual
        //   - si empieza hoy o antes, está "en curso"; si empieza más tarde, "planificado"
        private string CalcularEstado(DateTime inicio)
        {
            if (original != null && (original.Estado == "FINALIZADO" || original.Estado == "CANCELADO"))
            {
                return original.Estado;
            }
            if (inicio <= DateTime.Today)
            {
                return "EN_CURSO";
            }
            return "PLANIFICADO";
        }

        // ---------- D14 · Eliminar proyecto ----------
        private async void linkLabelEliminar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormConfirmar confirmar = new FormConfirmar(
                "¿Eliminar el proyecto " + original.Nombre + "?",
                "Se borrarán sus tareas, subtareas, dependencias y asignaciones (DELETE /proyectos/{id}). Si el proyecto ya tiene horas registradas no se borra: pasará a estado CANCELADO y se conservará en los informes.",
                "Eliminar");
            if (confirmar.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    HttpStatusCode statusCode = await HttpClientProyectos.DeleteProyectoAsync(original.IdProyecto);
                    if (statusCode == HttpStatusCode.NoContent || statusCode == HttpStatusCode.OK)
                    {
                        Cancelado = statusCode == HttpStatusCode.OK;   // OK = tenía horas y se ha cancelado; NoContent = borrado
                        Eliminado = true;
                        NombreGuardado = original.Nombre;
                        DialogResult = DialogResult.OK;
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
