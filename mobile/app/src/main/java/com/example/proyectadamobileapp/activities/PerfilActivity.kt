package com.example.proyectadamobileapp.activities

import android.os.Bundle
import android.widget.Button
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Idiomas
import com.example.proyectadamobileapp.Navegacion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.SharedData

// M09 · Perfil y ajustes: datos del usuario, cambio de idioma (CA · ES · EN), lo que
// ocupan los datos locales (carpeta files) y cerrar sesión.
class PerfilActivity : AppCompatActivity()
{
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_perfil)

        Navegacion.configurar(this,
                              findViewById<Button>(R.id.BtnPerfilNav1),
                              findViewById<Button>(R.id.BtnPerfilNav2),
                              findViewById<Button>(R.id.BtnPerfilNav3),
                              findViewById<Button>(R.id.BtnPerfilNav4),
                              Navegacion.PERFIL)

        val lblAvatar   = findViewById<TextView>(R.id.LblPerfilAvatar)
        val lblNombre   = findViewById<TextView>(R.id.LblPerfilNombre)
        val lblRol      = findViewById<TextView>(R.id.LblPerfilRol)
        val lblUsuario  = findViewById<TextView>(R.id.LblPerfilUsuario)
        val lblDatos    = findViewById<TextView>(R.id.LblPerfilDatosLocales)
        val btnCa       = findViewById<Button>(R.id.BtnPerfilCa)
        val btnEs       = findViewById<Button>(R.id.BtnPerfilEs)
        val btnEn       = findViewById<Button>(R.id.BtnPerfilEn)
        val btnCerrar   = findViewById<Button>(R.id.BtnPerfilCerrarSesion)

        val sesion = GestorSesion.getSesion(this)
        if(sesion != null)
        {
            lblAvatar.text = Formato.iniciales(sesion.nombre, sesion.apellidos)
            lblNombre.text = sesion.nombre + " " + sesion.apellidos

            if(sesion.rol == SharedData.ROL_ADMIN)
            {
                lblRol.text = getString(R.string.perfil_rol_admin)
            }
            else
            {
                lblRol.text = getString(R.string.perfil_rol_tecnico)
            }

            var usuario = sesion.usuario
            val email = sesion.email
            if(email != null)
            {
                usuario = usuario + getString(R.string.separador) + email
            }
            lblUsuario.text = usuario
        }

        lblDatos.text = getString(R.string.perfil_tamano, GestorSesion.tamanoDatosLocales(this).toInt())

        Idiomas.marcarBotones(this, btnCa, btnEs, btnEn)

        btnCa.setOnClickListener()
        {
            Idiomas.cambiar(this, Idiomas.CATALAN)
        }

        btnEs.setOnClickListener()
        {
            Idiomas.cambiar(this, Idiomas.CASTELLANO)
        }

        btnEn.setOnClickListener()
        {
            Idiomas.cambiar(this, Idiomas.INGLES)
        }

        // Se borra la sesión guardada y se vuelve al inicio de sesión
        btnCerrar.setOnClickListener()
        {
            Avisos.volverAlLogin(this)
        }
    }
}
