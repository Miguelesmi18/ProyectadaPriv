package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Tarea
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Path

// GET /api/proyectos/{id}/tareas: tareas del proyecto para el tablero (M07)
interface ApiGetTareasProyecto
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token (@Header) y lleva el id dentro de la URL (@Path); en clase solo se usa @Query
    @GET("proyectos/{id}/tareas")
    fun getTareasProyecto(@Header("Authorization") token: String, @Path("id") id: Int): Call<List<Tarea>>
}
