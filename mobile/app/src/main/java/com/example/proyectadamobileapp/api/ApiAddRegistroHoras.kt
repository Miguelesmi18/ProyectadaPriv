package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.RegistroHoras
import com.example.proyectadamobileapp.datamodel.RegistroHorasPeticion
import retrofit2.Call
import retrofit2.http.Body
import retrofit2.http.Header
import retrofit2.http.POST

// POST /api/registros-horas: imputa horas a una tarea asignada (M05)
interface ApiAddRegistroHoras
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token (@Header) y recibe el registro como JSON en el cuerpo (@Body); en clase los datos van con @Query
    @POST("registros-horas")
    fun addRegistroHoras(@Header("Authorization") token: String, @Body peticion: RegistroHorasPeticion): Call<RegistroHoras>
}
