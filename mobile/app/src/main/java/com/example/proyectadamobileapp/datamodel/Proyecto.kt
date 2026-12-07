package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Proyecto de la lista (GET /api/proyectos)
data class Proyecto (@SerializedName("idProyecto") var idProyecto: Int,
                     @SerializedName("nombre") var nombre: String,
                     @SerializedName("descripcion") var descripcion: String?,
                     @SerializedName("fechaInicio") var fechaInicio: String?,
                     @SerializedName("fechaFin") var fechaFin: String?,
                     @SerializedName("estado") var estado: String,
                     @SerializedName("totalTareas") var totalTareas: Int,
                     @SerializedName("tareasHechas") var tareasHechas: Int,
                     @SerializedName("progreso") var progreso: Int,
                     @SerializedName("miembros") var miembros: List<Miembro>)
