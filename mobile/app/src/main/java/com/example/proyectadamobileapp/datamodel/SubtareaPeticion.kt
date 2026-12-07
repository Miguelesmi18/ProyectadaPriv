package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que se envía a PUT /api/tareas/{id}/subtarea (el técnico solo puede marcarla)
data class SubtareaPeticion (@SerializedName("completada") var completada: Boolean)
