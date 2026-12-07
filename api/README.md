# API · ASP.NET Core Web API

API REST que usan la app de escritorio y la móvil. Lee y escribe en la base SQL Server `gespro_dam01`, alojada en el servidor del centro (`vps-5d4cfa08.vps.ovh.net`),
con **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`), como se ha visto en clase.

## Paquetes NuGet

| Paquete | Para qué |
|---|---|
| `Microsoft.Data.SqlClient` | ADO.NET para SQL Server |
| `Scalar.AspNetCore` + `Microsoft.AspNetCore.OpenApi` | Pantalla para probar los endpoints (`/scalar/v1`) |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Token JWT del login (módulo 0490) |
| `BCrypt.Net-Next` | Hash de contraseñas (módulo 0490) |

## Cómo ponerla en marcha en otro ordenador

1. La base es `gespro_dam01`, en el **servidor SQL Server del centro** (`51.83.192.177`, es decir `vps-5d4cfa08.vps.ovh.net`, SQL Server 2022). Las tablas ya están creadas. Para
   volver a crearlas, mira [`../database/README.md`](../database/README.md).
2. No hay que configurar nada: `Proyectada.Api/appsettings.json` ya lleva la cadena de conexión del servidor
   del centro (`51.83.192.177`, usuario `gespro_dam01`, **autenticación de SQL Server**), así todo el equipo
   usa la misma base. Decisión del equipo del 26/11/2026: el repositorio es privado.
   Si alguien quiere otra base solo en su ordenador (por ejemplo un SQL Server local), copia
   `appsettings.Development.example.json` a `Proyectada.Api/appsettings.Development.json` (está en `.gitignore`)
   y cambia la cadena: ese archivo manda sobre `appsettings.json`. Para SQL Server local se pone
   `Trusted_Connection=True;` en lugar de `User Id` y `Password`.
3. Abre `Proyectada/Proyectada.slnx` (o `Proyectada.Api.csproj`) con un Visual Studio que tenga .NET 10 (el del vídeo 0486_02)
   y ejecuta el perfil **http**.
4. Comprueba que `http://localhost:5080/health` responde `{"estado":"ok"}`. Los endpoints se prueban en
   `http://localhost:5080/scalar/v1`.

Si la conexión falla, la API responde `ERROR_BBDD` con el mensaje «No se puede conectar a la base de datos.
Revisa el Server…».

## Estructura

```
Proyectada.Api/
├── Controllers/   Un controlador por recurso: Auth, Roles, Usuarios, Proyectos, Tareas, RegistrosHoras
│                  + BDController (VisErrors: traduce los errores de SQL Server)
├── Models/        BD (conexión estática), clases de datos (…Dto), consultas compartidas
│                  (TareasBD, ProyectosBD), Sesion, TokenJwt, Contrasenas y Constantes
└── Program.cs     Scalar, JWT y la conexión
```

Todos los métodos siguen el mismo esquema:

```csharp
try
{
    BD.conexion.Open();
    // SqlCommand con parámetros @...
}
catch (SqlException ex)
{
    return BadRequest(new { error = "ERROR_BBDD", mensaje = BDController.VisErrors(ex) });
}
finally
{
    if (BD.conexion.State == ConnectionState.Open) BD.conexion.Close();
}
```

## Reglas que cumple

Sigue los vídeos de ADO.NET de clase (`docs/contexto/reglas-proyecto-m06-0486.md`):

- Lecturas con `ExecuteReader` + `while (reader.Read())` o `if (reader.Read())`. Para un solo dato
  (un `COUNT(*)` o el id nuevo) se usan `BD.LeerValor` y `BD.LeerEntero`, que hacen lo mismo. No se usa `ExecuteScalar`.
- Escrituras con `ExecuteNonQuery`, parámetros con `Parameters.Clear()` + `AddWithValue("@...")` y `[FromBody]`.
- Bucles `for` y `while` sin salidas forzadas (`break`, `continue` o `return` dentro del bucle).
- Lo que no sale en los vídeos (JWT, BCrypt, `DateOnly`, la cadena en `appsettings.json`...) lleva
  encima el comentario `// Esta parte es de información externa que no sale en los vídeos` y, debajo,
  `// Por qué: ...` con el motivo. La lista completa está en [`../docs/REGLAS_CODIGO.md`](../docs/REGLAS_CODIGO.md).

- JSON en camelCase y fechas `YYYY-MM-DD`.
- Roles `ADMIN` y `TECNICO`; estados de tarea `POR_HACER`, `EN_PROGRESO`, `EN_REVISION`, `HECHO`.
- Una tarea bloqueada (alguna tarea previa sin acabar) no puede pasar a `EN_PROGRESO`: devuelve 409.
- Los usuarios no se borran: `DELETE` pone `activo = 0`.
- Errores con el formato `{ "error": "CODIGO", "mensaje": "texto" }`.

## Probar

Ejecuta el perfil `http` y abre `http://localhost:5080/scalar/v1`, o usa `Proyectada.Api.http`
desde Visual Studio (hace el login y reutiliza el token automáticamente).
