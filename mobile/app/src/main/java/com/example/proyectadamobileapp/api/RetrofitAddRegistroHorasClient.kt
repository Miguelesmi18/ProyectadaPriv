package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiAddRegistroHoras
object RetrofitAddRegistroHorasClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiAddRegistroHoras.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
