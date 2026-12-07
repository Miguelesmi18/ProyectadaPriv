package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetProyectos
object RetrofitGetProyectosClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetProyectos.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
