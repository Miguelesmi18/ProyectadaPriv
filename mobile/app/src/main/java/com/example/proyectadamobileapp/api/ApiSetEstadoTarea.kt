package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.EstadoPeticion
import com.example.proyectadamobileapp.datamodel.Tarea
import retrofit2.Call
import retrofit2.http.Body
import retrofit2.http.Header
import retrofit2.http.PATCH
import retrofit2.http.Path

// PATCH /api/tareas/{id}/estado: cambia el estado de una tarea (M04)
interface ApiSetEstadoTarea
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: el contrato cambia el estado con PATCH y la API pide el token (@Header), el id en la URL (@Path) y el JSON (@Body); en clase solo salen @GET y @POST con @Query
    @PATCH("tareas/{id}/estado")
    fun setEstadoTarea(@Header("Authorization") token: String, @Path("id") id: Int, @Body peticion: EstadoPeticion): Call<Tarea>
}
