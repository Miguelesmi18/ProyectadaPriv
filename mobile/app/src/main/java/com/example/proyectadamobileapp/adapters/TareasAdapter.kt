package com.example.proyectadamobileapp.adapters

import android.content.Context
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.datamodel.Tarea

// Adapter de la lista de tareas (M03, M07 y M12). El clic lo programa el adapter y
// la activity decide qué hacer (REGLA-0489-055). "modo" indica qué sale en el subtítulo.
class TareasAdapter (private val context: Context,
                     private var tareas: List<Tarea>,
                     private val modo: Int):
    RecyclerView.Adapter<TareasAdapter.TareasViewHolder>(),
    View.OnClickListener
{
    private val layout = R.layout.tareas_item
    private var clickListener: View.OnClickListener? = null

    class TareasViewHolder(val view: View):
        RecyclerView.ViewHolder(view)
    {
        var vwEstado:     View
        var lblTitulo:    TextView
        var lblSubtitulo: TextView
        var lblEstado:    TextView
        var lblHoras:     TextView

        init
        {
            vwEstado     = view.findViewById(R.id.VwListTareaEstado)
            lblTitulo    = view.findViewById(R.id.LblListTareaTitulo)
            lblSubtitulo = view.findViewById(R.id.LblListTareaSubtitulo)
            lblEstado    = view.findViewById(R.id.LblListTareaEstado)
            lblHoras     = view.findViewById(R.id.LblListTareaHoras)
        }
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): TareasViewHolder
    {
        val view = LayoutInflater.from(parent.context).inflate(layout, parent, false)
        view.setOnClickListener(this)
        return TareasViewHolder(view)
    }

    override fun onBindViewHolder(holder: TareasViewHolder, position: Int)
    {
        val tarea = tareas[position]
        bindTarea(holder, tarea)
    }

    override fun getItemCount() = tareas.size

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto (el orden de las palabras cambia entre idiomas) y getColor y setBackgroundResource ponen los colores del manual de identidad (en clase solo Color.RED)
    fun bindTarea(holder: TareasViewHolder, tarea: Tarea)
    {
        holder.lblTitulo.text    = tarea.titulo
        holder.lblSubtitulo.text = Formato.subtituloTarea(context, tarea, modo)
        holder.lblHoras.text     = context.getString(R.string.simbolo_horas) +
                                   context.getString(R.string.horas_de,
                                                     Formato.horas(tarea.horasReales),
                                                     Formato.horas(tarea.horasEstimadas))

        holder.vwEstado.setBackgroundColor(Formato.colorEstado(context, tarea.estado, tarea.bloqueada))
        holder.lblEstado.text = context.getString(R.string.simbolo_estado) + Formato.textoEstado(context, tarea.estado, tarea.bloqueada)
        holder.lblEstado.setTextColor(Formato.colorTextoEstado(context, tarea.estado, tarea.bloqueada))
        holder.lblEstado.setBackgroundResource(Formato.fondoEstado(tarea.estado, tarea.bloqueada))
    }

    // Cambia las tareas que se ven (al filtrar o al recargar desde la API)
    fun setTareas(nuevas: List<Tarea>)
    {
        tareas = nuevas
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
