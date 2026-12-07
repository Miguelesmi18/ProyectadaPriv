package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Horas estimadas y reales de una tarea (dentro del resumen del proyecto)
data class ResumenTarea (@SerializedName("idTarea") var idTarea: Int,
                         @SerializedName("titulo") var titulo: String,
                         @SerializedName("estado") var estado: String,
                         @SerializedName("bloqueada") var bloqueada: Boolean,
                         @SerializedName("horasEstimadas") var horasEstimadas: Double,
                         @SerializedName("horasReales") var horasReales: Double)
