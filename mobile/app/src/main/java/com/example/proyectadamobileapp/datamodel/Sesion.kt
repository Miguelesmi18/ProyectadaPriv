package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que devuelve POST /api/auth/login. Se guarda en la carpeta files para no tener
// que entrar cada vez (ver GestorSesion)
data class Sesion (@SerializedName("idUsuario") var idUsuario: Int,
                   @SerializedName("usuario") var usuario: String,
                   @SerializedName("nombre") var nombre: String,
                   @SerializedName("apellidos") var apellidos: String,
                   @SerializedName("email") var email: String?,
                   @SerializedName("rol") var rol: String,
                   @SerializedName("token") var token: String,
                   @SerializedName("expira") var expira: String)
