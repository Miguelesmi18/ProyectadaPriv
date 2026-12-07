using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestionProyectos.Desktop.UI;

namespace GestionProyectos.Desktop.Forms.Dialogos
{
    // Ventana "Asignar usuario" del Figma.
    // Se usa para dos cosas:
    //   - asignar responsables a una tarea (entre los miembros del proyecto)
    //   - añadir miembros a un proyecto (entre los técnicos activos)
    //
    // Cada persona tiene un botón "Asignar". Al pulsar "Listo", en la lista
    // Elegidos están los ids de las personas que se han elegido.
    public class FormAsignar : FormDialogo
    {
        // Ids de las personas elegidas (lo lee quien abrió la ventana)
        public List<int> Elegidos = new List<int>();

        private CampoTexto panelBuscar;
        private ListaSuave flowLayoutPanelLista = new ListaSuave();
        private string textoBoton;

        private List<Persona> personas = new List<Persona>();

        public FormAsignar(string titulo, string subtitulo, string textoBotonFila)
            : base(titulo, 440, 520, "Listo")
        {
            textoBoton = textoBotonFila;
            buttonCancelar.Visible = false;   // en esta ventana solo está "Listo"

            Label labelSub = Ui.Texto(subtitulo, Theme.Body(13), Theme.TextMuted, 28, 62);
            Controls.Add(labelSub);
            panelContenido.Top = 96;
            panelContenido.Height = 520 - 96 - 80;

            PonerEtiqueta("Buscar", 0, 0);
            panelBuscar = PonerCampo(0, 22, panelContenido.Width, "Nombre o usuario…");
            panelBuscar.textBoxCaja.TextChanged += panelBuscar_TextChanged;

            flowLayoutPanelLista.BackColor = Color.White;
            flowLayoutPanelLista.SetBounds(0, 80, panelContenido.Width, panelContenido.Height - 80);
            panelContenido.Controls.Add(flowLayoutPanelLista);
        }

        // Quien abre la ventana añade aquí las personas que se pueden elegir
        public void AnadirPersona(int id, string nombre, string iniciales)
        {
            Persona p = new Persona();
            p.Id = id;
            p.Nombre = nombre;
            p.Iniciales = iniciales;
            personas.Add(p);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Pintar();
        }

        private void panelBuscar_TextChanged(object sender, EventArgs e)
        {
            Pintar();
        }

        // Dibuja una fila por cada persona que coincide con la búsqueda
        private void Pintar()
        {
            string buscado = panelBuscar.Valor.Trim().ToLower();
            flowLayoutPanelLista.Controls.Clear();

            int encontradas = 0;
            for (int i = 0; i < personas.Count; i++)
            {
                Persona p = personas[i];
                if (buscado == "" || p.Nombre.ToLower().Contains(buscado))
                {
                    flowLayoutPanelLista.Controls.Add(CrearFila(p));
                    encontradas++;
                }
            }

            if (encontradas == 0)
            {
                flowLayoutPanelLista.Controls.Add(Ui.Texto("No hay nadie más para añadir.", Theme.Body(13), Theme.TextMuted, 0, 0));
            }
        }

        // [BD] Borja Delgado          [Asignar]
        //      Técnico
        private Control CrearFila(Persona p)
        {
            Panel panelFila = new Panel();
            panelFila.Size = new Size(flowLayoutPanelLista.Width - 20, 58);
            panelFila.BackColor = Color.White;
            panelFila.Margin = new Padding(0);

            Avatar controlAvatar = new Avatar(p.Iniciales, 34);
            controlAvatar.Location = new Point(0, 12);
            Label labelNombre = Ui.Texto(p.Nombre, Theme.BodyBold(14), Theme.Text, 46, 10);
            Label labelRol = Ui.Texto("Técnico", Theme.Body(12), Theme.TextMuted, 46, 30);

            BotonBlanco buttonElegir = Ui.BotonSecundario(textoBoton);
            buttonElegir.Location = new Point(panelFila.Width - buttonElegir.Width, 9);
            buttonElegir.Tag = p.Id;   // guardamos el id para saber a quién se ha elegido
            buttonElegir.Click += buttonElegir_Click;
            if (Elegidos.Contains(p.Id))
            {
                buttonElegir.Text = "✓ Hecho";
                buttonElegir.Enabled = false;
            }

            panelFila.Controls.Add(controlAvatar);
            panelFila.Controls.Add(labelNombre);
            panelFila.Controls.Add(labelRol);
            panelFila.Controls.Add(buttonElegir);
            return panelFila;
        }

        private void buttonElegir_Click(object sender, EventArgs e)
        {
            BotonBlanco buttonElegir = (BotonBlanco)sender;
            int id = (int)buttonElegir.Tag;
            if (!Elegidos.Contains(id))
            {
                Elegidos.Add(id);
            }
            buttonElegir.Text = "✓ Hecho";
            buttonElegir.Enabled = false;
        }
    }
}
