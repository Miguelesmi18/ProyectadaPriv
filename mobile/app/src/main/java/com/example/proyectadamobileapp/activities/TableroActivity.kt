package com.example.proyectadamobileapp.activities

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.ImageButton
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.adapters.TareasAdapter
import com.example.proyectadamobileapp.api.ApiGetResumenProyecto
import com.example.proyectadamobileapp.api.ApiGetTareasProyecto
import com.example.proyectadamobileapp.api.RetrofitGetResumenProyectoClient
import com.example.proyectadamobileapp.api.RetrofitGetTareasProyectoClient
import com.example.proyectadamobileapp.datamodel.Tarea
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M07 · Tablero del proyecto: las tareas repartidas en columnas por estado. Las tareas
// bloqueadas van en su propia columna (se calcula, no es un estado). Es de consulta:
// el estado se cambia desde el detalle (M04). Clic en una tarea → detalle.
class TableroActivity : AppCompatActivity()
{
    // Claves de los extras (REGLA-0489-042)
    object proyectoConstants
    {
        const val ID_PROYECTO = "ID_PROYECTO"
        const val NOMBRE      = "NOMBRE"
    }

    private var idProyecto = 0
    private lateinit var lstTablero: RecyclerView
    private lateinit var adapter: TareasAdapter
    private lateinit var botonesColumna: Array<Button>
    private val columnas = arrayOf(SharedData.POR_HACER, SharedData.EN_PROGRESO, SharedData.EN_REVISION,
                                   SharedData.HECHO, SharedData.BLOQUEADA)

    private var tareas: List<Tarea> = listOf()
    private var visibles: MutableList<Tarea> = mutableListOf()
    private var columna = SharedData.EN_PROGRESO

    private val getResult = registerForActivityResult(ActivityResultContracts.StartActivityForResult())
    {
        if(it.resultCode == RESULT_OK)
        {
            getTareasProyecto()
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_tablero)

        idProyecto = intent.getIntExtra(proyectoConstants.ID_PROYECTO, 0)
        val nombre = intent.getStringExtra(proyectoConstants.NOMBRE)

        val btnVolver = findViewById<ImageButton>(R.id.BtnTableroVolver)
        lstTablero = findViewById<RecyclerView>(R.id.LstTablero)

        if(nombre != null)
        {
            findViewById<TextView>(R.id.LblTableroTitulo).text = getString(R.string.tablero_titulo, nombre)
        }

        btnVolver.setOnClickListener()
        {
            finish()
        }

        adapter = TareasAdapter(this, visibles, Formato.CON_RESPONSABLES)
        lstTablero.layoutManager = LinearLayoutManager(this)
        lstTablero.adapter = adapter

        adapter.setOnClickListener()
        {
            val tarea = visibles[lstTablero.getChildAdapterPosition(it)]
            val intent = Intent(this, DetalleTareaActivity::class.java)
            intent.putExtra(DetalleTareaActivity.tareaConstants.ID_TAREA, tarea.idTarea)
            getResult.launch(intent)
        }

        botonesColumna = arrayOf(findViewById<Button>(R.id.BtnTableroPorHacer),
                                 findViewById<Button>(R.id.BtnTableroEnProgreso),
                                 findViewById<Button>(R.id.BtnTableroEnRevision),
                                 findViewById<Button>(R.id.BtnTableroHecho),
                                 findViewById<Button>(R.id.BtnTableroBloqueadas))

        for(i in 0..botonesColumna.size - 1)
        {
            val columnaBoton = columnas[i]
            botonesColumna[i].setOnClickListener()
            {
                mostrarColumna(columnaBoton)
            }
        }

        mostrarColumna(columna)
        getTareasProyecto()
    }

    // Cuando llegan las tareas se pide el resumen: las llamadas van una detrás de otra
    // porque la API usa una sola conexión a la base de datos
    fun getTareasProyecto()
    {
        val token = GestorSesion.cabecera(this)
        val tareasApi = RetrofitGetTareasProyectoClient.getInstance().create(ApiGetTareasProyecto::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = tareasApi.getTareasProyecto(token, idProyecto)
                val response = call.execute()
                val localTareas = response.body()

                if(localTareas != null)
                {
                    runOnUiThread()
                    {
                        tareas = localTareas
                        mostrarColumna(columna)
                        getResumenProyecto()
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        Avisos.errorApi(this@TableroActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@TableroActivity)
                }
            }
        }
    }

    // Resumen del proyecto: total de tareas, progreso, horas y (solo ADMIN) costes
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun getResumenProyecto()
    {
        val token = GestorSesion.cabecera(this)
        val resumenApi = RetrofitGetResumenProyectoClient.getInstance().create(ApiGetResumenProyecto::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = resumenApi.getResumenProyecto(token, idProyecto)
                val response = call.execute()
                val resumen = response.body()

                if(resumen != null)
                {
                    runOnUiThread()
                    {
                        findViewById<TextView>(R.id.LblTableroTitulo).text =
                            getString(R.string.tablero_titulo, resumen.nombre)
                        findViewById<TextView>(R.id.LblTableroSubtitulo).text =
                            getString(R.string.tablero_subtitulo, resumen.totalTareas, resumen.progreso)
                        findViewById<TextView>(R.id.LblTableroHoras).text =
                            getString(R.string.tablero_horas, Formato.horas(resumen.horasEstimadas),
                                      Formato.horas(resumen.horasReales))

                        // Para el técnico el presupuesto y el coste llegan a null
                        val lblCostes = findViewById<TextView>(R.id.LblTableroCostes)
                        if(resumen.presupuesto != null)
                        {
                            lblCostes.text = getString(R.string.tablero_costes, Formato.euros(resumen.presupuesto),
                                                       Formato.euros(resumen.costeReal))
                            lblCostes.visibility = View.VISIBLE
                        }
                        else
                        {
                            lblCostes.visibility = View.GONE
                        }
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@TableroActivity)
                }
            }
        }
    }

    // Enseña las tareas de una columna y pone en cada botón cuántas tiene
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto (el orden de las palabras cambia entre idiomas) y getColor y setBackgroundResource ponen los colores del manual de identidad (en clase solo Color.RED)
    fun mostrarColumna(nueva: String)
    {
        columna = nueva
        visibles.clear()
        val cuenta = arrayOf(0, 0, 0, 0, 0)

        for(tarea in tareas)
        {
            val suya = columnaDe(tarea)
            for(i in 0..columnas.size - 1)
            {
                if(columnas[i] == suya)
                {
                    cuenta[i]++
                }
            }
            if(suya == columna)
            {
                visibles.add(tarea)
            }
        }
        adapter.setTareas(visibles)

        for(i in 0..botonesColumna.size - 1)
        {
            val texto = textoColumna(columnas[i])
            botonesColumna[i].text = getString(R.string.tablero_columna, texto, cuenta[i])
            if(columnas[i] == columna)
            {
                botonesColumna[i].setBackgroundResource(R.drawable.bg_chip_activo)
                botonesColumna[i].setTextColor(getColor(R.color.blanco))
                findViewById<TextView>(R.id.LblTableroColumna).text = texto
            }
            else
            {
                botonesColumna[i].setBackgroundResource(R.drawable.bg_chip)
                botonesColumna[i].setTextColor(getColor(R.color.grafito))
            }
        }

        val lblVacia = findViewById<TextView>(R.id.LblTableroVacia)
        if(visibles.size == 0)
        {
            lblVacia.visibility = View.VISIBLE
        }
        else
        {
            lblVacia.visibility = View.GONE
        }
    }

    // Columna en la que va una tarea: las bloqueadas (sin hacer) van aparte
    fun columnaDe(tarea: Tarea): String
    {
        var suya = tarea.estado
        if(Formato.estaBloqueada(tarea.estado, tarea.bloqueada))
        {
            suya = SharedData.BLOQUEADA
        }
        return suya
    }

    fun textoColumna(columna: String): String
    {
        var texto = ""
        if(columna == SharedData.BLOQUEADA)
        {
            texto = getString(R.string.filtro_bloqueadas)
        }
        else
        {
            texto = Formato.textoEstado(this, columna, false)
        }
        return texto
    }
}
