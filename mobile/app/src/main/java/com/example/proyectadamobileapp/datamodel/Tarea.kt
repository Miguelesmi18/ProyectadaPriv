package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Tarea de las listas y del detalle (GET /api/usuarios/{id}/tareas, /api/tareas y /api/tareas/{id}).
// Las fechas llegan como texto "YYYY-MM-DD" y las horas son las de toda la tarea
data class Tarea (@SerializedName("idTarea") var idTarea: Int,
                  @SerializedName("idProyecto") var idProyecto: Int,
                  @SerializedName("nombreProyecto") var nombreProyecto: String,
                  @SerializedName("titulo") var titulo: String,
                  @SerializedName("descripcion") var descripcion: String?,
                  @SerializedName("estado") var estado: String,
                  @SerializedName("prioridad") var prioridad: String,
                  @SerializedName("fechaInicioPrev") var fechaInicioPrev: String?,
                  @SerializedName("fechaFinPrev") var fechaFinPrev: String?,
                  @SerializedName("fechaFinReal") var fechaFinReal: String?,
                  @SerializedName("bloqueada") var bloqueada: Boolean,
                  @SerializedName("horasEstimadas") var horasEstimadas: Double,
                  @SerializedName("horasReales") var horasReales: Double,
                  @SerializedName("responsables") var responsables: List<Responsable>,
                  @SerializedName("dependencias") var dependencias: List<Dependencia>,
                  @SerializedName("subtarea") var subtarea: Subtarea?)
