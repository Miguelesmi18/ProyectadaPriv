package com.example.proyectadamobileapp

import android.content.Context
import com.example.proyectadamobileapp.datamodel.Sesion
import java.io.BufferedReader
import java.io.File
import java.io.FileReader
import java.io.FileWriter

// Guarda la sesión (los datos del login y el token) en la carpeta files de la app,
// como pide el enunciado para los datos locales. Así, al volver a abrir la app no hay
// que entrar otra vez (M01: si hay sesión guardada → pantalla principal).
// Se escribe un dato por línea con FileWriter y se lee con BufferedReader (0490_03).
object GestorSesion
{
    private val ARCHIVO = "sesion.txt"

    // Sesión en memoria mientras la app está abierta
    private var sesion: Sesion? = null

    fun guardar(context: Context, nueva: Sesion)
    {
        sesion = nueva

        val writer = FileWriter(File(context.filesDir, ARCHIVO))
        try
        {
            writer.write(nueva.idUsuario.toString() + "\n")
            writer.write(nueva.usuario + "\n")
            writer.write(nueva.nombre + "\n")
            writer.write(nueva.apellidos + "\n")
            writer.write(textoONada(nueva.email) + "\n")
            writer.write(nueva.rol + "\n")
            writer.write(nueva.token + "\n")
            writer.write(nueva.expira + "\n")
        }
        finally
        {
            writer.close()
        }
    }

    // Devuelve la sesión de memoria o, si la app se ha cerrado, la lee del archivo.
    // Si no hay sesión guardada devuelve null.
    fun getSesion(context: Context): Sesion?
    {
        if(sesion == null)
        {
            sesion = leer(context)
        }
        return sesion
    }

    fun hayArchivo(context: Context): Boolean
    {
        return File(context.filesDir, ARCHIVO).exists()
    }

    // Cerrar sesión: se borra el archivo
    fun borrar(context: Context)
    {
        sesion = null
        val archivo = File(context.filesDir, ARCHIVO)
        if(archivo.exists())
        {
            archivo.delete()
        }
    }

    // Valor de la cabecera Authorization que pide la API: "Bearer <token>"
    fun cabecera(context: Context): String
    {
        val actual = getSesion(context)
        var token = ""
        if(actual != null)
        {
            token = actual.token
        }
        return "Bearer " + token
    }

    fun esAdmin(context: Context): Boolean
    {
        val actual = getSesion(context)
        return actual != null && actual.rol == SharedData.ROL_ADMIN
    }

    fun getIdUsuario(context: Context): Int
    {
        val actual = getSesion(context)
        var id = 0
        if(actual != null)
        {
            id = actual.idUsuario
        }
        return id
    }

    // Tamaño en bytes de lo que la app guarda en la carpeta files (M09)
    fun tamanoDatosLocales(context: Context): Long
    {
        var total: Long = 0
        val archivos = context.filesDir.listFiles()
        if(archivos != null)
        {
            for(archivo in archivos)
            {
                total = total + archivo.length()
            }
        }
        return total
    }

    private fun leer(context: Context): Sesion?
    {
        var leida: Sesion? = null
        val archivo = File(context.filesDir, ARCHIVO)

        if(archivo.exists())
        {
            val lineas = mutableListOf<String>()
            val reader = BufferedReader(FileReader(archivo))
            try
            {
                var linea = reader.readLine()
                while(linea != null)
                {
                    lineas.add(linea)
                    linea = reader.readLine()
                }
            }
            finally
            {
                reader.close()
            }

            if(lineas.size >= 8)
            {
                var email: String? = lineas[4]
                if(email == "")
                {
                    email = null
                }
                leida = Sesion(lineas[0].toInt(), lineas[1], lineas[2], lineas[3],
                               email, lineas[5], lineas[6], lineas[7])
            }
        }
        return leida
    }

    private fun textoONada(texto: String?): String
    {
        var resultado = ""
        if(texto != null)
        {
            resultado = texto
        }
        return resultado
    }
}
