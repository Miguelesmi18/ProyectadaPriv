package com.example.proyectadamobileapp.activities

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.CheckBox
import android.widget.ImageButton
import android.widget.LinearLayout
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.Graficos
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.adapters.DependenciasAdapter
import com.example.proyectadamobileapp.api.ApiGetAsignaciones
import com.example.proyectadamobileapp.api.ApiGetTarea
import com.example.proyectadamobileapp.api.ApiSetEstadoTarea
import com.example.proyectadamobileapp.api.ApiSetSubtarea
import com.example.proyectadamobileapp.api.RetrofitGetAsignacionesClient
import com.example.proyectadamobileapp.api.RetrofitGetTareaClient
import com.example.proyectadamobileapp.api.RetrofitSetEstadoTareaClient
import com.example.proyectadamobileapp.api.RetrofitSetSubtareaClient
import com.example.proyectadamobileapp.datamodel.EstadoPeticion
import com.example.proyectadamobileapp.datamodel.SubtareaPeticion
import com.example.proyectadamobileapp.datamodel.Tarea
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// M04 · Detalle de tarea: cambiar el estado, ver las horas estimadas frente a las
// registradas, marcar la subtarea y ver de qué tareas depende. Desde aquí se registran
// horas (M05). Si está bloqueada (M04b), solo se puede dejar en «Por hacer».
// Solo puede cambiar algo el técnico que tiene la tarea asignada; el ADMIN y el resto
// de técnicos la ven en modo lectura.
class DetalleTareaActivity : AppCompatActivity()
{
    // Clave del extra con el id de la tarea (REGLA-0489-042)
    object tareaConstants
    {
        const val ID_TAREA = "ID_TAREA"
    }

    private var idTarea = 0
    private var tarea: Tarea? = null
    private var puedeEditar = false

    private lateinit var botonesEstado: Array<Button>
    private val estados = arrayOf(SharedData.POR_HACER, SharedData.EN_PROGRESO,
                                  SharedData.EN_REVISION, SharedData.HECHO)
    private lateinit var chkSubtarea: CheckBox
    private lateinit var adapterDependencias: DependenciasAdapter

    // Al volver de registrar horas con RESULT_OK se recarga la tarea
    private val getResult = registerForActivityResult(ActivityResultContracts.StartActivityForResult())
    {
        if(it.resultCode == RESULT_OK)
        {
            setResult(RESULT_OK)
            getTarea()
        }
    }

    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_detalle_tarea)

        idTarea = intent.getIntExtra(tareaConstants.ID_TAREA, 0)

        val btnVolver   = findViewById<ImageButton>(R.id.BtnDetalleVolver)
        val btnTablero  = findViewById<Button>(R.id.BtnDetalleTablero)
        val btnRegistrar = findViewById<Button>(R.id.BtnDetalleRegistrarHoras)
        chkSubtarea     = findViewById<CheckBox>(R.id.ChkDetalleSubtarea)

        botonesEstado = arrayOf(findViewById<Button>(R.id.BtnDetallePorHacer),
                                findViewById<Button>(R.id.BtnDetalleEnProgreso),
                                findViewById<Button>(R.id.BtnDetalleEnRevision),
                                findViewById<Button>(R.id.BtnDetalleHecho))

        val lstDependencias = findViewById<RecyclerView>(R.id.LstDetalleDependencias)
        adapterDependencias = DependenciasAdapter(this, listOf())
        lstDependencias.layoutManager = LinearLayoutManager(this)
        lstDependencias.adapter = adapterDependencias

        btnVolver.setOnClickListener()
        {
            finish()
        }

        btnTablero.setOnClickListener()
        {
            val actual = tarea
            if(actual != null)
            {
                val intent = Intent(this, TableroActivity::class.java)
                intent.putExtra(TableroActivity.proyectoConstants.ID_PROYECTO, actual.idProyecto)
                intent.putExtra(TableroActivity.proyectoConstants.NOMBRE, actual.nombreProyecto)
                startActivity(intent)
            }
        }

        for(i in 0..botonesEstado.size - 1)
        {
            val estado = estados[i]
            botonesEstado[i].setOnClickListener()
            {
                val actual = tarea
                if(actual != null && actual.estado != estado)
                {
                    setEstado(estado)
                }
            }
        }

        // Se usa el clic (y no el cambio de marca) para que no salte al pintar la tarea
        chkSubtarea.setOnClickListener()
        {
            setSubtarea(chkSubtarea.isChecked)
        }

        btnRegistrar.setOnClickListener()
        {
            val actual = tarea
            if(actual != null)
            {
                val intent = Intent(this, RegistrarHorasActivity::class.java)
                intent.putExtra(RegistrarHorasActivity.horasConstants.ID_TAREA, actual.idTarea)
                intent.putExtra(RegistrarHorasActivity.horasConstants.TITULO, actual.titulo)
                getResult.launch(intent)
            }
        }

        getTarea()
    }

    fun getTarea()
    {
        val token = GestorSesion.cabecera(this)
        val tareaApi = RetrofitGetTareaClient.getInstance().create(ApiGetTarea::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = tareaApi.getTarea(token, idTarea)
                val response = call.execute()
                val localTarea = response.body()

                if(localTarea != null)
                {
                    runOnUiThread()
                    {
                        tarea = localTarea
                        pintarTarea(localTarea)
                        getAsignaciones()
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        Avisos.errorApi(this@DetalleTareaActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@DetalleTareaActivity)
                }
            }
        }
    }

    // Horas estimadas y reales de cada responsable: el técnico ve las suyas
    fun getAsignaciones()
    {
        val token = GestorSesion.cabecera(this)
        val idUsuario = GestorSesion.getIdUsuario(this)
        val asignacionesApi = RetrofitGetAsignacionesClient.getInstance().create(ApiGetAsignaciones::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = asignacionesApi.getAsignaciones(token, idTarea)
                val response = call.execute()
                val asignaciones = response.body()

                if(asignaciones != null)
                {
                    var estimadas = -1.0
                    var reales = 0.0
                    for(asignacion in asignaciones)
                    {
                        if(asignacion.idUsuario == idUsuario)
                        {
                            estimadas = asignacion.horasEstimadas
                            reales = asignacion.horasReales
                        }
                    }

                    runOnUiThread()
                    {
                        if(estimadas >= 0)
                        {
                            pintarHoras(getString(R.string.detalle_tus_estimadas),
                                        getString(R.string.detalle_tus_horas), estimadas, reales)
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
                    Avisos.errorConexion(this@DetalleTareaActivity)
                }
            }
        }
    }

    // PATCH del estado. Si la tarea está bloqueada, la API responde 409 TAREA_BLOQUEADA
    fun setEstado(estado: String)
    {
        val token = GestorSesion.cabecera(this)
        val estadoApi = RetrofitSetEstadoTareaClient.getInstance().create(ApiSetEstadoTarea::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = estadoApi.setEstadoTarea(token, idTarea, EstadoPeticion(estado))
                val response = call.execute()
                val cambiada = response.body()

                if(cambiada != null)
                {
                    runOnUiThread()
                    {
                        // La lista de la pantalla anterior se tendrá que recargar
                        setResult(RESULT_OK)
                        Avisos.toast(this@DetalleTareaActivity, getString(R.string.detalle_estado_cambiado))
                        getTarea()
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        Avisos.errorApi(this@DetalleTareaActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@DetalleTareaActivity)
                }
            }
        }
    }

    // El técnico asignado marca o desmarca la subtarea (PUT /tareas/{id}/subtarea)
    fun setSubtarea(completada: Boolean)
    {
        val token = GestorSesion.cabecera(this)
        val subtareaApi = RetrofitSetSubtareaClient.getInstance().create(ApiSetSubtarea::class.java)

        GlobalScope.launch()
        {
            try
            {
                val call = subtareaApi.setSubtarea(token, idTarea, SubtareaPeticion(completada))
                val response = call.execute()
                val subtarea = response.body()

                if(subtarea != null)
                {
                    runOnUiThread()
                    {
                        setResult(RESULT_OK)
                        getTarea()
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        chkSubtarea.isChecked = !completada
                        Avisos.errorApi(this@DetalleTareaActivity, codigo)
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    chkSubtarea.isChecked = !completada
                    Avisos.errorConexion(this@DetalleTareaActivity)
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun pintarTarea(tarea: Tarea)
    {
        puedeEditar = !GestorSesion.esAdmin(this) && estaAsignada(tarea)
        val bloqueada = Formato.estaBloqueada(tarea.estado, tarea.bloqueada)

        findViewById<TextView>(R.id.LblDetalleTitulo).text = tarea.titulo
        findViewById<TextView>(R.id.LblDetalleSubtitulo).text =
            tarea.nombreProyecto + getString(R.string.separador) + Formato.fechaTarea(this, tarea)

        val lblResponsables = findViewById<TextView>(R.id.LblDetalleResponsables)
        if(tarea.responsables.size > 0)
        {
            lblResponsables.text = Formato.responsables(tarea)
            lblResponsables.visibility = View.VISIBLE
        }
        else
        {
            lblResponsables.visibility = View.GONE
        }

        val descripcion = tarea.descripcion
        val lblDescripcion = findViewById<TextView>(R.id.LblDetalleDescripcion)
        if(descripcion != null && descripcion != "")
        {
            lblDescripcion.text = descripcion
        }
        else
        {
            lblDescripcion.text = getString(R.string.detalle_sin_descripcion)
        }

        pintarBloqueo(tarea, bloqueada)
        pintarEstados(tarea, bloqueada)

        // Mientras no lleguen las asignaciones se ven las horas de toda la tarea
        pintarHoras(getString(R.string.detalle_estimadas), getString(R.string.detalle_horas_reales),
                    tarea.horasEstimadas, tarea.horasReales)

        val btnRegistrar = findViewById<Button>(R.id.BtnDetalleRegistrarHoras)
        if(puedeEditar)
        {
            btnRegistrar.visibility = View.VISIBLE
        }
        else
        {
            btnRegistrar.visibility = View.GONE
        }

        // Subtarea
        val laySubtarea = findViewById<LinearLayout>(R.id.LayDetalleSubtarea)
        val subtarea = tarea.subtarea
        if(subtarea != null)
        {
            laySubtarea.visibility = View.VISIBLE
            var hechas = 0
            if(subtarea.completada)
            {
                hechas = 1
            }
            findViewById<TextView>(R.id.LblDetalleSubtarea).text = getString(R.string.detalle_subtarea, hechas)
            chkSubtarea.text = subtarea.titulo
            chkSubtarea.isChecked = subtarea.completada
            chkSubtarea.isEnabled = puedeEditar
            // En modo lectura la casilla se ve más apagada, para que no parezca que se puede marcar
            if(puedeEditar)
            {
                chkSubtarea.alpha = 1.0f
            }
            else
            {
                chkSubtarea.alpha = 0.5f
            }
        }
        else
        {
            laySubtarea.visibility = View.GONE
        }

        // Dependencias
        val layDependencias = findViewById<LinearLayout>(R.id.LayDetalleDependencias)
        if(tarea.dependencias.size > 0)
        {
            layDependencias.visibility = View.VISIBLE
            findViewById<TextView>(R.id.LblDetalleDependencias).text =
                getString(R.string.detalle_depende_de, tarea.dependencias.size)
            adapterDependencias.setDependencias(tarea.dependencias)
        }
        else
        {
            layDependencias.visibility = View.GONE
        }
    }

    // M04b: aviso rojo con la primera tarea previa que falta por terminar
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun pintarBloqueo(tarea: Tarea, bloqueada: Boolean)
    {
        val layBloqueada = findViewById<LinearLayout>(R.id.LayDetalleBloqueada)
        if(bloqueada)
        {
            var pendientes = 0
            var primera = ""
            var estadoPrimera = ""
            for(dependencia in tarea.dependencias)
            {
                if(dependencia.estado != SharedData.HECHO)
                {
                    pendientes++
                    if(primera == "")
                    {
                        primera = dependencia.titulo
                        estadoPrimera = dependencia.estado
                    }
                }
            }
            layBloqueada.visibility = View.VISIBLE
            val lblTitulo = findViewById<TextView>(R.id.LblDetalleBloqueadaTitulo)
            if(pendientes == 1)
            {
                lblTitulo.text = getString(R.string.detalle_espera_a_uno)
            }
            else
            {
                lblTitulo.text = getString(R.string.detalle_espera_a, pendientes)
            }
            findViewById<TextView>(R.id.LblDetalleBloqueadaPrevia).text =
                primera + getString(R.string.separador) + Formato.textoEstado(this, estadoPrimera, false) +
                "\n" + getString(R.string.simbolo_desbloquea) + getString(R.string.detalle_se_desbloquea)
        }
        else
        {
            layBloqueada.visibility = View.GONE
        }
    }

    // Botones de estado: el actual marcado; los que no se pueden usar, apagados
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor y setBackgroundResource ponen los colores y fondos del manual de identidad (en clase solo Color.RED)
    fun pintarEstados(tarea: Tarea, bloqueada: Boolean)
    {
        for(i in 0..botonesEstado.size - 1)
        {
            val estado = estados[i]
            val boton = botonesEstado[i]

            // Cada chip lleva el color de su estado (M04); el actual, además, con borde
            if(estado == tarea.estado)
            {
                boton.setBackgroundResource(fondoActivo(estado))
            }
            else
            {
                boton.setBackgroundResource(Formato.fondoEstado(estado, false))
            }
            boton.setTextColor(Formato.colorTextoEstado(this, estado, false))

            // Bloqueada: solo se puede dejar en «Por hacer»
            val activo = puedeEditar && (!bloqueada || estado == SharedData.POR_HACER)
            boton.isEnabled = activo
            if(activo || estado == tarea.estado)
            {
                boton.alpha = 1.0f
            }
            else
            {
                boton.alpha = 0.4f
            }
        }

        val lblAviso = findViewById<TextView>(R.id.LblDetalleAviso)
        if(!puedeEditar)
        {
            lblAviso.text = getString(R.string.detalle_solo_lectura)
            lblAviso.visibility = View.VISIBLE
        }
        else if(bloqueada)
        {
            lblAviso.text = getString(R.string.detalle_aviso_bloqueo)
            lblAviso.visibility = View.VISIBLE
        }
        else
        {
            lblAviso.visibility = View.GONE
        }
    }

    fun pintarHoras(tituloEstimadas: String, tituloHoras: String, estimadas: Double, reales: Double)
    {
        var restantes = estimadas - reales
        if(restantes < 0)
        {
            restantes = 0.0
        }
        findViewById<TextView>(R.id.LblDetalleEstimadasTitulo).text = tituloEstimadas
        findViewById<TextView>(R.id.LblDetalleHorasTitulo).text = tituloHoras
        findViewById<TextView>(R.id.LblDetalleEstimadas).text = Formato.horas(estimadas)
        findViewById<TextView>(R.id.LblDetalleHoras).text = Formato.horas(reales)
        findViewById<TextView>(R.id.LblDetalleRestantes).text = Formato.horas(restantes)
        Graficos.barra(findViewById<View>(R.id.VwDetalleBarraRelleno),
                       findViewById<View>(R.id.VwDetalleBarraVacio),
                       reales, estimadas)
    }

    // ¿El usuario de la sesión es uno de los responsables de la tarea?
    fun estaAsignada(tarea: Tarea): Boolean
    {
        val idUsuario = GestorSesion.getIdUsuario(this)
        var asignada = false
        var i = 0
        while(i < tarea.responsables.size && !asignada)
        {
            if(tarea.responsables[i].idUsuario == idUsuario)
            {
                asignada = true
            }
            i++
        }
        return asignada
    }

    fun fondoActivo(estado: String): Int
    {
        var id = R.drawable.bg_estado_por_hacer_activo
        when(estado)
        {
            SharedData.EN_PROGRESO -> id = R.drawable.bg_estado_en_progreso_activo
            SharedData.EN_REVISION -> id = R.drawable.bg_estado_en_revision_activo
            SharedData.HECHO       -> id = R.drawable.bg_estado_hecho_activo
        }
        return id
    }
}
