using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Base de datos ----------
// La clase estática BD y BD.conexion son las de clase.
// Esta parte es de información externa que no sale en los vídeos
// En el vídeo la cadena de conexión va escrita en BD.cs. Aquí se lee de la configuración
// (appsettings.json, que se sube a GitHub para que todo el equipo use la misma base).
// Por qué: así se cambia de servidor o de contraseña sin tocar el código; si alguien tiene un
// appsettings.Development.json propio, ese manda en su ordenador.
BD.conexion = new SqlConnection(builder.Configuration.GetConnectionString("GestionProyectos"));

// ---------- Datos del token JWT (están en appsettings.json, apartado "Jwt") ----------
// Esta parte es de información externa que no sale en los vídeos
// Token JWT del login (módulo 0490)
// Por qué: el enunciado 0490 pide roles con permisos distintos; el token lleva el rol y la API lo comprueba en cada petición.
TokenJwt.Clave = builder.Configuration["Jwt:Clave"];
TokenJwt.Emisor = builder.Configuration["Jwt:Emisor"];
TokenJwt.HorasValidez = Convert.ToInt32(builder.Configuration["Jwt:HorasValidez"]);

// ---------- Servicios ----------
builder.Services.AddControllers();
// Documento OpenAPI que lee Scalar (como en el vídeo 0486_02)
builder.Services.AddOpenApi(opciones =>
{
    // Esta parte es de información externa que no sale en los vídeos
    // Por qué: sin él, Scalar llama a 0.0.0.0 y las pruebas fallan.
    // La API escucha en 0.0.0.0 (para que llegue el emulador) y .NET pone esa dirección
    // como servidor del documento. El navegador no puede llamar a 0.0.0.0, así que se cambia
    // por localhost:5080 para que Scalar pueda probar las peticiones.
    opciones.AddDocumentTransformer((documento, contexto, cancelacion) =>
    {
        documento.Servers.Clear();
        Microsoft.OpenApi.OpenApiServer servidor = new Microsoft.OpenApi.OpenApiServer();
        servidor.Url = "http://localhost:5080";
        documento.Servers.Add(servidor);
        return Task.CompletedTask;
    });
});   // genera el documento que muestra Scalar

// Esta parte es de información externa que no sale en los vídeos
// Login con token JWT (módulo 0490): la API comprueba el token en cada petición.
// Las lambdas (opciones => ..., OnChallenge y OnForbidden con su Task) son la forma obligatoria
// de configurarlo en ASP.NET Core.
// Por qué: el enunciado 0490 pide roles con permisos distintos, y es la única forma que da ASP.NET
// de configurar estos servicios y de devolver los 401 / 403 con { error, mensaje }.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = true;
        opciones.TokenValidationParameters = TokenJwt.ParametrosValidacion();

        // Cuando [Authorize] rechaza la petición antes de llegar al controlador
        // (sin token, token caducado o rol que no toca), la respuesta lleva el mismo
        // formato de error que el resto de la API: { "error", "mensaje" }
        opciones.Events = new JwtBearerEvents();
        opciones.Events.OnChallenge = contexto =>
        {
            contexto.HandleResponse();
            contexto.Response.StatusCode = 401;
            contexto.Response.ContentType = "application/json; charset=utf-8";
            return contexto.Response.WriteAsync(
                "{\"error\":\"SIN_SESION\",\"mensaje\":\"Falta el token o ya no es válido\"}");
        };
        opciones.Events.OnForbidden = contexto =>
        {
            contexto.Response.StatusCode = 403;
            contexto.Response.ContentType = "application/json; charset=utf-8";
            return contexto.Response.WriteAsync(
                "{\"error\":\"SIN_PERMISO\",\"mensaje\":\"Tu rol no puede hacer esta acción\"}");
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// ---------- Scalar (visto en clase) ----------
if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI que lee Scalar (como en el vídeo 0486_02)
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
