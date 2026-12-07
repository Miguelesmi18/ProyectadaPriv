using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GestionProyectos.Desktop.Models;

namespace GestionProyectos.Desktop.Services
{
    // Llamadas a la API de proyectos (pantallas D05, D08, D09, D10, D13 y D14).
    // Las lecturas devuelven null si la API da un error y las escrituras el HttpStatusCode;
    // en los dos casos el motivo queda en HttpClientApi.UltimoError.
    internal class HttpClientProyectos
    {
        /// <summary>
        /// Pide a la API todos los proyectos.
        /// </summary>
        public static async Task<List<Proyecto>> GetProyectosAsync()
        {
            List<Proyecto> proyectos = null;
            string path = "api/proyectos";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                proyectos = await response.Content.ReadFromJsonAsync<List<Proyecto>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return proyectos;
        }

        /// <summary>
        /// Pide a la API un proyecto por su id.
        /// </summary>
        public static async Task<Proyecto> GetProyectoAsync(int id)
        {
            Proyecto proyecto = null;
            string path = "api/proyectos/" + id;
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                proyecto = await response.Content.ReadFromJsonAsync<Proyecto>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return proyecto;
        }

        /// <summary>
        /// Crea un proyecto. Devuelve Created si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PostProyectoAsync(ProyectoGuardar proyecto)
        {
            string path = "api/proyectos";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, proyecto);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Modifica un proyecto. La lista de miembros que se envía sustituye a la anterior.
        /// Devuelve OK si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PutProyectoAsync(int id, ProyectoGuardar proyecto)
        {
            string path = "api/proyectos/" + id;
            HttpResponseMessage response = await HttpClientApi.client.PutAsJsonAsync(path, proyecto);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Borra un proyecto. Como en el vídeo del Delete:
        /// NoContent = se ha borrado; OK = tenía horas y la API lo ha pasado a CANCELADO.
        /// </summary>
        public static async Task<HttpStatusCode> DeleteProyectoAsync(int id)
        {
            string path = "api/proyectos/" + id;
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Tareas de un proyecto, con "bloqueada" calculada por la API.
        /// </summary>
        public static async Task<List<Tarea>> GetTareasProyectoAsync(int idProyecto)
        {
            List<Tarea> tareas = null;
            string path = "api/proyectos/" + idProyecto + "/tareas";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                tareas = await response.Content.ReadFromJsonAsync<List<Tarea>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return tareas;
        }

        /// <summary>
        /// Resumen del proyecto para la pantalla de Estadísticas.
        /// </summary>
        public static async Task<ResumenProyecto> GetResumenAsync(int idProyecto)
        {
            ResumenProyecto resumen = null;
            string path = "api/proyectos/" + idProyecto + "/resumen";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                resumen = await response.Content.ReadFromJsonAsync<ResumenProyecto>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return resumen;
        }
    }
}
