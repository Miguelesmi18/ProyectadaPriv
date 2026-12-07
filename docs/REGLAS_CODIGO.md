# Reglas y pautas de código · Proyectada

Qué hay que seguir **siempre** al tocar la API, el escritorio o el móvil. Salen de lo que enseñan los
profesores en sus vídeos (fichas `REGLA-0486-xxx`, `PROC-0486-xxx` y `REGLA-0489-xxx` de los apuntes de
clase) y de `docs/contexto/reglas-proyecto-m06-0486.md`.
Si algo de aquí choca con un PDF de los enunciados (`docs/contexto/enunciados/`), **manda el PDF**.

Actualizado: 26/11/2026.

## 0. Lo que no puede fallar

1. **Compila** (API con `dotnet build`, escritorio con Visual Studio o `msbuild`, móvil con `gradlew assembleDebug`)
   y se prueba la pantalla tocada antes de hacer commit.
2. **No se cambia el contrato de la API** (`docs/api-endpoints.md`): JSON en camelCase, fechas `YYYY-MM-DD`,
   errores `{ "error", "mensaje" }`, y los mismos códigos HTTP en cada caso.
3. **Todo lo que no sale en los vídeos lleva encima el comentario de código externo**, con su porqué (apartado 5).
4. Bucles solo con `for`, `while` y `do-while`, y **sin salir de ellos a la fuerza** (`break`, `continue` o
   `return` dentro del bucle): se usa la condición o una variable de control. El `break` del `switch` sí va.
5. Todo en **castellano**. Identificadores sin ñ ni acentos (`Anyadir`, `Contrasena`) (REGLA-0486-013).
6. Ninguna contraseña ni clave en el repositorio, salvo la cadena de conexión de la base del centro, que va en
   `appsettings.json` para que todo el equipo use la misma base (decisión del 26/11/2026; el repositorio es privado).

## 1. API (ASP.NET Core Web API + ADO.NET)

- Plantilla **ASP.NET Core Web API**, **.NET 10** (versión de compatibilidad a largo plazo, la del vídeo 0486_02),
  con OpenAPI (`AddOpenApi` / `MapOpenApi`) y Scalar (`MapScalarApiReference`, `launchUrl: "scalar/v1"`) (REGLA-0486-018, PROC-0486-032).
- Controladores: `[Route("api/[controller]")]` + `[ApiController]`, heredan de `ControllerBase` (REGLA-0486-019, PROC-0486-030).
- Cada endpoint con su verbo (`[HttpGet("{id}")]`…) y `ActionResult<T>` o `ActionResult` (REGLA-0486-020).
  Sin `[FromBody]`: `[ApiController]` ya lee el cuerpo (PROC-0486-030).
- **Variable `result` y un solo `return`** al final del método (REGLA-0486-021). Las comprobaciones se encadenan
  con `if` / `else` en lugar de salir antes.
- Conexión: la clase `BD` (carpeta `Models`) con la `SqlConnection` estática, abierta con `BD.Abrir()` y cerrada
  con `BD.Cerrar()` en el `finally` (REGLA-0486-025, 029).
- SQL siempre con parámetros: `Parameters.Clear()` + `AddWithValue("@x", …)` (REGLA-0486-026).
- `ExecuteNonQuery()` para insert / update / delete; si devuelve 0 filas, `NotFound` (REGLA-0486-027, 030).
- `ExecuteReader()` + `while (reader.Read())` para listas e `if (reader.Read())` para uno, leyendo **por nombre de
  columna** (`reader["total"]`, con `AS total` en la `SELECT`) y convirtiendo con `Convert.ToInt32`… (REGLA-0486-028, PROC-0486-033).
- Errores de SQL Server: `catch (SqlException ex)` y `BDController.VisErrors(ex)`, un `switch (ex.Number)` con
  una variable de mensaje y un solo `return` (PROC-0486-034).
- Constantes con `const` y nombre en MAYÚSCULAS (`Roles.ADMIN`, `Estados.POR_HACER`) (REGLA-0486-010).
- Fuera de temario y **no se usan**: EF Core, Dapper, Newtonsoft, inyección de dependencias, LINQ,
  `ExecuteScalar`, `foreach`, bloques `using (…)` y `async` / `await`.

## 2. Escritorio (Windows Forms, .NET Framework 4.7.2)

- Formularios hechos con el **diseñador** (`FormXxx.cs` + `FormXxx.Designer.cs` con `InitializeComponent()`)
  y llamados `Form` + nombre: `FormLogin`, `FormPrincipal`, `FormUsuario`… (PROC-0486-001, REGLA-0486-009).
- Se abren con `Show()` / `ShowDialog()` y los datos se pasan por el constructor (PROC-0486-008, 009).
  Las pantallas de la derecha del menú son formularios que heredan de `FormPantalla` y se meten en el panel de
  `FormPrincipal` con `TopLevel = false` (externo, ver apartado 5); no se usa `UserControl`, que no sale en clase.
- Los objetos que se crean para dibujar (`Pen`, `Brush`, `GraphicsPath`…) se liberan a mano con `Dispose()`,
  igual que en clase se cierra la conexión a mano; sin bloques `using (…)`.
- **Nombre de los controles**: tipo completo + nombre en camelCase: `textBoxTitulo`, `buttonGuardar`,
  `dateTimePickerInicio`, `dataGridViewUsuarios`, `labelTitulo` (REGLA-0486-001, 002).
  Los controles propios se nombran por el control del que heredan (`RoundedButton` → `button…`).
- Clases de datos con propiedades automáticas en PascalCase, una por archivo (REGLA-0486-014).
- Listas enlazadas a un control con `BindingList<T>` + `DataSource` / `DisplayMember` / `ValueMember` (REGLA-0486-015, PROC-0486-015).
- `DataGridView` de consulta: `AutoGenerateColumns = false`, columnas con `DataPropertyName`, solo lectura,
  `SelectionMode = FullRowSelect`, `MultiSelect = false`, y la fila con `(Tipo)CurrentRow.DataBoundItem` (REGLA-0486-017, PROC-0486-017, 018).
- Código repetido → método `private` del formulario (REGLA-0486-016). `if`, `for` y `while` siempre con llaves (REGLA-0486-011).
- **Cliente de la API** (vídeos «Accés a API des d'un client Forms»):
  - Una clase `HttpClientXxx` por recurso con un solo `static HttpClient client`, constructor estático con
    `BaseAddress` y la cabecera `Accept: application/json` (REGLA-0486-031, PROC-0486-035).
  - Métodos `public static async Task<…> XxxAsync`: los de lectura devuelven el objeto (o `null`), los de
    escritura el `HttpStatusCode`. JSON con `System.Net.Http.Json` (`ReadFromJsonAsync`, `PostAsJsonAsync`…).
  - En el formulario: `private async void button…_Click`, se decide por el `HttpStatusCode`
    (`Created`, `OK`, `NoContent`, `NotFound`…) y lo inesperado con `try` / `catch (Exception ex)` + `MessageBox` (REGLA-0486-032, 033).
  - Paso de datos entre el objeto y el formulario con `xxxToForm(x)`, `FormToXxx()` y `cleanForm()` (REGLA-0486-034).

## 3. Móvil (Kotlin, Android)

- Paquetes `activities`, `adapters`, `datamodel` y `api`; una clase por archivo (REGLA-0489-058, 094).
- Activities creadas a mano (layout + clase que hereda de `AppCompatActivity()` + alta en el manifest) (039, 040).
- Layouts escritos en XML con `LinearLayout`; vistas con `val x: Tipo = findViewById(R.id.…)` (004, 006, 010).
- `id` solo en lo que usa el código, con prefijo de tipo + pantalla + nombre (`TxtLoginUsuario`, `BtnTareasNueva`)
  y sin repetirse entre layouts (008, 044). Prefijos de clase: `Txt`, `Btn`, `Lbl`, `Rd`, `Grp`, `Lst`, `Img`, `Frg`.
  Ampliación del equipo: `Lay` (contenedor), `Vw` (View) y `Chk` (CheckBox).
- Textos en `strings.xml` (es, `values-ca`, `values-en`), medidas repetidas en `dimens.xml` y colores en `colors.xml` (015).
- Llave `{` en su propia línea, sin `;`, `val` si no se reasigna (011, 013, 014). Errores con `Toast.LENGTH_LONG` desde `Avisos` (017).
- Listas con `RecyclerView`, `ViewHolder` interno y el clic gestionado por el adapter (051, 052, 055, 056).
- API con Retrofit: por cada llamada una interfaz `ApiXxx` y un `object RetrofitXxxClient` con `getInstance()`,
  la URL raíz solo en `SharedData.PROJECT_ROOT`, `data class` con `@SerializedName` en cada campo (068, 070, 071).
- La llamada en `GlobalScope.launch()` con `execute()` y lo que toca la pantalla dentro de `runOnUiThread()` (069).
  Las llamadas de una pantalla van una detrás de otra, nunca dos a la vez.
- Sesión en un archivo de texto (`FileWriter` / `BufferedReader` + `readLine()`), como en 0490 (REGLA-0490-008, 011).

## 4. Base de datos

- Script `database/gestion_proyectos.sql`: crea solo nuestras tablas y vistas en `gespro_dam01` (no crea ni borra la base).
- Usuario propio de la base, nunca `sa` (REGLA-0486-022).

## 5. Código externo (lo que no sale en los vídeos)

Encima del método, clase o bloque que lo usa (uno por bloque, no uno por línea), la línea **literal** y
debajo el porqué:

```csharp
// Esta parte es de información externa que no sale en los vídeos
// Por qué: el enunciado 0490 pide login con roles y en clase no se ve autenticación.
```

Antes de usar algo externo se busca si hay una forma de clase de hacerlo; solo si no la hay (o la de clase no
sirve para lo que pide el enunciado o el manual de identidad) se usa, con su comentario.

### API

| Qué | Por qué |
| --- | --- |
| JWT (`AddAuthentication`, `AddJwtBearer`, `[Authorize]`, `TokenJwt`, `Sesion`) | El enunciado 0490 pide roles con permisos distintos; el token lleva el rol y la API lo comprueba en cada petición |
| BCrypt y `RandomNumberGenerator` (`Contrasenas`) | El enunciado 0490 pide guardar la contraseña cifrada (Blowfish con BCrypt), nunca en claro |
| Cadena de conexión en `appsettings.json` (en clase va escrita en `BD.cs`) | Se cambia de servidor o de contraseña sin tocar el código; quien tenga un `appsettings.Development.json` propio usa el suyo |
| `Monitor` en `BD.Abrir()` / `BD.Cerrar()` | En clase hay un solo cliente; aquí el escritorio y el móvil llaman a la vez y la conexión única se rompía |
| `AddDocumentTransformer` (servidor `localhost:5080`) | Sin él, Scalar llama a `0.0.0.0` y las pruebas fallan |
| Lambdas y `Task` de `Program.cs` (`OnChallenge`, `OnForbidden`) | Es la única forma que da ASP.NET de configurar estos servicios y de devolver los 401 / 403 con `{ error, mensaje }` |
| `DateOnly` y tipos con `?` | Las columnas son `DATE`, el contrato pide `YYYY-MM-DD` y algunos campos son opcionales |
| `StatusCode(403)`, `Unauthorized`, `Conflict`, `NoContent` | Los fija `docs/api-endpoints.md`; los clientes deciden qué mostrar por el código |
| `[HttpPatch]` | El contrato cambia solo el estado de una tarea con `PATCH /api/tareas/{id}/estado` |

### Escritorio

| Qué | Por qué |
| --- | --- |
| Cabecera `Authorization: Bearer` | La API pide el token del login en cada petición; en los vídeos la API no tiene login |
| Leer el `{ error, mensaje }` de la respuesta | El vídeo solo muestra el código; así el usuario ve el motivo concreto que da la API |
| `PatchAsJsonAsync` | El endpoint de cambio de estado de la API es `PATCH` (en los vídeos solo salen Get, Post, Put y Delete) |
| `[JsonPropertyName]` | Algún campo del JSON no coincide con el nombre de la propiedad en C# |
| `OnPaint`, `GraphicsPath` (controles redondeados, cronograma, gráficos) | El manual de identidad y el wireframe piden formas y gráficos que los controles estándar no tienen |
| Arrastrar y soltar en el tablero | El wireframe D06 mueve las tarjetas de una columna a otra |
| `Timer` | El aviso del wireframe desaparece solo a los pocos segundos |
| `File`, `SaveFileDialog`, `Path` | El informe CSV que pide PROJ_01 y recordar el último usuario del login |
| `CultureInfo` | Leer el coste y las horas con punto decimal aunque Windows esté en castellano |
| `InstalledFontCollection` | Usar Montserrat e Inter (manual de identidad) si están instaladas y, si no, Segoe UI |
| `List.Sort` con comparador | Ordenar las tareas por fecha como en el wireframe |
| Formularios dentro de un panel (`TopLevel = false`, sin borde, `Dock = Fill`) | El wireframe tiene un menú fijo a la izquierda y solo cambia la zona de la derecha (y las pestañas del proyecto); en clase los formularios se abren como ventanas |
| `Ui.VentanaDe` (`Control.TopLevelControl`) | Dentro de un formulario metido en un panel, `FindForm()` devuelve la propia pantalla; los avisos tienen que salir encima de `FormPrincipal` |
| `HttpClientApi.UltimoError` / `UltimoCodigo` | Guardan el mensaje y el código del último error de la API para enseñarlo en el formulario (patrón del proyecto de clase Topohit) |

### Móvil

| Qué | Por qué |
| --- | --- |
| `@Header`, `@Path`, `@Body`, `@PUT`, `@PATCH` (Retrofit) | La API pide el token y recibe JSON en el cuerpo; en los vídeos solo salen `@GET`, `@POST` y `@Query` |
| `response.code()` | Avisar distinto con 401, 403, 404 o 409 |
| `catch (e: Exception)` alrededor de `execute()` | Sin red, `execute()` lanza una excepción y la app se cerraría |
| `AppCompatDelegate`, `LocaleListCompat`, `localeConfig` | El enunciado pide cambiar de idioma dentro de la app; en clase solo sale un `strings.xml` por idioma |
| `getString(R.string.x, arg)` con `%1$s` y `String.format` | El orden de las palabras cambia entre castellano, catalán e inglés, y los decimales llevan la coma del idioma |
| `java.time.LocalDate` | Calcular el lunes de la semana y sumar días sin errores |
| `DatePickerDialog` | Elegir la fecha sin escribirla a mano |
| `getColor`, `setBackgroundResource` y fondos `<shape>` | Los colores y las esquinas del manual de identidad (en clase solo `Color.RED`) |
| `ImageButton`, `CheckBox`, `ScrollView`, `HorizontalScrollView`, `ProgressBar` | Volver, marcar la subtarea, pantallas largas y el tablero por columnas del wireframe |
| `Intent.flags` (`CLEAR_TASK`) | Volver al login sin dejar pantallas con la sesión caducada detrás |
| `fitsSystemWindows` | Desde Android 15 la app se dibuja debajo de la barra de estado |
| `usesCleartextTraffic` | La API va por `http` en el ordenador de clase |
