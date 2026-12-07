package com.example.proyectadamobileapp.activities

import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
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
import com.example.proyectadamobileapp.adapters.HechasAdapter
import com.example.proyectadamobileapp.api.ApiGetMisHoras
import com.example.proyectadamobileapp.api.ApiGetMisTareas
import com.example.proyectadamobileapp.api.ApiGetTareas
import com.example.proyectadamobileapp.api.RetrofitGetMisHorasClient
import com.example.proyectadamobileapp.api.RetrofitGetMisTareasClient
import com.example.proyectadamobileapp.api.RetrofitGetTareasClient
import com.example.proyectadamobileapp.datamodel.RegistroHoras
import com.example.proyectadamobileapp.datamodel.Tarea
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M08 · Resumen y estadísticas, con gráficos hechos con barras (sin librerías).
// Técnico: sus horas de la semana, el mes o en total, las horas de los últimos 7 días y
// sus tareas finalizadas con las horas reales frente a las estimadas.
// ADMIN: lo mismo para todas las tareas, con un gráfico de tareas por estado.
class ResumenActivity : AppCompatActivity()
{
    private val SEMANA = 7
    private val MES    = 30
    private val TOTAL  = 0

    private var esAdmin = false
    private var periodo = SEMANA
    private var tareas: List<Tarea> = listOf()
    private var registros: List<RegistroHoras> = listOf()

    private lateinit var adapter: HechasAdapter
    private lateinit var botonesPeriodo: Array<Button>
    private val periodos = arrayOf(SEMANA, MES, TOTAL)

    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_resumen)

        esAdmin = GestorSesion.esAdmin(this)

        Navegacion.configurar(this,
                              findViewById<Button>(R.id.BtnResumenNav1),
                              findViewById<Button>(R.id.BtnResumenNav2),
                              findViewById<Button>(R.id.BtnResumenNav3),
                              findViewById<Button>(R.id.BtnResumenNav4),
                              Navegacion.RESUMEN)

        val lstFinalizadas = findViewById<RecyclerView>(R.id.LstResumenFinalizadas)
        adapter = HechasAdapter(this, listOf())
        lstFinalizadas.layoutManager = LinearLayoutManager(this)
        lstFinalizadas.adapter = adapter

        botonesPeriodo = arrayOf(findViewById<Button>(R.id.BtnResumenSemana),
                                 findViewById<Button>(R.id.BtnResumenMes),
                                 findViewById<Button>(R.id.BtnResumenTotal))
        for(i in 0..botonesPeriodo.size - 1)
        {
            val periodoBoton = periodos[i]
            botonesPeriodo[i].setOnClickListener()
            {
                periodo = periodoBoton
                pintarTecnico()
            }
        }

        val lblSubtitulo = findViewById<TextView>(R.id.LblResumenSubtitulo)
        if(esAdmin)
        {
            lblSubtitulo.text = getString(R.string.resumen_subtitulo_admin)
            findViewById<LinearLayout>(R.id.LayResumenPeriodo).visibility = View.GONE
            findViewById<TextView>(R.id.LblResumenGrafico).text = getString(R.string.resumen_tareas_por_estado)
        }
        else
        {
            lblSubtitulo.text = getString(R.string.resumen_subtitulo_tecnico)
            findViewById<TextView>(R.id.LblResumenGrafico).text = getString(R.string.resumen_ultimos_7_dias)
        }

        getTareas()
    }

    // Las tareas del técnico o, si es ADMIN, todas. Al técnico, cuando llegan, se le
    // piden sus horas: las llamadas van una detrás de otra porque la API usa una sola
    // conexión a la base de datos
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
                        if(esAdmin)
                        {
                            pintarAdmin()
                        }
                        else
                        {
                            pintarTecnico()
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
                        Avisos.errorApi(this@ResumenActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@ResumenActivity)
                }
            }
        }
    }

    // Todas las horas que ha imputado el técnico; los periodos se calculan aquí
    fun getMisHoras()
    {
        val token = GestorSesion.cabecera(this)
        val idUsuario = GestorSesion.getIdUsuario(this)
        val horasApi = RetrofitGetMisHorasClient.getInstance().create(ApiGetMisHoras::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = horasApi.getMisHoras(token, idUsuario, "2000-01-01", Fechas.hoy())
                val response = call.execute()
                val localRegistros = response.body()

                if(localRegistros != null)
                {
                    runOnUiThread()
                    {
                        registros = localRegistros
                        pintarTecnico()
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@ResumenActivity)
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor y setBackgroundResource ponen los colores y fondos del manual de identidad (en clase solo Color.RED)
    fun pintarTecnico()
    {
        // Botón del periodo elegido
        for(i in 0..botonesPeriodo.size - 1)
        {
            if(periodos[i] == periodo)
            {
                botonesPeriodo[i].setBackgroundResource(R.drawable.bg_chip_activo)
                botonesPeriodo[i].setTextColor(getColor(R.color.blanco))
            }
            else
            {
                botonesPeriodo[i].setBackgroundResource(R.drawable.bg_chip)
                botonesPeriodo[i].setTextColor(getColor(R.color.grafito))
            }
        }

        // Desde qué fecha cuenta el periodo ("" = desde siempre). Las fechas "YYYY-MM-DD"
        // se pueden comparar como texto
        var desde = ""
        if(periodo != TOTAL)
        {
            desde = Fechas.sumarDias(Fechas.hoy(), 1 - periodo)
        }

        // Horas del periodo y en cuántos días distintos se ha trabajado
        var horas = 0.0
        val dias = mutableListOf<String>()
        for(registro in registros)
        {
            if(registro.fecha >= desde)
            {
                horas = horas + registro.horas
                if(!dias.contains(registro.fecha))
                {
                    dias.add(registro.fecha)
                }
            }
        }
        var media = 0.0
        if(dias.size > 0)
        {
            media = horas / dias.size
        }

        // Tareas finalizadas en el periodo y desviación de sus horas sobre lo estimado
        val hechas = mutableListOf<Tarea>()
        var estimadas = 0.0
        var reales = 0.0
        for(tarea in tareas)
        {
            if(tarea.estado == SharedData.HECHO && fechaFin(tarea) >= desde)
            {
                hechas.add(tarea)
                estimadas = estimadas + tarea.horasEstimadas
                reales = reales + tarea.horasReales
            }
        }

        pintarDato(1, getString(R.string.resumen_horas), Formato.horas(horas))
        pintarDato(2, getString(R.string.resumen_tareas_hechas), hechas.size.toString())
        pintarDato(3, getString(R.string.resumen_media_diaria), Formato.horas(media))
        pintarDato(4, getString(R.string.resumen_desviacion), desviacion(estimadas, reales))

        // Gráfico: horas de cada uno de los últimos 7 días (hoy en ámbar)
        val valores = arrayOf(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)
        val etiquetas = arrayOf("", "", "", "", "", "", "")
        val colores = arrayOf(0, 0, 0, 0, 0, 0, 0)
        for(i in 0..6)
        {
            val fecha = Fechas.sumarDias(Fechas.hoy(), i - 6)
            for(registro in registros)
            {
                if(registro.fecha == fecha)
                {
                    valores[i] = valores[i] + registro.horas
                }
            }
            etiquetas[i] = letraDia(Fechas.diaSemana(fecha)) + "\n" + Formato.horas(valores[i])
            colores[i] = getColor(R.color.azul_proyecta)
        }
        colores[6] = getColor(R.color.ambar_impulso)
        pintarGrafico(valores, etiquetas, colores)

        pintarFinalizadas(hechas)
    }

    fun pintarAdmin()
    {
        // Tareas por columna del tablero: por hacer, en progreso, en revisión, hecho y bloqueadas
        val valores = arrayOf(0.0, 0.0, 0.0, 0.0, 0.0)
        var horasReales = 0.0
        val hechas = mutableListOf<Tarea>()

        for(tarea in tareas)
        {
            horasReales = horasReales + tarea.horasReales
            if(Formato.estaBloqueada(tarea.estado, tarea.bloqueada))
            {
                valores[4]++
            }
            else
            {
                when(tarea.estado)
                {
                    SharedData.POR_HACER   -> valores[0]++
                    SharedData.EN_PROGRESO -> valores[1]++
                    SharedData.EN_REVISION -> valores[2]++
                    SharedData.HECHO       -> valores[3]++
                }
            }
            if(tarea.estado == SharedData.HECHO)
            {
                hechas.add(tarea)
            }
        }

        val abiertas = tareas.size - hechas.size
        pintarDato(1, getString(R.string.resumen_tareas_abiertas), abiertas.toString())
        pintarDato(2, getString(R.string.resumen_tareas_hechas), hechas.size.toString())
        pintarDato(3, getString(R.string.resumen_bloqueadas), valores[4].toInt().toString())
        pintarDato(4, getString(R.string.resumen_horas_reales), Formato.horas(horasReales))

        val estados = arrayOf(SharedData.POR_HACER, SharedData.EN_PROGRESO, SharedData.EN_REVISION,
                              SharedData.HECHO, SharedData.POR_HACER)
        val etiquetas = arrayOf("", "", "", "", "")
        val colores = arrayOf(0, 0, 0, 0, 0)
        for(i in 0..4)
        {
            val bloqueada = i == 4
            etiquetas[i] = Formato.textoEstado(this, estados[i], bloqueada) + "\n" + valores[i].toInt()
            colores[i] = Formato.colorEstado(this, estados[i], bloqueada)
        }
        pintarGrafico(valores, etiquetas, colores)

        pintarFinalizadas(hechas)
    }

    // Uno de los cuatro recuadros de datos (1 a 4)
    fun pintarDato(numero: Int, titulo: String, valor: String)
    {
        var idTitulo = R.id.LblResumenDato1Titulo
        var idValor = R.id.LblResumenDato1
        when(numero)
        {
            2 ->
            {
                idTitulo = R.id.LblResumenDato2Titulo
                idValor = R.id.LblResumenDato2
            }
            3 ->
            {
                idTitulo = R.id.LblResumenDato3Titulo
                idValor = R.id.LblResumenDato3
            }
            4 ->
            {
                idTitulo = R.id.LblResumenDato4Titulo
                idValor = R.id.LblResumenDato4
            }
        }
        findViewById<TextView>(idTitulo).text = titulo
        findViewById<TextView>(idValor).text = valor
    }

    // Gráfico de barras: hasta 7 columnas; las que sobran se esconden
    fun pintarGrafico(valores: Array<Double>, etiquetas: Array<String>, colores: Array<Int>)
    {
        val columnas = arrayOf(R.id.LayResumenColumna1, R.id.LayResumenColumna2, R.id.LayResumenColumna3,
                               R.id.LayResumenColumna4, R.id.LayResumenColumna5, R.id.LayResumenColumna6,
                               R.id.LayResumenColumna7)
        val barras = arrayOf(R.id.VwResumenBarra1, R.id.VwResumenBarra2, R.id.VwResumenBarra3,
                             R.id.VwResumenBarra4, R.id.VwResumenBarra5, R.id.VwResumenBarra6,
                             R.id.VwResumenBarra7)
        val vacios = arrayOf(R.id.VwResumenVacio1, R.id.VwResumenVacio2, R.id.VwResumenVacio3,
                             R.id.VwResumenVacio4, R.id.VwResumenVacio5, R.id.VwResumenVacio6,
                             R.id.VwResumenVacio7)
        val textos = arrayOf(R.id.LblResumenColumna1, R.id.LblResumenColumna2, R.id.LblResumenColumna3,
                             R.id.LblResumenColumna4, R.id.LblResumenColumna5, R.id.LblResumenColumna6,
                             R.id.LblResumenColumna7)

        // La barra más alta ocupa toda la altura
        var maximo = 0.0
        for(valor in valores)
        {
            if(valor > maximo)
            {
                maximo = valor
            }
        }

        for(i in 0..columnas.size - 1)
        {
            val columna = findViewById<LinearLayout>(columnas[i])
            if(i < valores.size)
            {
                columna.visibility = View.VISIBLE
                val barra = findViewById<View>(barras[i])
                barra.setBackgroundColor(colores[i])
                Graficos.barra(barra, findViewById<View>(vacios[i]), valores[i], maximo)
                findViewById<TextView>(textos[i]).text = etiquetas[i]
            }
            else
            {
                columna.visibility = View.GONE
            }
        }
    }

    fun pintarFinalizadas(hechas: List<Tarea>)
    {
        adapter.setTareas(hechas)
        val lblSin = findViewById<TextView>(R.id.LblResumenSinFinalizadas)
        if(hechas.size == 0)
        {
            lblSin.visibility = View.VISIBLE
        }
        else
        {
            lblSin.visibility = View.GONE
        }
    }

    // "+6 %" si se han usado más horas de las estimadas, "-10 %" si menos
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun desviacion(estimadas: Double, reales: Double): String
    {
        var texto = getString(R.string.sin_valor)
        if(estimadas > 0)
        {
            val porcentaje = Math.round((reales - estimadas) * 100 / estimadas).toInt()
            texto = getString(R.string.porcentaje, porcentaje)
            if(porcentaje > 0)
            {
                texto = getString(R.string.signo_mas) + texto
            }
        }
        return texto
    }

    // Fecha en que se terminó la tarea (si no la tiene, la prevista)
    fun fechaFin(tarea: Tarea): String
    {
        var fecha = ""
        val real = tarea.fechaFinReal
        val prevista = tarea.fechaFinPrev
        if(real != null)
        {
            fecha = real
        }
        else if(prevista != null)
        {
            fecha = prevista
        }
        return fecha
    }

    fun letraDia(dia: Int): String
    {
        var id = R.string.resumen_dia_lunes
        when(dia)
        {
            1 -> id = R.string.resumen_dia_martes
            2 -> id = R.string.resumen_dia_miercoles
            3 -> id = R.string.resumen_dia_jueves
            4 -> id = R.string.resumen_dia_viernes
            5 -> id = R.string.resumen_dia_sabado
            6 -> id = R.string.resumen_dia_domingo
        }
        return getString(id)
    }
}
