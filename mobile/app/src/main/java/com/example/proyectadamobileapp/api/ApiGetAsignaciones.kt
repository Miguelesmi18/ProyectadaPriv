package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Asignacion
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Path

// GET /api/tareas/{id}/asignaciones: horas estimadas y reales de cada técnico de la tarea (M04)
interface ApiGetAsignaciones
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token (@Header) y lleva el id dentro de la URL (@Path); en clase solo se usa @Query
    @GET("tareas/{id}/asignaciones")
    fun getAsignaciones(@Header("Authorization") token: String, @Path("id") id: Int): Call<List<Asignacion>>
}
