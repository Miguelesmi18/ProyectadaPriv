package com.example.proyectadamobileapp.activities

import android.content.Intent
import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Navegacion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.api.ApiGetSesion
import com.example.proyectadamobileapp.api.RetrofitGetSesionClient
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M01 · Pantalla de inicio. Si hay una sesión guardada en la carpeta files y la API dice
// que el token sigue valiendo, va directamente a la pantalla principal (M03 o M10).
// Si no, al inicio de sesión (M02).
class MainActivity : AppCompatActivity()
{
    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        if(GestorSesion.getSesion(this) != null)
        {
            comprobarSesion()
        }
        else
        {
            abrirLogin()
        }
    }

    fun comprobarSesion()
    {
        val sesionApi = RetrofitGetSesionClient.getInstance().create(ApiGetSesion::class.java)
        val token = GestorSesion.cabecera(this)

        GlobalScope.launch()
        {
            try
            {
                val call = sesionApi.getSesion(token)
                val response = call.execute()
                val usuario = response.body()

                if(usuario != null)
                {
                    runOnUiThread()
                    {
                        Navegacion.abrirPrincipal(this@MainActivity)
                    }
                }
                else
                {
                    // El token ha caducado (8 h) o el usuario ya no está activo
                    runOnUiThread()
                    {
                        GestorSesion.borrar(this@MainActivity)
                        abrirLogin()
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@MainActivity)
                    abrirLogin()
                }
            }
        }
    }

    fun abrirLogin()
    {
        val intent = Intent(this, LoginActivity::class.java)
        startActivity(intent)
        finish()
    }
}
