package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Resumen de un proyecto (GET /api/proyectos/{id}/resumen)
data class ResumenProyecto (@SerializedName("idProyecto") var idProyecto: Int,
                            @SerializedName("nombre") var nombre: String,
                            @SerializedName("estado") var estado: String,
                            @SerializedName("totalTareas") var totalTareas: Int,
                            @SerializedName("tareasHechas") var tareasHechas: Int,
                            @SerializedName("progreso") var progreso: Int,
                            @SerializedName("tareasPorEstado") var tareasPorEstado: TareasPorEstado,
                            @SerializedName("tareasBloqueadas") var tareasBloqueadas: Int,
                            @SerializedName("horasEstimadas") var horasEstimadas: Double,
                            @SerializedName("horasReales") var horasReales: Double,
                            @SerializedName("presupuesto") var presupuesto: Double?,
                            @SerializedName("costeReal") var costeReal: Double?,
                            @SerializedName("porPersona") var porPersona: List<ResumenPersona>,
                            @SerializedName("porTarea") var porTarea: List<ResumenTarea>)
