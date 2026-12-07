package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetResumenProyecto
object RetrofitGetResumenProyectoClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetResumenProyecto.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
