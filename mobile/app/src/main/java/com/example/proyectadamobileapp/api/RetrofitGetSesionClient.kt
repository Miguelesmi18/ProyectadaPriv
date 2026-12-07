package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetSesion
object RetrofitGetSesionClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetSesion.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
