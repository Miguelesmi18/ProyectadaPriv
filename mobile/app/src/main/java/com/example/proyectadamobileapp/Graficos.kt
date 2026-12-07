package com.example.proyectadamobileapp

import android.view.View
import android.widget.LinearLayout

// Barras de los gráficos y de las barras de progreso, hechas con dos vistas dentro de un
// LinearLayout que se reparten el espacio con layout_weight (REGLA-0489-018): la parte
// rellena pesa el valor y la vacía lo que falta hasta el máximo. Sin librerías de gráficos.
object Graficos
{
    fun barra(relleno: View, vacio: View, valor: Double, maximo: Double)
    {
        var pesoRelleno = 0.0
        var pesoVacio = 1.0
        if(maximo > 0)
        {
            pesoRelleno = valor
            pesoVacio = maximo - valor
            if(pesoVacio < 0)
            {
                pesoVacio = 0.0
            }
        }
        ponerPeso(relleno, pesoRelleno)
        ponerPeso(vacio, pesoVacio)
    }

    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: las barras de los gráficos del wireframe cambian su layout_weight desde el código (LayoutParams)
    private fun ponerPeso(vista: View, peso: Double)
    {
        val params = vista.layoutParams as LinearLayout.LayoutParams
        params.weight = peso.toFloat()
        vista.layoutParams = params
    }
}
