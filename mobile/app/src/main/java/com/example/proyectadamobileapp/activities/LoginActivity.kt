package com.example.proyectadamobileapp.activities

import android.os.Bundle
import android.widget.Button
import android.widget.EditText
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Idiomas
import com.example.proyectadamobileapp.Navegacion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.api.ApiLogin
import com.example.proyectadamobileapp.api.RetrofitLoginClient
import com.example.proyectadamobileapp.datamodel.LoginPeticion
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M02 · Inicio de sesión. Los usuarios los crea el ADMIN desde el escritorio.
// La API devuelve el rol y la app abre una vista distinta según el rol.
class LoginActivity : AppCompatActivity()
{
    private lateinit var btnEntrar: Button

    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_login)

        val txtUsuario  = findViewById<EditText>(R.id.TxtLoginUsuario)
        val txtPassword = findViewById<EditText>(R.id.TxtLoginPassword)
        val btnCa       = findViewById<Button>(R.id.BtnLoginCa)
        val btnEs       = findViewById<Button>(R.id.BtnLoginEs)
        val btnEn       = findViewById<Button>(R.id.BtnLoginEn)
        btnEntrar       = findViewById<Button>(R.id.BtnLoginEntrar)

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

        btnEntrar.setOnClickListener()
        {
            val usuario  = txtUsuario.text.toString()
            val password = txtPassword.text.toString()

            if(usuario != "" && password != "")
            {
                login(usuario, password)
            }
            else
            {
                Avisos.toast(this, getString(R.string.login_faltan_datos))
            }
        }
    }

    fun login(usuario: String, password: String)
    {
        val loginApi = RetrofitLoginClient.getInstance().create(ApiLogin::class.java)
        btnEntrar.isEnabled = false

        GlobalScope.launch()
        {
            try
            {
                val call = loginApi.login(LoginPeticion(usuario, password, SharedData.CLIENTE))
                val response = call.execute()
                val sesion = response.body()

                if(sesion != null)
                {
                    GestorSesion.guardar(this@LoginActivity, sesion)
                    runOnUiThread()
                    {
                        Navegacion.abrirPrincipal(this@LoginActivity)
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        if(codigo == 401)
                        {
                            Avisos.toast(this@LoginActivity, getString(R.string.login_incorrecto))
                        }
                        else
                        {
                            Avisos.errorApi(this@LoginActivity, codigo)
                        }
                        btnEntrar.isEnabled = true
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@LoginActivity)
                    btnEntrar.isEnabled = true
                }
            }
        }
    }
}
