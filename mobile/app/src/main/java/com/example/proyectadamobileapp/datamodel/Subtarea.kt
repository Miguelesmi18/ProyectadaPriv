package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Una tarea tiene una subtarea o ninguna
data class Subtarea (@SerializedName("idSubtarea") var idSubtarea: Int,
                     @SerializedName("titulo") var titulo: String,
                     @SerializedName("completada") var completada: Boolean)
