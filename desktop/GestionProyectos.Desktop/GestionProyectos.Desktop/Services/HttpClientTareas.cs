using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GestionProyectos.Desktop.Models;

namespace GestionProyectos.Desktop.Services
{
    // Llamadas a la API de tareas, su subtarea, responsables y dependencias (pantallas D06, D07, D08 y D15).
    // Las lecturas devuelven null si la API da un error y las escrituras el HttpStatusCode;
    // en los dos casos el motivo queda en HttpClientApi.UltimoError.
    internal class HttpClientTareas
    {
        /// <summary>
        /// Todas las tareas de todos los proyectos (lo usa el Panel).
        /// </summary>
        public static async Task<List<Tarea>> GetTareasAsync()
        {
            List<Tarea> tareas = null;
            string path = "api/tareas";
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
        /// Detalle de una tarea: incluye responsables, dependencias y subtarea.
        /// </summary>
        public static async Task<Tarea> GetTareaAsync(int id)
        {
            Tarea tarea = null;
            string path = "api/tareas/" + id;
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                tarea = await response.Content.ReadFromJsonAsync<Tarea>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return tarea;
        }

        /// <summary>
        /// Crea la tarea y devuelve la tarea creada (con su id), o null si la API da un error.
        /// Es un POST, pero devuelve el objeto (como un Get) porque la pantalla necesita el id nuevo
        /// para guardar después los responsables, las dependencias y la subtarea.
        /// </summary>
        public static async Task<Tarea> PostTareaAsync(TareaGuardar tarea)
        {
            Tarea creada = null;
            string path = "api/tareas";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, tarea);
            if (response.IsSuccessStatusCode)
            {
                creada = await response.Content.ReadFromJsonAsync<Tarea>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return creada;
        }

        /// <summary>
        /// Modifica la tarea. Devuelve OK si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PutTareaAsync(int id, TareaGuardar tarea)
        {
            string path = "api/tareas/" + id;
            HttpResponseMessage response = await HttpClientApi.client.PutAsJsonAsync(path, tarea);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// D15 · Borra la tarea junto con su subtarea, sus responsables y sus dependencias.
        /// Devuelve NoContent si se ha borrado.
        /// Si la tarea ya tiene horas registradas, la API NO la borra y responde 409
        /// (esas horas se guardan para los informes y la facturación).
        /// </summary>
        public static async Task<HttpStatusCode> DeleteTareaAsync(int id)
        {
            string path = "api/tareas/" + id;
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Cambia el estado. Devuelve OK si ha ido bien.
        /// Si la tarea está bloqueada y se intenta pasar a EN_PROGRESO,
        /// la API responde 409 TAREA_BLOQUEADA.
        /// </summary>
        public static async Task<HttpStatusCode> PatchEstadoAsync(int id, string estado)
        {
            EstadoDatos datos = new EstadoDatos();
            datos.Estado = estado;
            string path = "api/tareas/" + id + "/estado";
            // Esta parte es de información externa que no sale en los vídeos
            // Por qué: el endpoint de cambio de estado de la API es PATCH (en los vídeos solo salen Get, Post, Put y Delete)
            HttpResponseMessage response = await HttpClientApi.client.PatchAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        // ---------- Subtarea (una o ninguna) ----------

        /// <summary>
        /// Crea la subtarea. Devuelve Created si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PostSubtareaAsync(int idTarea, string titulo)
        {
            SubtareaDatos datos = new SubtareaDatos();
            datos.Titulo = titulo;
            datos.Completada = false;
            string path = "api/tareas/" + idTarea + "/subtarea";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Modifica la subtarea. Devuelve OK si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PutSubtareaAsync(int idTarea, string titulo, bool completada)
        {
            SubtareaDatos datos = new SubtareaDatos();
            datos.Titulo = titulo;
            datos.Completada = completada;
            string path = "api/tareas/" + idTarea + "/subtarea";
            HttpResponseMessage response = await HttpClientApi.client.PutAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Borra la subtarea. Devuelve NoContent si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> DeleteSubtareaAsync(int idTarea)
        {
            string path = "api/tareas/" + idTarea + "/subtarea";
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        // ---------- Responsables (asignaciones con horas estimadas) ----------

        public static async Task<List<Asignacion>> GetAsignacionesAsync(int idTarea)
        {
            List<Asignacion> asignaciones = null;
            string path = "api/tareas/" + idTarea + "/asignaciones";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                asignaciones = await response.Content.ReadFromJsonAsync<List<Asignacion>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return asignaciones;
        }

        /// <summary>
        /// Asigna a un técnico, o le cambia las horas si ya estaba asignado.
        /// Devuelve Created si lo asigna y OK si solo cambia las horas.
        /// </summary>
        public static async Task<HttpStatusCode> PutAsignacionAsync(int idTarea, int idUsuario, decimal horasEstimadas)
        {
            AsignacionDatos datos = new AsignacionDatos();
            datos.HorasEstimadas = horasEstimadas;
            string path = "api/tareas/" + idTarea + "/asignaciones/" + idUsuario;
            HttpResponseMessage response = await HttpClientApi.client.PutAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Quita la asignación. Devuelve NoContent si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> DeleteAsignacionAsync(int idTarea, int idUsuario)
        {
            string path = "api/tareas/" + idTarea + "/asignaciones/" + idUsuario;
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        // ---------- Dependencias (tareas previas) ----------

        public static async Task<List<Dependencia>> GetDependenciasAsync(int idTarea)
        {
            List<Dependencia> dependencias = null;
            string path = "api/tareas/" + idTarea + "/dependencias";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                dependencias = await response.Content.ReadFromJsonAsync<List<Dependencia>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return dependencias;
        }

        /// <summary>
        /// Añade una tarea previa. Devuelve Created si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> PostDependenciaAsync(int idTarea, int idTareaPrevia)
        {
            DependenciaDatos datos = new DependenciaDatos();
            datos.IdTareaPrevia = idTareaPrevia;
            string path = "api/tareas/" + idTarea + "/dependencias";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Quita una tarea previa. Devuelve NoContent si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> DeleteDependenciaAsync(int idTarea, int idTareaPrevia)
        {
            string path = "api/tareas/" + idTarea + "/dependencias/" + idTareaPrevia;
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Horas imputadas a una tarea (por persona y día).
        /// </summary>
        public static async Task<List<RegistroHoras>> GetHorasTareaAsync(int idTarea)
        {
            List<RegistroHoras> horas = null;
            string path = "api/tareas/" + idTarea + "/horas";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                horas = await response.Content.ReadFromJsonAsync<List<RegistroHoras>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return horas;
        }

        // ---------- Ayuda: dependencias de una lista de tareas ----------

        /// <summary>
        /// La lista de tareas no trae las dependencias, así que se piden una a una.
        /// Después se cuenta a cuántas tareas bloquea cada una (BloqueaA).
        /// Devuelve false si la API da un error (y deja de pedir las que faltan).
        /// </summary>
        public static async Task<bool> CargarDependenciasAsync(List<Tarea> tareas)
        {
            bool correcto = true;
            int i = 0;
            while (i < tareas.Count && correcto)
            {
                List<Dependencia> dependencias = await GetDependenciasAsync(tareas[i].IdTarea);
                if (dependencias != null)
                {
                    tareas[i].Dependencias = dependencias;
                    tareas[i].BloqueaA = 0;
                }
                else
                {
                    correcto = false;
                }
                i++;
            }

            // Si la tarea B depende de la tarea A (y ninguna está terminada),
            // entonces A "bloquea" a B.
            if (correcto)
            {
                for (int k = 0; k < tareas.Count; k++)
                {
                    Tarea tarea = tareas[k];
                    if (!tarea.Terminada())
                    {
                        for (int j = 0; j < tarea.Dependencias.Count; j++)
                        {
                            Tarea previa = BuscarTarea(tareas, tarea.Dependencias[j].IdTareaPrevia);
                            if (previa != null && !previa.Terminada())
                            {
                                previa.BloqueaA = previa.BloqueaA + 1;
                            }
                        }
                    }
                }
            }
            return correcto;
        }

        /// <summary>
        /// Busca una tarea por su id en una lista. Devuelve null si no está.
        /// </summary>
        public static Tarea BuscarTarea(List<Tarea> tareas, int idTarea)
        {
            Tarea encontrada = null;
            int i = 0;
            while (i < tareas.Count && encontrada == null)
            {
                if (tareas[i].IdTarea == idTarea)
                {
                    encontrada = tareas[i];
                }
                i++;
            }
            return encontrada;
        }
    }
}
