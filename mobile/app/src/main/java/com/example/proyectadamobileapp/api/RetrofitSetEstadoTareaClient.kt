package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiSetEstadoTarea
object RetrofitSetEstadoTareaClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiSetEstadoTarea.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
