package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Cuántas tareas hay en cada estado (dentro del resumen del proyecto)
data class TareasPorEstado (@SerializedName("porHacer") var porHacer: Int,
                            @SerializedName("enProgreso") var enProgreso: Int,
                            @SerializedName("enRevision") var enRevision: Int,
                            @SerializedName("hecho") var hecho: Int)
