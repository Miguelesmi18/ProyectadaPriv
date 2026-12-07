package com.example.proyectadamobileapp

import android.content.Intent
import android.widget.Button
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.activities.PerfilActivity
import com.example.proyectadamobileapp.activities.ProyectosActivity
import com.example.proyectadamobileapp.activities.ResumenActivity
import com.example.proyectadamobileapp.activities.TareasActivity

// Barra de navegación de abajo, igual en todas las pantallas principales.
// Técnico: Tareas · Proyectos · Resumen · Perfil.
// Administrador (M10): Proyectos · Tareas · Resumen · Perfil.
object Navegacion
{
    val TAREAS    = 0
    val PROYECTOS = 1
    val RESUMEN   = 2
    val PERFIL    = 3

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor lee los colores del manual de identidad de colors.xml (en clase solo Color.RED)
    fun configurar(activity: AppCompatActivity, btn1: Button, btn2: Button,
                   btn3: Button, btn4: Button, actual: Int)
    {
        val botones = arrayOf(btn1, btn2, btn3, btn4)
        var destinos = arrayOf(TAREAS, PROYECTOS, RESUMEN, PERFIL)
        if(GestorSesion.esAdmin(activity))
        {
            destinos = arrayOf(PROYECTOS, TAREAS, RESUMEN, PERFIL)
        }

        for(i in 0..botones.size - 1)
        {
            val destino = destinos[i]
            botones[i].text = activity.getString(texto(destino))

            if(destino == actual)
            {
                botones[i].setTextColor(activity.getColor(R.color.azul_proyecta))
                ponerIcono(botones[i], R.drawable.nav_activo)
            }
            else
            {
                botones[i].setTextColor(activity.getColor(R.color.grafito))
                ponerIcono(botones[i], R.drawable.nav_inactivo)
                botones[i].setOnClickListener()
                {
                    abrir(activity, destino)
                }
            }
        }
    }

    // Abre otra pantalla de la barra y cierra la actual, para no apilar pantallas (REGLA-0489-045)
    fun abrir(activity: AppCompatActivity, destino: Int)
    {
        var intent = Intent(activity, TareasActivity::class.java)
        when(destino)
        {
            PROYECTOS -> intent = Intent(activity, ProyectosActivity::class.java)
            RESUMEN   -> intent = Intent(activity, ResumenActivity::class.java)
            PERFIL    -> intent = Intent(activity, PerfilActivity::class.java)
        }
        activity.startActivity(intent)
        activity.finish()
    }

    // Pantalla principal según el rol: el técnico va a sus tareas (M03) y el
    // administrador al progreso de los proyectos (M10)
    fun abrirPrincipal(activity: AppCompatActivity)
    {
        if(GestorSesion.esAdmin(activity))
        {
            abrir(activity, PROYECTOS)
        }
        else
        {
            abrir(activity, TAREAS)
        }
    }

    private fun texto(destino: Int): Int
    {
        var id = R.string.nav_tareas
        when(destino)
        {
            PROYECTOS -> id = R.string.nav_proyectos
            RESUMEN   -> id = R.string.nav_resumen
            PERFIL    -> id = R.string.nav_perfil
        }
        return id
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la barra de navegación del wireframe lleva un icono encima del texto de cada botón y se pone desde el código
    private fun ponerIcono(boton: Button, icono: Int)
    {
        boton.setCompoundDrawablesWithIntrinsicBounds(0, icono, 0, 0)
    }
}
