package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Usuario
import retrofit2.Call
import retrofit2.http.GET
import retrofit2.http.Header

// GET /api/auth/me: comprueba que el token guardado sigue siendo válido (M01)
interface ApiGetSesion
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API pide el token JWT del login en la cabecera Authorization (@Header); en los vídeos la API no tiene login
    @GET("auth/me")
    fun getSesion(@Header("Authorization") token: String): Call<Usuario>
}
