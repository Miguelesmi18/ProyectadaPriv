package com.example.proyectadamobileapp

import android.content.Context
import android.content.Intent
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.activities.LoginActivity

// Mensajes al usuario. Los errores van con un Toast largo (REGLA-0489-017).
// Se llaman siempre desde runOnUiThread, porque tocan la pantalla (REGLA-0489-069).
object Avisos
{
    fun toast(context: Context, texto: String)
    {
        Toast.makeText(context, texto, Toast.LENGTH_LONG).show()
    }

    // La API no responde (está apagada, no hay red...)
    fun errorConexion(context: Context)
    {
        toast(context, context.getString(R.string.error_conexion))
    }

    // La API ha respondido con un error: el mensaje depende del código HTTP.
    // Con 401 la sesión ya no vale: se borra y se vuelve al login.
    fun errorApi(activity: AppCompatActivity, codigo: Int)
    {
        var id = R.string.error_desconocido
        when(codigo)
        {
            400 -> id = R.string.error_datos
            401 -> id = R.string.error_sesion
            403 -> id = R.string.error_permiso
            404 -> id = R.string.error_no_encontrado
            409 -> id = R.string.error_tarea_bloqueada
        }
        toast(activity, activity.getString(id))

        if(codigo == 401)
        {
            volverAlLogin(activity)
        }
    }

    // Borra la sesión y abre el login quitando las pantallas que había debajo
    // (Tareas, Detalle, Registrar...), para que «atrás» no vuelva a una pantalla sin sesión
    fun volverAlLogin(activity: AppCompatActivity)
    {
        GestorSesion.borrar(activity)
        val intent = Intent(activity, LoginActivity::class.java)
        // Esta parte es de información externa que no sale en los vídeos
        // Por qué: volver al login sin dejar pantallas con la sesión caducada detrás
        intent.flags = Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TASK
        activity.startActivity(intent)
        activity.finish()
    }
}
