using System.Security.Cryptography;

namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// (BCrypt y RandomNumberGenerator para la contraseña temporal)
// Contraseñas (módulo 0490): mínimo 8 caracteres con mayúscula, minúscula,
// número y símbolo. En la base de datos solo se guarda el hash BCrypt.
// Por qué: el enunciado 0490 pide guardar la contraseña cifrada (Blowfish con BCrypt), nunca en claro.
public static class Contrasenas
{
    public const string MensajePolitica =
        "La contraseña debe tener al menos 8 caracteres, con mayúscula, minúscula, número y símbolo";

    public static bool CumplePolitica(string password)
    {
        bool cumple = false;
        if (password != null && password.Length >= 8)
        {
            bool mayuscula = false;
            bool minuscula = false;
            bool numero = false;
            bool simbolo = false;

            for (int i = 0; i < password.Length; i++)
            {
                char c = password[i];
                if (char.IsUpper(c)) mayuscula = true;
                else if (char.IsLower(c)) minuscula = true;
                else if (char.IsDigit(c)) numero = true;
                else simbolo = true;
            }

            cumple = mayuscula && minuscula && numero && simbolo;
        }
        return cumple;
    }

    public static string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, 11);
    }

    public static bool Verificar(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    // Contraseña temporal de 12 caracteres para "Restablecer contraseña"
    public static string GenerarTemporal()
    {
        string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        string minusculas = "abcdefghijkmnpqrstuvwxyz";
        string numeros = "23456789";
        string simbolos = "!@#$%*?";
        string todos = mayusculas + minusculas + numeros + simbolos;

        // RandomNumberGenerator da números al azar seguros (mejor que Random para contraseñas)
        char[] letras = new char[12];
        letras[0] = mayusculas[RandomNumberGenerator.GetInt32(mayusculas.Length)];
        letras[1] = minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)];
        letras[2] = numeros[RandomNumberGenerator.GetInt32(numeros.Length)];
        letras[3] = simbolos[RandomNumberGenerator.GetInt32(simbolos.Length)];
        for (int i = 4; i < letras.Length; i++)
        {
            letras[i] = todos[RandomNumberGenerator.GetInt32(todos.Length)];
        }

        // Mezclamos: cada posición se intercambia con otra al azar
        for (int i = 0; i < letras.Length; i++)
        {
            int j = RandomNumberGenerator.GetInt32(letras.Length);
            char aux = letras[i];
            letras[i] = letras[j];
            letras[j] = aux;
        }

        return new string(letras);
    }
}
