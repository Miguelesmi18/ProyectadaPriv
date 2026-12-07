package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Horas estimadas y reales de cada técnico en una tarea (GET /api/tareas/{id}/asignaciones)
data class Asignacion (@SerializedName("idTarea") var idTarea: Int,
                       @SerializedName("idUsuario") var idUsuario: Int,
                       @SerializedName("usuario") var usuario: String,
                       @SerializedName("nombre") var nombre: String,
                       @SerializedName("apellidos") var apellidos: String,
                       @SerializedName("horasEstimadas") var horasEstimadas: Double,
                       @SerializedName("horasReales") var horasReales: Double)
