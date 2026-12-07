package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Técnico asignado a una tarea
data class Responsable (@SerializedName("idUsuario") var idUsuario: Int,
                        @SerializedName("usuario") var usuario: String,
                        @SerializedName("nombre") var nombre: String,
                        @SerializedName("apellidos") var apellidos: String,
                        @SerializedName("horasEstimadas") var horasEstimadas: Double)
