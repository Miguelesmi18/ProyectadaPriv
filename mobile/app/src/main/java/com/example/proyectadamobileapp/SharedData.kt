package com.example.proyectadamobileapp

// Datos compartidos por toda la app (REGLA-0489-071: la URL de la API en un solo sitio)
class SharedData
{
    companion object
    {
        // Desde el emulador, 10.0.2.2 es el ordenador donde corre la API (puerto 5080)
        val PROJECT_ROOT = "http://10.0.2.2:5080/api/"

        // La API distingue la app de escritorio y la móvil
        val CLIENTE = "MOVIL"

        // Roles
        val ROL_ADMIN   = "ADMIN"
        val ROL_TECNICO = "TECNICO"

        // Estados de una tarea (igual que en la base de datos)
        val POR_HACER   = "POR_HACER"
        val EN_PROGRESO = "EN_PROGRESO"
        val EN_REVISION = "EN_REVISION"
        val HECHO       = "HECHO"

        // "Bloqueada" no es un estado: se calcula con las dependencias. Solo se usa para filtrar
        val BLOQUEADA   = "BLOQUEADA"
        val TODAS       = "TODAS"
    }
}
