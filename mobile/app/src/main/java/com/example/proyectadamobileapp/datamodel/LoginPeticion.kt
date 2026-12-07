package com.example.proyectadamobileapp.datamodel

import com.google.gson.annotations.SerializedName

// Lo que se envía a POST /api/auth/login
data class LoginPeticion (@SerializedName("usuario") var usuario: String,
                          @SerializedName("password") var password: String,
                          @SerializedName("cliente") var cliente: String)
