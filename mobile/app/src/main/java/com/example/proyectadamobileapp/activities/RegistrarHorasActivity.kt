package com.example.proyectadamobileapp.activities

import android.os.Bundle
import android.widget.Button
import android.widget.EditText
import android.widget.ImageButton
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import com.example.proyectadamobileapp.Avisos
import com.example.proyectadamobileapp.Fechas
import com.example.proyectadamobileapp.Formato
import com.example.proyectadamobileapp.GestorSesion
import com.example.proyectadamobileapp.R
import com.example.proyectadamobileapp.api.ApiAddRegistroHoras
import com.example.proyectadamobileapp.api.RetrofitAddRegistroHorasClient
import com.example.proyectadamobileapp.datamodel.RegistroHorasPeticion
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.launch

// Esta parte es de información externa que no sale en los vídeos
// Por qué: DatePickerDialog es el diálogo de Android para elegir la fecha sin escribirla a mano
import android.app.DatePickerDialog

// M05 · Registrar horas. Se abre desde el detalle (M04) con registerForActivityResult:
// si se guardan, vuelve con RESULT_OK para que el detalle se recargue (REGLA-0489-047).
class RegistrarHorasActivity : AppCompatActivity()
{
    // Claves de los extras (REGLA-0489-042)
    object horasConstants
    {
        const val ID_TAREA = "ID_TAREA"
        const val TITULO   = "TITULO"
    }

    // La API admite entre 0 y 24 horas por registro
    private val MINIMO = 0.5
    private val MAXIMO = 24.0

    private var idTarea = 0
    private var horas = 1.0
    private var fecha = Fechas.hoy()

    private lateinit var lblHoras: TextView
    private lateinit var lblFecha: TextView
    private lateinit var btnGuardar: Button

    override fun onCreate(savedInstanceState: Bundle?)
    {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_registrar_horas)

        idTarea = intent.getIntExtra(horasConstants.ID_TAREA, 0)
        val titulo = intent.getStringExtra(horasConstants.TITULO)

        val lblTarea       = findViewById<TextView>(R.id.LblRegistrarTarea)
        val btnCerrar      = findViewById<ImageButton>(R.id.BtnRegistrarCerrar)
        val btnMenos       = findViewById<Button>(R.id.BtnRegistrarMenos)
        val btnMas         = findViewById<Button>(R.id.BtnRegistrarMas)
        val txtComentario  = findViewById<EditText>(R.id.TxtRegistrarComentario)
        lblHoras           = findViewById<TextView>(R.id.LblRegistrarHoras)
        lblFecha           = findViewById<TextView>(R.id.LblRegistrarFecha)
        btnGuardar         = findViewById<Button>(R.id.BtnRegistrarGuardar)

        if(titulo != null)
        {
            lblTarea.text = titulo
        }
        pintarFecha()
        pintarHoras()

        btnCerrar.setOnClickListener()
        {
            setResult(RESULT_CANCELED)
            finish()
        }

        lblFecha.setOnClickListener()
        {
            elegirFecha()
        }

        btnMenos.setOnClickListener()
        {
            if(horas > MINIMO)
            {
                horas = horas - 0.5
                pintarHoras()
            }
        }

        btnMas.setOnClickListener()
        {
            if(horas < MAXIMO)
            {
                horas = horas + 0.5
                pintarHoras()
            }
        }

        // Atajos con las cantidades más habituales
        val botonesRapidos = arrayOf(findViewById<Button>(R.id.BtnRegistrar05),
                                     findViewById<Button>(R.id.BtnRegistrar1),
                                     findViewById<Button>(R.id.BtnRegistrar2),
                                     findViewById<Button>(R.id.BtnRegistrar4))
        val valores = arrayOf(0.5, 1.0, 2.0, 4.0)
        for(i in 0..botonesRapidos.size - 1)
        {
            val valor = valores[i]
            botonesRapidos[i].setOnClickListener()
            {
                horas = valor
                pintarHoras()
            }
        }

        btnGuardar.setOnClickListener()
        {
            if(!Fechas.esFutura(fecha))
            {
                addRegistroHoras(txtComentario.text.toString())
            }
            else
            {
                Avisos.toast(this, getString(R.string.registrar_fecha_futura))
            }
        }
    }

    fun addRegistroHoras(comentario: String)
    {
        val token = GestorSesion.cabecera(this)
        val horasApi = RetrofitAddRegistroHorasClient.getInstance().create(ApiAddRegistroHoras::class.java)
        val peticion = RegistroHorasPeticion(idTarea, fecha, horas, comentario)
        btnGuardar.isEnabled = false

        GlobalScope.launch()
        {
            try
            {
                val call = horasApi.addRegistroHoras(token, peticion)
                val response = call.execute()
                val registro = response.body()

                if(registro != null)
                {
                    runOnUiThread()
                    {
                        Avisos.toast(this@RegistrarHorasActivity, getString(R.string.registrar_guardadas))
                        setResult(RESULT_OK)
                        finish()
                    }
                }
                else
                {
                    // Esta parte es de información externa que no sale en los vídeos
                    // Por qué: response.code() es el código HTTP de la respuesta, para avisar distinto con 401, 403, 404 o 409
                    val codigo = response.code()
                    runOnUiThread()
                    {
                        Avisos.errorApi(this@RegistrarHorasActivity, codigo)
                        btnGuardar.isEnabled = true
                    }
                }
            }
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: sin red, execute() lanza una excepción y la app se cerraría; así se avisa con un Toast
            catch(e: Exception)
            {
                runOnUiThread()
                {
                    Avisos.errorConexion(this@RegistrarHorasActivity)
                    btnGuardar.isEnabled = true
                }
            }
        }
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: DatePickerDialog deja elegir la fecha sin escribirla a mano (el mes va de 0 a 11, por eso se suma 1)
    fun elegirFecha()
    {
        val dialogo = DatePickerDialog(this,
            {
                _, anyo, mes, dia ->

                fecha = Fechas.crear(anyo, mes + 1, dia)
                pintarFecha()
            },
            Fechas.anyo(fecha), Fechas.mes(fecha) - 1, Fechas.dia(fecha))
        dialogo.show()
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getString(R.string.x, arg) rellena los %1$s del texto, porque el orden de las palabras cambia entre castellano, catalán e inglés
    fun pintarFecha()
    {
        if(fecha == Fechas.hoy())
        {
            lblFecha.text = getString(R.string.registrar_hoy, Formato.fechaLarga(fecha))
        }
        else
        {
            lblFecha.text = Formato.fechaLarga(fecha)
        }
    }

    fun pintarHoras()
    {
        lblHoras.text = Formato.horas(horas)
    }
}
