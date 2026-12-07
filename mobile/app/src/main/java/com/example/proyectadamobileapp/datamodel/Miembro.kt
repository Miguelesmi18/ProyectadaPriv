package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Técnico miembro de un proyecto
data class Miembro (@SerializedName("idUsuario") var idUsuario: Int,
                    @SerializedName("usuario") var usuario: String,
                    @SerializedName("nombre") var nombre: String,
                    @SerializedName("apellidos") var apellidos: String)
