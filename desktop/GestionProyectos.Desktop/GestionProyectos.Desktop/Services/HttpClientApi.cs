using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GestionProyectos.Desktop.Models;

namespace GestionProyectos.Desktop.Services
{
    // Conexión con la API, igual que la clase HttpClientCicle del vídeo
    // "Accés a API des d'un client Forms": un HttpClient estático que se crea una
    // sola vez y un constructor estático que pone la dirección y la cabecera JSON.
    // Lo usan las clases HttpClientAuth, HttpClientUsuarios, HttpClientProyectos y HttpClientTareas.
    //
    // Como en el vídeo, los métodos de lectura devuelven el objeto (o null si la API da un error)
    // y los de escritura devuelven el HttpStatusCode. Cuando la API responde con un error,
    // se guarda aquí lo que ha dicho (UltimoError, UltimoCodigo y UltimoCodigoApi) para que
    // el formulario lo enseñe. Si la API no responde (está apagada), la petición lanza una
    // excepción que recoge el try / catch del formulario.
    internal class HttpClientApi
    {
        public static HttpClient client = new HttpClient();

        // Mensaje del último error que ha devuelto la API (para enseñarlo en un MessageBox)
        public static string UltimoError = "";

        // Código HTTP del último error (401, 403, 404, 409...)
        public static HttpStatusCode UltimoCodigo;

        // Campo "error" del último { error, mensaje } de la API (por ejemplo "TAREA_BLOQUEADA")
        public static string UltimoCodigoApi = "";

        static HttpClientApi()
        {
            client.BaseAddress = new Uri(LeerDireccion());
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Esta parte es de información externa que no sale en los vídeos
        // En el vídeo la dirección va escrita en el código. Aquí se lee de App.config
        // (clave "ApiUrl") para que cada compañero apunte a su API sin recompilar.
        // Por qué: cambiar la dirección de la API (local o servidor del centro) sin tocar el código
        private static string LeerDireccion()
        {
            string url = ConfigurationManager.AppSettings["ApiUrl"];
            if (string.IsNullOrEmpty(url))
            {
                url = "http://localhost:5080/";
            }
            if (!url.EndsWith("/"))
            {
                url = url + "/";
            }
            return url;
        }

        /// <summary>
        /// Texto para el catch (Exception ex) de una llamada a la API, como el "Error inesperat" del vídeo.
        /// Si la API no responde (está apagada o no hay red) se dice eso; si no, el mensaje del error.
        /// </summary>
        public static string MensajeErrorInesperado(Exception ex)
        {
            string mensaje = "Error inesperado: " + ex.Message;
            if (ex is HttpRequestException || ex is TaskCanceledException)
            {
                mensaje = "No se puede conectar con la API (" + client.BaseAddress + "). ¿Está arrancada?";
            }
            return mensaje;
        }

        // Esta parte es de información externa que no sale en los vídeos
        // (leer el JSON de error { error, mensaje } de la respuesta)
        // Por qué: el vídeo solo muestra el código; así el usuario ve el motivo concreto que da la API
        /// <summary>
        /// Guarda en UltimoError, UltimoCodigo y UltimoCodigoApi el error que ha devuelto la API.
        /// Se llama cuando la respuesta no es correcta (IsSuccessStatusCode es false).
        /// </summary>
        public static async Task GuardarError(HttpResponseMessage response)
        {
            UltimoCodigo = response.StatusCode;
            UltimoCodigoApi = "";
            int estado = (int)response.StatusCode;

            ErrorApi error = null;
            try
            {
                error = await response.Content.ReadFromJsonAsync<ErrorApi>();
            }
            catch (Exception)
            {
                // La respuesta no era JSON: se usa un mensaje genérico
            }

            if (error != null && error.Mensaje != null)
            {
                UltimoError = error.Mensaje;
                if (error.Error != null)
                {
                    UltimoCodigoApi = error.Error;
                }
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                UltimoError = "La sesión ha caducado. Vuelve a iniciar sesión.";
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                UltimoError = "No tienes permiso para esta acción";
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                UltimoError = "No se ha encontrado lo que buscabas";
            }
            else
            {
                UltimoError = "Error " + estado + " en la API";
            }
        }
    }
}
