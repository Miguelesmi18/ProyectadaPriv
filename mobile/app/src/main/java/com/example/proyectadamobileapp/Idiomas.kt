package com.example.proyectadamobileapp

import android.content.Context
import android.widget.Button

// Esta parte es de información externa que no sale en los vídeos
// (AppCompatDelegate.setApplicationLocales cambia el idioma de la app y lo recuerda)
// Por qué: el enunciado pide cambiar de idioma dentro de la app; en clase solo sale un strings.xml por idioma
import androidx.appcompat.app.AppCompatDelegate
import androidx.core.os.LocaleListCompat

// Idioma de la app: por defecto el del dispositivo (values, values-ca y values-en)
// y se puede cambiar en el login (M02) y en el perfil (M09)
object Idiomas
{
    val CATALAN    = "ca"
    val CASTELLANO = "es"
    val INGLES     = "en"

    // Idioma con el que se ve la app ahora: el elegido o, si no hay, el del dispositivo
    fun actual(context: Context): String
    {
        var codigo = CASTELLANO
        val elegidos = AppCompatDelegate.getApplicationLocales()
        var idioma = context.resources.configuration.locales.get(0).language
        if(!elegidos.isEmpty)
        {
            val primero = elegidos.get(0)
            if(primero != null)
            {
                idioma = primero.language
            }
        }
        if(idioma == CATALAN || idioma == INGLES)
        {
            codigo = idioma
        }
        return codigo
    }

    // Al cambiarlo, Android vuelve a crear la pantalla con los textos del nuevo idioma
    fun cambiar(context: Context, codigo: String)
    {
        if(actual(context) != codigo)
        {
            AppCompatDelegate.setApplicationLocales(LocaleListCompat.forLanguageTags(codigo))
        }
    }

    // Marca el botón del idioma actual (fondo azul) y deja los otros en gris
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: getColor y setBackgroundResource ponen los colores y fondos del manual de identidad (en clase solo Color.RED)
    fun marcarBotones(context: Context, btnCa: Button, btnEs: Button, btnEn: Button)
    {
        val botones = arrayOf(btnCa, btnEs, btnEn)
        val codigos = arrayOf(CATALAN, CASTELLANO, INGLES)
        val idioma = actual(context)

        for(i in 0..botones.size - 1)
        {
            if(codigos[i] == idioma)
            {
                botones[i].setBackgroundResource(R.drawable.bg_idioma_activo)
                botones[i].setTextColor(context.getColor(R.color.blanco))
            }
            else
            {
                botones[i].setBackgroundResource(R.drawable.bg_idioma)
                botones[i].setTextColor(context.getColor(R.color.grafito))
            }
        }
    }
}
