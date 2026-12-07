package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetMisHoras
object RetrofitGetMisHorasClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetMisHoras.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
