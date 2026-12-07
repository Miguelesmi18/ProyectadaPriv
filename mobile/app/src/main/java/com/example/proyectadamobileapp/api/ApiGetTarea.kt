package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Tarea
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Path

// GET /api/tareas/{id}: detalle de una tarea con responsables, dependencias y subtarea (M04)
interface ApiGetTarea
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token (@Header) y lleva el id dentro de la URL (@Path); en clase solo se usa @Query
    @GET("tareas/{id}")
    fun getTarea(@Header("Authorization") token: String, @Path("id") id: Int): Call<Tarea>
}
