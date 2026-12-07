package com.example.proyectadamobileapp.adapters

import android.content.Context
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.datamodel.Dependencia

// Adapter de las tareas previas de una tarea («Depende de», M04c). Solo se consultan.
class DependenciasAdapter (private val context: Context,
                           private var dependencias: List<Dependencia>):
    RecyclerView.Adapter<DependenciasAdapter.DependenciasViewHolder>()
{
    private val layout = R.layout.dependencias_item

    class DependenciasViewHolder(val view: View):
        RecyclerView.ViewHolder(view)
    {
        var lblTitulo: TextView
        var lblEstado: TextView

        init
        {
            lblTitulo = view.findViewById(R.id.LblListDependenciaTitulo)
            lblEstado = view.findViewById(R.id.LblListDependenciaEstado)
        }
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): DependenciasViewHolder
    {
        val view = LayoutInflater.from(parent.context).inflate(layout, parent, false)
        return DependenciasViewHolder(view)
    }

    override fun onBindViewHolder(holder: DependenciasViewHolder, position: Int)
    {
        val dependencia = dependencias[position]
        bindDependencia(holder, dependencia)
    }

    override fun getItemCount() = dependencias.size

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor y setBackgroundResource ponen los colores y fondos del manual de identidad (en clase solo Color.RED)
    fun bindDependencia(holder: DependenciasViewHolder, dependencia: Dependencia)
    {
        holder.lblTitulo.text = dependencia.titulo
        holder.lblEstado.text = context.getString(R.string.simbolo_estado) + Formato.textoEstado(context, dependencia.estado, false)
        holder.lblEstado.setTextColor(Formato.colorTextoEstado(context, dependencia.estado, false))
        holder.lblEstado.setBackgroundResource(Formato.fondoEstado(dependencia.estado, false))
    }

    fun setDependencias(nuevas: List<Dependencia>)
    {
        dependencias = nuevas
        notifyDataSetChanged()
    }
}
