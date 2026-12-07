using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GestionProyectos.Desktop.Models;

namespace GestionProyectos.Desktop.Services
{
    // Llamadas a la API para iniciar y cerrar sesión (pantalla D01)
    internal class HttpClientAuth
    {
        /// <summary>
        /// Pide a la API iniciar sesión. El escritorio dice que es "ESCRITORIO":
        /// si el usuario es TÉCNICO, la API responde 403.
        /// Devuelve la sesión, o null si la API da un error (queda en HttpClientApi.UltimoError).
        /// </summary>
        public static async Task<Sesion> LoginAsync(string usuario, string password)
        {
            Sesion sesion = null;
            LoginDatos datos = new LoginDatos();
            datos.Usuario = usuario;
            datos.Password = password;
            datos.Cliente = "ESCRITORIO";

            string path = "api/auth/login";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, datos);
            if (response.IsSuccessStatusCode)
            {
                sesion = await response.Content.ReadFromJsonAsync<Sesion>();

                // Esta parte es de información externa que no sale en los vídeos
                // Token JWT (módulo 0490): a partir de ahora todas las peticiones lo llevan en la cabecera
                // Por qué: la API pide el token del login en cada petición; en los vídeos la API no tiene login
                HttpClientApi.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
                Sesion.Actual = sesion;
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return sesion;
        }

        public static void CerrarSesion()
        {
            HttpClientApi.client.DefaultRequestHeaders.Authorization = null;
            Sesion.Actual = null;
        }
    }
}
