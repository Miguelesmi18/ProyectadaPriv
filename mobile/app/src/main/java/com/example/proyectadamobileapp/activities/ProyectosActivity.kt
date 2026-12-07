package com.example.proyectadamobileapp.activities

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Navegacion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.adapters.ProyectosAdapter
import com.example.proyectadamobileapp.api.ApiGetProyectos
import com.example.proyectadamobileapp.api.ApiGetTareas
import com.example.proyectadamobileapp.api.RetrofitGetProyectosClient
import com.example.proyectadamobileapp.api.RetrofitGetTareasClient
import com.example.proyectadamobileapp.datamodel.Proyecto
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M06 · Proyectos de los que el técnico es miembro, con fechas y progreso.
// M10 · El ADMIN ve todos los proyectos, en solo lectura, y cuántas tareas hay bloqueadas.
// Clic en un proyecto → tablero (M07).
class ProyectosActivity : AppCompatActivity()
{
    private lateinit var lstProyectos: RecyclerView
    private lateinit var adapter: ProyectosAdapter
    private var proyectos: List<Proyecto> = listOf()
    private var esAdmin = false

    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_proyectos)

        esAdmin = GestorSesion.esAdmin(this)
        lstProyectos = findViewById<RecyclerView>(R.id.LstProyectos)

        Navegacion.configurar(this,
                              findViewById<Button>(R.id.BtnProyectosNav1),
                              findViewById<Button>(R.id.BtnProyectosNav2),
                              findViewById<Button>(R.id.BtnProyectosNav3),
                              findViewById<Button>(R.id.BtnProyectosNav4),
                              Navegacion.PROYECTOS)

        if(esAdmin)
        {
            findViewById<TextView>(R.id.LblProyectosSoloLectura).visibility = View.VISIBLE
            findViewById<LinearLayout>(R.id.LayProyectosAdmin).visibility = View.VISIBLE
            findViewById<TextView>(R.id.LblProyectosSubtitulo).text = getString(R.string.proyectos_subtitulo_admin)
        }

        adapter = ProyectosAdapter(this, proyectos)
        lstProyectos.layoutManager = LinearLayoutManager(this)
        lstProyectos.adapter = adapter

        adapter.setOnClickListener()
        {
            val proyecto = proyectos[lstProyectos.getChildAdapterPosition(it)]
            val intent = Intent(this, TableroActivity::class.java)
            intent.putExtra(TableroActivity.proyectoConstants.ID_PROYECTO, proyecto.idProyecto)
            intent.putExtra(TableroActivity.proyectoConstants.NOMBRE, proyecto.nombre)
            startActivity(intent)
        }

        getProyectos()
    }

    // Al ADMIN, cuando llegan los proyectos se le piden las tareas: las llamadas van una
    // detrás de otra porque la API usa una sola conexión a la base de datos
    fun getProyectos()
    {
        val token = GestorSesion.cabecera(this)
        val proyectosApi = RetrofitGetProyectosClient.getInstance().create(ApiGetProyectos::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = proyectosApi.getProyectos(token)
                val response = call.execute()
                val localProyectos = response.body()

                if(localProyectos != null)
                {
                    runOnUiThread()
                    {
                        proyectos = localProyectos
                        adapter.setProyectos(proyectos)
                        pintarCabecera()
                        if(esAdmin)
                        {
                            getTareasBloqueadas()
                        }
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        Avisos.errorApi(this@ProyectosActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@ProyectosActivity)
                }
            }
        }
    }

    // Solo ADMIN: cuántas tareas de todos los proyectos están bloqueadas
    fun getTareasBloqueadas()
    {
        val token = GestorSesion.cabecera(this)
        val tareasApi = RetrofitGetTareasClient.getInstance().create(ApiGetTareas::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = tareasApi.getTareas(token)
                val response = call.execute()
                val tareas = response.body()

                if(tareas != null)
                {
                    var bloqueadas = 0
                    for(tarea in tareas)
                    {
                        if(Formato.estaBloqueada(tarea.estado, tarea.bloqueada))
                        {
                            bloqueadas++
                        }
                    }
                    runOnUiThread()
                    {
                        findViewById<TextView>(R.id.LblProyectosBloqueadas).text = bloqueadas.toString()
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@ProyectosActivity)
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun pintarCabecera()
    {
        val lblVacia = findViewById<TextView>(R.id.LblProyectosVacia)
        if(proyectos.size == 0)
        {
            lblVacia.visibility = View.VISIBLE
        }
        else
        {
            lblVacia.visibility = View.GONE
        }

        if(esAdmin)
        {
            var enCurso = 0
            for(proyecto in proyectos)
            {
                if(proyecto.estado == "EN_CURSO")
                {
                    enCurso++
                }
            }
            findViewById<TextView>(R.id.LblProyectosEnCurso).text = enCurso.toString()
        }
        else
        {
            val lblSubtitulo = findViewById<TextView>(R.id.LblProyectosSubtitulo)
            if(proyectos.size == 1)
            {
                lblSubtitulo.text = getString(R.string.proyectos_subtitulo_tecnico_uno)
            }
            else
            {
                lblSubtitulo.text = getString(R.string.proyectos_subtitulo_tecnico, proyectos.size)
            }
        }
    }
}
