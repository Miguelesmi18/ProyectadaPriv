package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Tarea previa de la que depende una tarea
data class Dependencia (@SerializedName("idTareaPrevia") var idTareaPrevia: Int,
                        @SerializedName("titulo") var titulo: String,
                        @SerializedName("estado") var estado: String)
