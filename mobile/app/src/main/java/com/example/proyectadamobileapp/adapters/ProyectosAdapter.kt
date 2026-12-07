package com.example.proyectadamobileapp.adapters

import android.content.Context
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.Graficos
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.datamodel.Proyecto

// Adapter de la lista de proyectos (M06 y M10). Clic en un proyecto → tablero (M07).
class ProyectosAdapter (private val context: Context,
                        private var proyectos: List<Proyecto>):
    RecyclerView.Adapter<ProyectosAdapter.ProyectosViewHolder>(),
    View.OnClickListener
{
    private val layout = R.layout.proyectos_item
    private var clickListener: View.OnClickListener? = null

    class ProyectosViewHolder(val view: View):
        RecyclerView.ViewHolder(view)
    {
        var lblNombre:      TextView
        var lblDescripcion: TextView
        var lblFechas:      TextView
        var vwRelleno:      View
        var vwVacio:        View
        var lblProgreso:    TextView
        var lblMiembros:    TextView
        var lblTareas:      TextView

        init
        {
            lblNombre      = view.findViewById(R.id.LblListProyectoNombre)
            lblDescripcion = view.findViewById(R.id.LblListProyectoDescripcion)
            lblFechas      = view.findViewById(R.id.LblListProyectoFechas)
            vwRelleno      = view.findViewById(R.id.VwListProyectoRelleno)
            vwVacio        = view.findViewById(R.id.VwListProyectoVacio)
            lblProgreso    = view.findViewById(R.id.LblListProyectoProgreso)
            lblMiembros    = view.findViewById(R.id.LblListProyectoMiembros)
            lblTareas      = view.findViewById(R.id.LblListProyectoTareas)
        }
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ProyectosViewHolder
    {
        val view = LayoutInflater.from(parent.context).inflate(layout, parent, false)
        view.setOnClickListener(this)
        return ProyectosViewHolder(view)
    }

    override fun onBindViewHolder(holder: ProyectosViewHolder, position: Int)
    {
        val proyecto = proyectos[position]
        bindProyecto(holder, proyecto)
    }

    override fun getItemCount() = proyectos.size

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun bindProyecto(holder: ProyectosViewHolder, proyecto: Proyecto)
    {
        holder.lblNombre.text = proyecto.nombre

        var descripcion = Formato.textoEstadoProyecto(context, proyecto.estado)
        val texto = proyecto.descripcion
        if(texto != null && texto != "")
        {
            descripcion = texto + context.getString(R.string.separador) + descripcion
        }
        holder.lblDescripcion.text = descripcion

        var fin = Formato.fechaLarga(proyecto.fechaFin)
        if(fin == "")
        {
            fin = context.getString(R.string.sin_fecha)
        }
        holder.lblFechas.text = context.getString(R.string.simbolo_fecha) +
                                context.getString(R.string.proyectos_fechas,
                                                  Formato.fechaLarga(proyecto.fechaInicio), fin)

        Graficos.barra(holder.vwRelleno, holder.vwVacio, proyecto.progreso.toDouble(), 100.0)
        holder.lblProgreso.text = context.getString(R.string.porcentaje, proyecto.progreso)

        // Iniciales de los miembros: "BD MM SG"
        var miembros = ""
        for(miembro in proyecto.miembros)
        {
            miembros = miembros + Formato.iniciales(miembro.nombre, miembro.apellidos) + "  "
        }
        if(miembros == "")
        {
            holder.lblMiembros.visibility = View.GONE
        }
        else
        {
            holder.lblMiembros.visibility = View.VISIBLE
            holder.lblMiembros.text = miembros.trim()
        }

        holder.lblTareas.text = context.getString(R.string.proyectos_tareas,
                                                  proyecto.tareasHechas, proyecto.totalTareas)
    }

    fun setProyectos(nuevos: List<Proyecto>)
    {
        proyectos = nuevos
        notifyDataSetChanged()
    }

    fun setOnClickListener(listener: View.OnClickListener)
    {
        clickListener = listener
    }

    override fun onClick(view: View?)
    {
        clickListener?.onClick(view)
    }
}
