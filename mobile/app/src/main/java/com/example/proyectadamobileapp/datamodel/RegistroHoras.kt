package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Horas imputadas (GET /api/usuarios/{id}/horas y respuesta de POST /api/registros-horas)
data class RegistroHoras (@SerializedName("idRegistro") var idRegistro: Int,
                          @SerializedName("idTarea") var idTarea: Int,
                          @SerializedName("tituloTarea") var tituloTarea: String,
                          @SerializedName("idUsuario") var idUsuario: Int,
                          @SerializedName("usuario") var usuario: String,
                          @SerializedName("fecha") var fecha: String,
                          @SerializedName("horas") var horas: Double,
                          @SerializedName("comentario") var comentario: String?)
