package com.example.proyectadamobileapp

// Esta parte es de información externa que no sale en los vídeos
// Por qué: java.time.LocalDate calcula hoy, el lunes de la semana y suma días sin errores de meses ni años
import java.time.DayOfWeek
import java.time.LocalDate

// Las fechas van siempre como texto "YYYY-MM-DD", que es el formato de la API
object Fechas
{
    fun hoy(): String
    {
        return LocalDate.now().toString()
    }

    // Fecha a partir de año, mes (1-12) y día
    fun crear(anyo: Int, mes: Int, dia: Int): String
    {
        return LocalDate.of(anyo, mes, dia).toString()
    }

    fun sumarDias(fecha: String, dias: Int): String
    {
        return LocalDate.parse(fecha).plusDays(dias.toLong()).toString()
    }

    fun lunesDeEstaSemana(): String
    {
        return LocalDate.now().with(DayOfWeek.MONDAY).toString()
    }

    // ¿La fecha es posterior a hoy? (la API no deja imputar horas en el futuro)
    fun esFutura(fecha: String): Boolean
    {
        return LocalDate.parse(fecha).isAfter(LocalDate.now())
    }

    // Día de la semana: 0 = lunes ... 6 = domingo
    fun diaSemana(fecha: String): Int
    {
        return LocalDate.parse(fecha).dayOfWeek.value - 1
    }

    fun anyo(fecha: String): Int
    {
        return LocalDate.parse(fecha).year
    }

    fun mes(fecha: String): Int
    {
        return LocalDate.parse(fecha).monthValue
    }

    fun dia(fecha: String): Int
    {
        return LocalDate.parse(fecha).dayOfMonth
    }
}
