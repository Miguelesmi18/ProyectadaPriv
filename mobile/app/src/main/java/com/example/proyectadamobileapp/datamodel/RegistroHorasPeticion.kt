package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que se envía a POST /api/registros-horas (el usuario sale del token)
data class RegistroHorasPeticion (@SerializedName("idTarea") var idTarea: Int,
                                  @SerializedName("fecha") var fecha: String,
                                  @SerializedName("horas") var horas: Double,
                                  @SerializedName("comentario") var comentario: String)
