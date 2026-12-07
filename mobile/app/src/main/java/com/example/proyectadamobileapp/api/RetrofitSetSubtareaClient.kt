package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiSetSubtarea
object RetrofitSetSubtareaClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiSetSubtarea.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
