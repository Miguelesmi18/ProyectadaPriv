package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Proyecto
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header

// GET /api/proyectos: proyectos del técnico o todos si es ADMIN (M06 y M10)
interface ApiGetProyectos
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token JWT del login en la cabecera Authorization (@Header); en los vídeos la API no tiene login
    @GET("proyectos")
    fun getProyectos(@Header("Authorization") token: String): Call<List<Proyecto>>
}
