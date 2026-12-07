package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que se envía a PATCH /api/tareas/{id}/estado
data class EstadoPeticion (@SerializedName("estado") var estado: String)
