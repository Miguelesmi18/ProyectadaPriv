package com.example.proyectadamobileapp.api

import com.example.proyectadamobileapp.SharedData
import com.example.proyectadamobileapp.datamodel.Subtarea
import com.example.proyectadamobileapp.datamodel.SubtareaPeticion
import retrofit2.Call
import retrofit2.http.Body
import retrofit2.http.Header
import retrofit2.http.PUT
import retrofit2.http.Path

// PUT /api/tareas/{id}/subtarea: marca o desmarca la subtarea como completada (M04)
interface ApiSetSubtarea
{
    companion object
    {
        val BASE_URL = SharedData.PROJECT_ROOT
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: el contrato guarda la subtarea con PUT y la API pide el token (@Header), el id en la URL (@Path) y el JSON (@Body); en clase solo salen @GET y @POST con @Query
    @PUT("tareas/{id}/subtarea")
    fun setSubtarea(@Header("Authorization") token: String, @Path("id") id: Int, @Body peticion: SubtareaPeticion): Call<Subtarea>
}
