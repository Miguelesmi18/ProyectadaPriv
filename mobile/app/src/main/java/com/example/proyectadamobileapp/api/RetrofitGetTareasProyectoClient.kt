package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetTareasProyecto
object RetrofitGetTareasProyectoClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetTareasProyecto.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
