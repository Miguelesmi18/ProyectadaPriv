package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Horas de cada persona en el proyecto. Los costes solo los ve el ADMIN (para el técnico llegan a null)
data class ResumenPersona (@SerializedName("idUsuario") var idUsuario: Int,
                           @SerializedName("usuario") var usuario: String,
                           @SerializedName("nombre") var nombre: String,
                           @SerializedName("horasEstimadas") var horasEstimadas: Double,
                           @SerializedName("horasReales") var horasReales: Double,
                           @SerializedName("costeHora") var costeHora: Double?,
                           @SerializedName("presupuesto") var presupuesto: Double?,
                           @SerializedName("costeReal") var costeReal: Double?)
