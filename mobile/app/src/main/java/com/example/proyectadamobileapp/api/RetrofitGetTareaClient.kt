package com.example.proyectadamobileapp.api

import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory

// Cliente Retrofit para ApiGetTarea
object RetrofitGetTareaClient
{
    fun getInstance(): Retrofit
    {
        return Retrofit.Builder().baseUrl(ApiGetTarea.BASE_URL).
                addConverterFactory(GsonConverterFactory.create()).
                build()
    }
}
