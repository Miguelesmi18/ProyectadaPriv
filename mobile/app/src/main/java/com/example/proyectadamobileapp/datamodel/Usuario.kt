package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que devuelve GET /api/auth/me (el usuario del token)
data class Usuario (@SerializedName("idUsuario") var idUsuario: Int,
                    @SerializedName("usuario") var usuario: String,
                    @SerializedName("nombre") var nombre: String,
                    @SerializedName("apellidos") var apellidos: String,
                    @SerializedName("email") var email: String?,
                    @SerializedName("rol") var rol: String,
                    @SerializedName("cliente") var cliente: String)
