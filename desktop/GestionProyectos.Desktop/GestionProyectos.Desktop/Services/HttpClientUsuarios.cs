using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GestionProyectos.Desktop.Models;

namespace GestionProyectos.Desktop.Services
{
    // Llamadas a la API de usuarios (pantallas D03, D04, D11 y D12).
    // Las lecturas devuelven null si la API da un error y las escrituras el HttpStatusCode;
    // en los dos casos el motivo queda en HttpClientApi.UltimoError.
    internal class HttpClientUsuarios
    {
        /// <summary>
        /// Pide a la API todos los usuarios.
        /// </summary>
        public static async Task<List<Usuario>> GetUsuariosAsync()
        {
            List<Usuario> usuarios = null;
            string path = "api/usuarios";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                usuarios = await response.Content.ReadFromJsonAsync<List<Usuario>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return usuarios;
        }

        /// <summary>
        /// Solo los técnicos activos (para elegir los miembros de un proyecto).
        /// </summary>
        public static async Task<List<Usuario>> GetTecnicosActivosAsync()
        {
            List<Usuario> tecnicos = null;
            string path = "api/usuarios?activo=true&rol=TECNICO";
            HttpResponseMessage response = await HttpClientApi.client.GetAsync(path);
            if (response.IsSuccessStatusCode)
            {
                tecnicos = await response.Content.ReadFromJsonAsync<List<Usuario>>();
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return tecnicos;
        }

        /// <summary>
        /// Da de alta un usuario. Devuelve el código de estado (Created si ha ido bien).
        /// </summary>
        public static async Task<HttpStatusCode> PostUsuarioAsync(string usuario, string nombre, string apellidos, string email,
                                                                  string password, string rol, decimal costeHora)
        {
            UsuarioNuevoDatos datos = new UsuarioNuevoDatos();
            datos.Usuario = usuario;
            datos.Nombre = nombre;
            datos.Apellidos = apellidos;
            datos.Email = email;
            datos.Password = password;
            datos.Rol = rol;
            datos.CosteHora = costeHora;

            string path = "api/usuarios";
            HttpResponseMessage response = await HttpClientApi.client.PostAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Modifica un usuario. Devuelve el código de estado (OK si ha ido bien).
        /// </summary>
        public static async Task<HttpStatusCode> PutUsuarioAsync(int id, string usuario, string nombre, string apellidos,
                                                                 string email, string rol, decimal costeHora, bool activo)
        {
            UsuarioEditarDatos datos = new UsuarioEditarDatos();
            datos.Usuario = usuario;
            datos.Nombre = nombre;
            datos.Apellidos = apellidos;
            datos.Email = email;
            datos.Rol = rol;
            datos.CosteHora = costeHora;
            datos.Activo = activo;

            string path = "api/usuarios/" + id;
            HttpResponseMessage response = await HttpClientApi.client.PutAsJsonAsync(path, datos);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// No borra al usuario: lo desactiva (activo = 0) para conservar sus horas.
        /// Devuelve NoContent si ha ido bien.
        /// </summary>
        public static async Task<HttpStatusCode> DeleteUsuarioAsync(int id)
        {
            string path = "api/usuarios/" + id;
            HttpResponseMessage response = await HttpClientApi.client.DeleteAsync(path);
            if (!response.IsSuccessStatusCode)
            {
                await HttpClientApi.GuardarError(response);
            }
            return response.StatusCode;
        }

        /// <summary>
        /// Genera una contraseña temporal y la devuelve (solo se puede ver esta vez).
        /// Devuelve null si la API da un error. Es un POST, pero devuelve lo que contesta la API
        /// (como un Get) porque la pantalla tiene que enseñar la contraseña.
        /// </summary>
        public static async Task<string> PostRestablecerPasswordAsync(int id)
        {
            string temporal = null;
            string path = "api/usuarios/" + id + "/restablecer-password";
            HttpResponseMessage response = await HttpClientApi.client.PostAsync(path, null);
            if (response.IsSuccessStatusCode)
            {
                RespuestaPassword respuesta = await response.Content.ReadFromJsonAsync<RespuestaPassword>();
                temporal = respuesta.PasswordTemporal;
            }
            else
            {
                await HttpClientApi.GuardarError(response);
            }
            return temporal;
        }

        /// <summary>
        /// Horas imputadas por un usuario entre dos fechas.
        /// </summary>
        public static async Task<List<RegistroHoras>> GetHorasUsuarioAsync(int id, DateTime desde, DateTime hasta)
        {
            List<RegistroHoras> horas = null;
            string path = "api/usuarios/" + id + "/horas?desde=" + desde.ToString("yyyy-MM-dd")
                        + "&hasta=" + hasta.ToString("yyyy-MM-dd");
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
    }
}
