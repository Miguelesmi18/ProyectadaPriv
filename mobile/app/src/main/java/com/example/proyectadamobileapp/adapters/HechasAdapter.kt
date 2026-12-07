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
import com.example.proyectadamobileapp.datamodel.Tarea

// Adapter de las tareas finalizadas del resumen (M08). Cada fila es un gráfico de barra:
// horas reales frente a estimadas, en verde si no se pasó y en rojo si superó lo estimado.
class HechasAdapter (private val context: Context,
                     private var tareas: List<Tarea>):
    RecyclerView.Adapter<HechasAdapter.HechasViewHolder>()
{
    private val layout = R.layout.hechas_item

    class HechasViewHolder(val view: View):
        RecyclerView.ViewHolder(view)
    {
        var lblTitulo: TextView
        var lblHoras:  TextView
        var vwRelleno: View
        var vwVacio:   View

        init
        {
            lblTitulo = view.findViewById(R.id.LblListHechaTitulo)
            lblHoras  = view.findViewById(R.id.LblListHechaHoras)
            vwRelleno = view.findViewById(R.id.VwListHechaRelleno)
            vwVacio   = view.findViewById(R.id.VwListHechaVacio)
        }
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): HechasViewHolder
    {
        val view = LayoutInflater.from(parent.context).inflate(layout, parent, false)
        return HechasViewHolder(view)
    }

    override fun onBindViewHolder(holder: HechasViewHolder, position: Int)
    {
        val tarea = tareas[position]
        bindTarea(holder, tarea)
    }

    override fun getItemCount() = tareas.size

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto (el orden de las palabras cambia entre idiomas) y getColor y setBackgroundResource ponen los colores del manual de identidad (en clase solo Color.RED)
    fun bindTarea(holder: HechasViewHolder, tarea: Tarea)
    {
        holder.lblTitulo.text = tarea.titulo
        holder.lblHoras.text  = context.getString(R.string.horas_de, Formato.horas(tarea.horasReales),
                                                  Formato.horas(tarea.horasEstimadas))

        var color = context.getColor(R.color.estado_hecho)
        var maximo = tarea.horasEstimadas
        if(tarea.horasReales > tarea.horasEstimadas)
        {
            color = context.getColor(R.color.estado_bloqueada)
            maximo = tarea.horasReales
        }
        holder.lblHoras.setTextColor(color)
        holder.vwRelleno.setBackgroundColor(color)
        Graficos.barra(holder.vwRelleno, holder.vwVacio, tarea.horasReales, maximo)
    }

    fun setTareas(nuevas: List<Tarea>)
    {
        tareas = nuevas
        notifyDataSetChanged()
    }
}
