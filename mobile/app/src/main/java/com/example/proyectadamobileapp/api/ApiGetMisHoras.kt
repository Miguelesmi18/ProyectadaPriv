package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.RegistroHoras
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header
import retrofit2.http.Path
import retrofit2.http.Query

// GET /api/usuarios/{id}/horas?desde=&hasta=: horas imputadas por el técnico (M03 y M08)
interface ApiGetMisHoras
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token (@Header) y lleva el id dentro de la URL (@Path); las fechas sí van con @Query como en clase
    @GET("usuarios/{id}/horas")
    fun getMisHoras(@Header("Authorization") token: String, @Path("id") id: Int, @Query("desde") desde: String, @Query("hasta") hasta: String): Call<List<RegistroHoras>>
}
