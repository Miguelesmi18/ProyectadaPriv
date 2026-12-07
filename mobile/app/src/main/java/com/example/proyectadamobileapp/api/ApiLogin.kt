package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.LoginPeticion
import com.example.proyectadamobileapp.datamodel.Sesion
import retrofit2.Call
import retrofit2.http.Body
import retrofit2.http.POST

// POST /api/auth/login: comprueba usuario y contraseña y devuelve la sesión con el token (M02)
interface ApiLogin
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: la API recibe el usuario y la contraseña como JSON en el cuerpo (@Body); en clase los datos van con @Query
    @POST("auth/login")
    fun login(@Body peticion: LoginPeticion): Call<Sesion>
}
