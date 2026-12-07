package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetTareas
object RetrofitGetTareasClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetTareas.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
