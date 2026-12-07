package com.example.proyectadamobileapp

import android.content.Context
import com.example.proyectadamobileapp.datamodel.Tarea

// Funciones comunes para escribir horas, fechas y estados igual en todas las pantallas
// (REGLA-0489-019: el código repetido va en una función común).
// Los textos y colores salen de los recursos (strings.xml y colors.xml) con getString y
// getColor, para que la app esté en tres idiomas (REGLA-0489-015).
object Formato
{
    // Modos del subtítulo de una tarea en las listas
    val CON_PROYECTO      = 0   // M03: "PROJ_01 · vence 15/10"
    val CON_RESPONSABLES  = 1   // M07: "BD, MM · vence 15/10"
    val CON_LOS_DOS       = 2   // M12: "PROJ_01 · BD, MM · vence 15/10"

    // 3.5 → "3,5 h" (con la coma o el punto del idioma del móvil); 4.0 → "4 h"
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: String.format escribe los decimales con la coma o el punto del idioma del móvil
    fun horas(valor: Double): String
    {
        var texto = ""
        if(valor % 1.0 == 0.0)
        {
            texto = valor.toInt().toString() + " h"
        }
        else
        {
            texto = String.format("%.1f", valor) + " h"
        }
        return texto
    }

    // "2026-10-15" → "15/10"
    fun fechaCorta(fecha: String?): String
    {
        var texto = ""
        if(fecha != null && fecha.length >= 10)
        {
            texto = fecha.substring(8, 10) + "/" + fecha.substring(5, 7)
        }
        return texto
    }

    // "2026-10-15" → "15/10/2026"
    fun fechaLarga(fecha: String?): String
    {
        var texto = ""
        if(fecha != null && fecha.length >= 10)
        {
            texto = fecha.substring(8, 10) + "/" + fecha.substring(5, 7) + "/" + fecha.substring(0, 4)
        }
        return texto
    }

    // Iniciales para los avatares: "Borja", "Delgado" → "BD"
    fun iniciales(nombre: String, apellidos: String): String
    {
        var texto = ""
        if(nombre.length > 0)
        {
            texto = texto + nombre.substring(0, 1)
        }
        if(apellidos.length > 0)
        {
            texto = texto + apellidos.substring(0, 1)
        }
        return texto.uppercase()
    }

    // Iniciales de todos los responsables de una tarea: "BD, MM"
    fun responsables(tarea: Tarea): String
    {
        var texto = ""
        for(i in 0..tarea.responsables.size - 1)
        {
            if(i > 0)
            {
                texto = texto + ", "
            }
            texto = texto + iniciales(tarea.responsables[i].nombre, tarea.responsables[i].apellidos)
        }
        return texto
    }

    // Subtítulo de una tarea en las listas: de qué proyecto o de quién es y cuándo vence
    fun subtituloTarea(context: Context, tarea: Tarea, modo: Int): String
    {
        var texto = ""
        if(modo == CON_PROYECTO || modo == CON_LOS_DOS)
        {
            texto = tarea.nombreProyecto + context.getString(R.string.separador)
        }
        if((modo == CON_RESPONSABLES || modo == CON_LOS_DOS) && tarea.responsables.size > 0)
        {
            texto = texto + responsables(tarea) + context.getString(R.string.separador)
        }
        return texto + fechaTarea(context, tarea)
    }

    // "vence 15/10", "cerrada 04/10" o "espera a <tarea previa>"
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun fechaTarea(context: Context, tarea: Tarea): String
    {
        var texto = ""
        if(tarea.estado == SharedData.HECHO)
        {
            var fecha = tarea.fechaFinReal
            if(fecha == null)
            {
                fecha = tarea.fechaFinPrev
            }
            texto = context.getString(R.string.cerrada, fechaCorta(fecha))
        }
        else if(tarea.bloqueada && primeraPendiente(tarea) != "")
        {
            texto = context.getString(R.string.espera_a, primeraPendiente(tarea))
        }
        else if(tarea.fechaFinPrev != null)
        {
            texto = context.getString(R.string.vence, fechaCorta(tarea.fechaFinPrev))
        }
        else
        {
            texto = context.getString(R.string.sin_fecha)
        }
        return texto
    }

    // Título de la primera tarea previa que todavía no está hecha
    fun primeraPendiente(tarea: Tarea): String
    {
        var titulo = ""
        var i = 0
        while(i < tarea.dependencias.size && titulo == "")
        {
            if(tarea.dependencias[i].estado != SharedData.HECHO)
            {
                titulo = tarea.dependencias[i].titulo
            }
            i++
        }
        return titulo
    }

    // ¿Se muestra como bloqueada? Una tarea hecha ya no se ve bloqueada
    fun estaBloqueada(estado: String, bloqueada: Boolean): Boolean
    {
        return bloqueada && estado != SharedData.HECHO
    }

    // Texto del estado en el idioma de la app
    fun textoEstado(context: Context, estado: String, bloqueada: Boolean): String
    {
        var id = R.string.estado_por_hacer
        if(estaBloqueada(estado, bloqueada))
        {
            id = R.string.estado_bloqueada
        }
        else
        {
            when(estado)
            {
                SharedData.EN_PROGRESO -> id = R.string.estado_en_progreso
                SharedData.EN_REVISION -> id = R.string.estado_en_revision
                SharedData.HECHO       -> id = R.string.estado_hecho
            }
        }
        return context.getString(id)
    }

    // Color del estado (manual de identidad)
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor lee los colores del manual de identidad de colors.xml (en clase solo Color.RED)
    fun colorEstado(context: Context, estado: String, bloqueada: Boolean): Int
    {
        var id = R.color.estado_por_hacer
        if(estaBloqueada(estado, bloqueada))
        {
            id = R.color.estado_bloqueada
        }
        else
        {
            when(estado)
            {
                SharedData.EN_PROGRESO -> id = R.color.estado_en_progreso
                SharedData.EN_REVISION -> id = R.color.estado_en_revision
                SharedData.HECHO       -> id = R.color.estado_hecho
            }
        }
        return context.getColor(id)
    }

    // Color del texto de la etiqueta (más oscuro que el del estado para que se lea)
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor lee los colores del manual de identidad de colors.xml (en clase solo Color.RED)
    fun colorTextoEstado(context: Context, estado: String, bloqueada: Boolean): Int
    {
        var color = colorEstado(context, estado, bloqueada)
        if(!estaBloqueada(estado, bloqueada))
        {
            when(estado)
            {
                SharedData.POR_HACER   -> color = context.getColor(R.color.grafito)
                SharedData.EN_PROGRESO -> color = context.getColor(R.color.texto_en_progreso)
                SharedData.HECHO       -> color = context.getColor(R.color.texto_hecho)
            }
        }
        return color
    }

    // Fondo claro de la etiqueta del estado
    fun fondoEstado(estado: String, bloqueada: Boolean): Int
    {
        var id = R.drawable.bg_estado_por_hacer
        if(estaBloqueada(estado, bloqueada))
        {
            id = R.drawable.bg_estado_bloqueada
        }
        else
        {
            when(estado)
            {
                SharedData.EN_PROGRESO -> id = R.drawable.bg_estado_en_progreso
                SharedData.EN_REVISION -> id = R.drawable.bg_estado_en_revision
                SharedData.HECHO       -> id = R.drawable.bg_estado_hecho
            }
        }
        return id
    }

    // Texto del estado de un proyecto
    fun textoEstadoProyecto(context: Context, estado: String): String
    {
        var id = R.string.proyecto_planificado
        when(estado)
        {
            "EN_CURSO"   -> id = R.string.proyecto_en_curso
            "FINALIZADO" -> id = R.string.proyecto_finalizado
            "CANCELADO"  -> id = R.string.proyecto_cancelado
        }
        return context.getString(id)
    }

    // Importe en euros; null (el técnico no ve los costes) → "—"
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: String.format escribe los decimales con la coma o el punto del idioma del móvil
    fun euros(valor: Double?): String
    {
        var texto = "—"
        if(valor != null)
        {
            texto = String.format("%.2f €", valor)
        }
        return texto
    }
}
