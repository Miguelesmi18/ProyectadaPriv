package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetAsignaciones
object RetrofitGetAsignacionesClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetAsignaciones.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
