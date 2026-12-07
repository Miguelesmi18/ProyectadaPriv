package com.example.proyectadamobileapp.activities

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Fechas
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Graficos
import com.example.proyectadamobileapp.Navegacion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.adapters.TareasAdapter
import com.example.proyectadamobileapp.api.ApiGetMisHoras
import com.example.proyectadamobileapp.api.ApiGetMisTareas
import com.example.proyectadamobileapp.api.ApiGetTareas
import com.example.proyectadamobileapp.api.RetrofitGetMisHorasClient
import com.example.proyectadamobileapp.api.RetrofitGetMisTareasClient
import com.example.proyectadamobileapp.api.RetrofitGetTareasClient
import com.example.proyectadamobileapp.datamodel.Tarea
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M03 · Mis tareas (técnico): sus tareas asignadas, filtrables por estado, y arriba las
// horas que lleva hoy y esta semana.
// M12 · Tareas (administrador): todas las tareas, solo lectura.
// Clic en una tarea → detalle (M04).
class TareasActivity : AppCompatActivity()
{
    // Horas de referencia de una semana para la barra de la cabecera
    private val HORAS_SEMANA = 40.0

    private lateinit var lstTareas: RecyclerView
    private lateinit var adapter: TareasAdapter
    private lateinit var botonesFiltro: Array<Button>
    private val filtros = arrayOf(SharedData.TODAS, SharedData.POR_HACER, SharedData.EN_PROGRESO,
                                  SharedData.EN_REVISION, SharedData.HECHO, SharedData.BLOQUEADA)

    private var tareas: List<Tarea> = listOf()
    private var visibles: MutableList<Tarea> = mutableListOf()
    private var filtro = SharedData.TODAS
    private var esAdmin = false

    // Al volver del detalle, si se ha cambiado algo se recarga la lista desde la API
    private val getResult = registerForActivityResult(ActivityResultContracts.StartActivityForResult())
    {
        if(it.resultCode == RESULT_OK)
        {
            getTareas()
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_tareas)

        esAdmin = GestorSesion.esAdmin(this)
        val sesion = GestorSesion.getSesion(this)

        val lblTitulo = findViewById<TextView>(R.id.LblTareasTitulo)
        val lblAvatar = findViewById<TextView>(R.id.LblTareasAvatar)
        lstTareas     = findViewById<RecyclerView>(R.id.LstTareas)

        if(esAdmin)
        {
            lblTitulo.text = getString(R.string.tareas_titulo_admin)
        }
        else
        {
            lblTitulo.text = getString(R.string.tareas_titulo_tecnico)
        }
        if(sesion != null)
        {
            lblAvatar.text = Formato.iniciales(sesion.nombre, sesion.apellidos)
        }

        Navegacion.configurar(this,
                              findViewById<Button>(R.id.BtnTareasNav1),
                              findViewById<Button>(R.id.BtnTareasNav2),
                              findViewById<Button>(R.id.BtnTareasNav3),
                              findViewById<Button>(R.id.BtnTareasNav4),
                              Navegacion.TAREAS)

        var modo = Formato.CON_PROYECTO
        if(esAdmin)
        {
            modo = Formato.CON_LOS_DOS
        }
        adapter = TareasAdapter(this, visibles, modo)
        lstTareas.layoutManager = LinearLayoutManager(this)
        lstTareas.adapter = adapter

        adapter.setOnClickListener()
        {
            val tarea = visibles[lstTareas.getChildAdapterPosition(it)]
            val intent = Intent(this, DetalleTareaActivity::class.java)
            intent.putExtra(DetalleTareaActivity.tareaConstants.ID_TAREA, tarea.idTarea)
            getResult.launch(intent)
        }

        botonesFiltro = arrayOf(findViewById<Button>(R.id.BtnTareasTodas),
                                findViewById<Button>(R.id.BtnTareasPorHacer),
                                findViewById<Button>(R.id.BtnTareasEnProgreso),
                                findViewById<Button>(R.id.BtnTareasEnRevision),
                                findViewById<Button>(R.id.BtnTareasHecho),
                                findViewById<Button>(R.id.BtnTareasBloqueadas))

        for(i in 0..botonesFiltro.size - 1)
        {
            val filtroBoton = filtros[i]
            botonesFiltro[i].setOnClickListener()
            {
                filtrar(filtroBoton)
            }
        }

        botonesFiltro[0].text = getString(R.string.filtro_todas, 0)
        filtrar(SharedData.TODAS)
        getTareas()
    }

    // Carga las tareas desde la API: las del técnico o, si es ADMIN, todas.
    // Las llamadas a la API van una detrás de otra (las horas, cuando llegan las tareas),
    // nunca dos a la vez, porque la API usa una sola conexión a la base de datos.
    fun getTareas()
    {
        val token = GestorSesion.cabecera(this)
        val idUsuario = GestorSesion.getIdUsuario(this)
        val misTareasApi = RetrofitGetMisTareasClient.getInstance().create(ApiGetMisTareas::class.java)
        val tareasApi = RetrofitGetTareasClient.getInstance().create(ApiGetTareas::class.java)

        GlobalScope.launch()
        {
            try
            {
                var call = misTareasApi.getMisTareas(token, idUsuario)
                if(esAdmin)
                {
                    call = tareasApi.getTareas(token)
                }
                val response = call.execute()
                val localTareas = response.body()

                if(localTareas != null)
                {
                    runOnUiThread()
                    {
                        tareas = localTareas
                        pintarCabecera()
                        filtrar(filtro)
                        if(!esAdmin)
                        {
                            getMisHoras()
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
                        Avisos.errorApi(this@TareasActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@TareasActivity)
                }
            }
        }
    }

    // Horas que lleva el técnico hoy y desde el lunes (cabecera de M03)
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun getMisHoras()
    {
        val token = GestorSesion.cabecera(this)
        val idUsuario = GestorSesion.getIdUsuario(this)
        val hoy = Fechas.hoy()
        val horasApi = RetrofitGetMisHorasClient.getInstance().create(ApiGetMisHoras::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = horasApi.getMisHoras(token, idUsuario, Fechas.lunesDeEstaSemana(), hoy)
                val response = call.execute()
                val registros = response.body()

                if(registros != null)
                {
                    var horasHoy = 0.0
                    var horasSemana = 0.0
                    for(registro in registros)
                    {
                        horasSemana = horasSemana + registro.horas
                        if(registro.fecha == hoy)
                        {
                            horasHoy = horasHoy + registro.horas
                        }
                    }

                    runOnUiThread()
                    {
                        findViewById<TextView>(R.id.LblTareasCabeceraEtiqueta).text = getString(R.string.tareas_hoy_llevas)
                        findViewById<TextView>(R.id.LblTareasCabeceraValor).text = Formato.horas(horasHoy)
                        findViewById<TextView>(R.id.LblTareasCabeceraDerecha).text =
                            getString(R.string.tareas_semana, Formato.horas(horasSemana))
                        Graficos.barra(findViewById<View>(R.id.VwTareasBarraRelleno),
                                       findViewById<View>(R.id.VwTareasBarraVacio),
                                       horasSemana, HORAS_SEMANA)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@TareasActivity)
                }
            }
        }
    }

    // Subtítulo y, para el ADMIN, la cabecera con las tareas abiertas, bloqueadas y hechas
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun pintarCabecera()
    {
        val lblSubtitulo = findViewById<TextView>(R.id.LblTareasSubtitulo)
        botonesFiltro[0].text = getString(R.string.filtro_todas, tareas.size)

        if(esAdmin)
        {
            var abiertas = 0
            var bloqueadas = 0
            var hechas = 0
            for(tarea in tareas)
            {
                if(tarea.estado == SharedData.HECHO)
                {
                    hechas++
                }
                else
                {
                    abiertas++
                    if(tarea.bloqueada)
                    {
                        bloqueadas++
                    }
                }
            }

            lblSubtitulo.text = getString(R.string.tareas_subtitulo_admin)
            findViewById<TextView>(R.id.LblTareasCabeceraEtiqueta).text = getString(R.string.tareas_abiertas)
            findViewById<TextView>(R.id.LblTareasCabeceraValor).text = abiertas.toString()
            findViewById<TextView>(R.id.LblTareasCabeceraDerecha).text =
                getString(R.string.tareas_bloqueadas_hechas, bloqueadas, hechas)
            Graficos.barra(findViewById<View>(R.id.VwTareasBarraRelleno),
                           findViewById<View>(R.id.VwTareasBarraVacio),
                           hechas.toDouble(), tareas.size.toDouble())
        }
        else
        {
            // En cuántos proyectos distintos tiene tareas
            val proyectos = mutableListOf<Int>()
            for(tarea in tareas)
            {
                if(!proyectos.contains(tarea.idProyecto))
                {
                    proyectos.add(tarea.idProyecto)
                }
            }
            if(proyectos.size == 1)
            {
                lblSubtitulo.text = getString(R.string.tareas_subtitulo_tecnico_uno)
            }
            else
            {
                lblSubtitulo.text = getString(R.string.tareas_subtitulo_tecnico, proyectos.size)
            }
        }
    }

    // Deja en la lista solo las tareas del filtro elegido y marca su botón
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor y setBackgroundResource ponen los colores y fondos del manual de identidad (en clase solo Color.RED)
    fun filtrar(nuevoFiltro: String)
    {
        filtro = nuevoFiltro
        visibles.clear()
        for(tarea in tareas)
        {
            if(cumpleFiltro(tarea))
            {
                visibles.add(tarea)
            }
        }
        adapter.setTareas(visibles)

        val lblVacia = findViewById<TextView>(R.id.LblTareasVacia)
        if(visibles.size == 0)
        {
            lblVacia.visibility = View.VISIBLE
        }
        else
        {
            lblVacia.visibility = View.GONE
        }

        for(i in 0..botonesFiltro.size - 1)
        {
            if(filtros[i] == filtro)
            {
                botonesFiltro[i].setBackgroundResource(R.drawable.bg_chip_activo)
                botonesFiltro[i].setTextColor(getColor(R.color.blanco))
            }
            else
            {
                botonesFiltro[i].setBackgroundResource(R.drawable.bg_chip)
                botonesFiltro[i].setTextColor(getColor(R.color.grafito))
            }
        }
    }

    fun cumpleFiltro(tarea: Tarea): Boolean
    {
        var cumple = false
        when(filtro)
        {
            SharedData.TODAS     -> cumple = true
            SharedData.BLOQUEADA -> cumple = Formato.estaBloqueada(tarea.estado, tarea.bloqueada)
            else                 -> cumple = tarea.estado == filtro
        }
        return cumple
    }
}
