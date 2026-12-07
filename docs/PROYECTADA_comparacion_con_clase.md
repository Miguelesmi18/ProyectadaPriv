# PROYECTADA · Comparación de la API y el escritorio con lo visto en clase

Qué está hecho como en los vídeos, qué hay que cambiar, qué se deja (con su explicación) y qué se propone quitar. El móvil no entra: se revisará aparte.

**Referencia:** `docs/contexto/`.

- Los enunciados (`enunciados/*.pdf`) dicen **qué** hay que hacer.
- `reglas-proyecto-m06-0486.md` dice **cómo** se ha enseñado a hacerlo (vídeos de M06 y 0486).
- Además se han revisado los vídeos del bloque **«Accés a API des d'un client Forms»** de la web del módulo 0486_02 (*Materials*): «AccesFormAApi1» (presentación), «AccesFormAApi2 Get», «AccesFormAApi2 Post» y «AccesFormAApi4 Delete». El resumen de las reglas no los incluía (decía «No aparece en las fuentes»). Lo que enseñan está en el apartado 3.0.

Cada punto se ha comprobado en el código. Los números de línea de los apartados 1 a 5 son de **antes** de los cambios (12/11/2026).

## 🧽 Revisión general del 26/11/2026 (API, escritorio y móvil)

Segunda pasada, ahora con las fichas verificadas de los apuntes de clase (`REGLA-0486-xxx`, `REGLA-0489-xxx`) y el
proyecto de clase Topohit como referencia. Las reglas que quedan y el porqué de cada cosa externa están en
[`REGLAS_CODIGO.md`](REGLAS_CODIGO.md). Los nombres de clases y archivos de los apartados siguientes son los de
antes de esta revisión.

| Parte | Cambio | Ficha |
| --- | --- | --- |
| Todas | Cada comentario de código externo lleva debajo `// Por qué: ...` | Apartado 10 de las reglas |
| API | .NET 10 (versión de compatibilidad a largo plazo del vídeo 0486_02); `AddOpenApi` / `MapOpenApi` ya no son externos | REGLA-0486-018 |
| API | Variable `result` y un solo `return` por método | REGLA-0486-021 |
| API | Sin `[FromBody]` | PROC-0486-030 |
| API | `LeerValor(cmd, "columna")` con alias `AS id` / `AS total`; `BD.conexion { get; set; }` | REGLA-0486-025, 028 |
| API | `VisErrors` con variable de mensaje y `break` (casos -2 y 18456); constantes en MAYÚSCULAS; sin `string.Join` | PROC-0486-034, REGLA-0486-010 |
| API | Cadena de conexión de la base del centro en `appsettings.json`, para que todo el equipo use la misma base (decisión del equipo) | — |
| Escritorio | Formularios `FormXxx` (`FormLogin`, `FormPrincipal`, `FormProyecto`…) y controles con el tipo completo (`textBoxTitulo`, `buttonGuardar`…) | REGLA-0486-001, 002, 009 |
| Escritorio | Cliente HTTP sin excepción propia: lecturas que devuelven el objeto o `null`, escrituras que devuelven el `HttpStatusCode`, y el formulario decide por el código | REGLA-0486-031, 033 |
| Escritorio | `proyectoToForm` / `FormToProyecto`, `usuarioToForm` / `FormToUsuario`, `tareaToForm` / `FormToTarea` | REGLA-0486-034 |
| Escritorio | Llaves siempre, `Dispose()` manual en lugar de `using (…)` y sin `return;` de salida anticipada | REGLA-0486-011 |
| Escritorio | Las pantallas dejan de ser `UserControl`: son `Form` metidos en el panel (`FormPantalla`, `FormPanel`, `FormProyectos`, `FormDetalleProyecto`, `FormDetalleTarea`, `FormUsuarios`, `FormTablero`, `FormCronograma`, `FormEstadisticas`) | PROC-0486-008 |
| Escritorio | `FormLogin` y `FormConfirmar` hechos con el diseñador | PROC-0486-001 |
| Móvil | `dimens.xml`, colores y símbolos en recursos; vuelta al login tras un 401 sin pantallas detrás; fuera ConstraintLayout | REGLA-0489-015 |
| Alcance | Fuera las tareas opcionales sin código: RSA (0490), tableta y arrastrar en el móvil (0489) | Enunciados |

**Cómo se probó:** la API, con las 72 peticiones de `Proyectada.Api.http` y 31 casos de error contra una base LocalDB
(mismos códigos y respuestas que antes); el cliente del escritorio, llamando a sus métodos contra esa API; y el
escritorio, recorriendo la app (login, panel, proyectos, tablero, cronograma, estadísticas, tarea, usuarios y
avisos) con capturas idénticas a las de la versión anterior. El móvil compila; queda probarlo en el emulador (T57).

## ✅ Estado: todo aplicado (tarea T51, rama `dev-borja`)

| # | Cambio | Dónde | Comprobado |
| --- | --- | --- | --- |
| 2.1 | `ExecuteScalar` → `ExecuteReader` con `BD.LeerValor` y `BD.LeerEntero` | API | 21 pruebas de la API contra LocalDB |
| 2.2 | `Dictionary` → `TareasPorEstadoDto` (JSON `porHacer`, `enProgreso`, `enRevision`, `hecho`) | API + escritorio | Resumen y pestaña Estadísticas |
| 2.3 | `VisErrors` y `[FromBody]` | API | Compila y pasa las pruebas |
| 2.4 | Bucles: sin `foreach` y sin salidas forzadas | API + escritorio | Recuento automático: 0 casos pendientes |
| 3.0 | Cliente HTTP como en el vídeo: `HttpClientApi` + una clase por recurso, `System.Net.Http.Json`, `HttpStatusCode` | Escritorio | 13 pruebas del cliente y la app abierta: login, panel, tablero, cronograma, estadísticas, usuarios y guardar tarea |
| 3.1 | `SubtareaForm` hecha con el diseñador (`.Designer.cs` con `InitializeComponent`) | Escritorio | Ventana abierta en la app |
| 3.2 | `ListBox` + `BindingList` en «Añadir dependencia» | Escritorio | Ventana abierta en la app |
| 3.3 | `DataGridView` con `DataSource`, `DataPropertyName` y `DataBoundItem` (Estadísticas y Usuarios) | Escritorio | Las dos tablas se ven igual que antes |
| 3.4 | Clases internas a su propio archivo (10 archivos nuevos) | Escritorio | Compila |
| 5.1 y 5.2 | Quitados Exportar PDF y el arrastre del cronograma | Escritorio | Pestañas Cronograma y Estadísticas |
| 1 | Comentario obligatorio en todo lo que queda fuera de los vídeos | API + escritorio | Revisado en el código |
| D1 | API en .NET 9; paquete JWT alineado a 9.0.0 | API | — |

**Queda fuera del código (lo hace el equipo):**

- Quitar del wireframe de Figma el botón «Exportar PDF» (D09) y la nota de arrastrar barras (D08).
- Actualizar la T43 de Airtable (ya no hay PDF) y subir este documento y los `docs/` actualizados a Notion (T08, T15 y la página de T51).
- Quien no tenga .NET 9 tiene que instalar el runtime de ASP.NET Core 9 para arrancar la API.

**Resumen del punto de partida:**

- La estructura ya era la de clase: ADO.NET con `BD.conexion`, parámetros, `try/catch/finally`, `vis_errors`, controladores con Scalar y WinForms en .NET Framework 4.7.2.
- **Lo más urgente era una regla que no se cumplía en ningún archivo:** todo lo que no sale en los vídeos tiene que llevar encima el comentario obligatorio (apartado 1).
- Después venían los cambios para parecerse a clase (apartados 2 y 3), lo que se deja con su explicación (apartado 4) y lo que se quita (apartado 5).

---

## 0. Lo que ya se hace igual que en clase

| Lo que hacéis | Dónde se vio (`reglas-proyecto-m06-0486.md`) |
| --- | --- |
| Clase estática `BD` con `BD.conexion` (API) | M06 P4 02 · Conexión a ADO.NET |
| `SqlCommand` con `Parameters.Clear()` y `AddWithValue("@...")` | 0486 02 02 · Insert, delete i update |
| `ExecuteReader()` con `while (reader.Read())` para listas e `if (reader.Read())` para uno | 0486 02 03 · Selects |
| `ExecuteNonQuery()` y `NotFound(...)` si no hay filas afectadas | 0486 02 02 / 02 04 |
| `try` / `catch (SqlException ex)` / `finally` con `if (BD.conexion.State == ConnectionState.Open) BD.conexion.Close();` | 0486 02 04 · Control de errores |
| `BDController` estático en `Controllers/` que traduce `ex.Number` (2, 547, 2627 y además 53 y 2601) | 0486 02 04 · Control de errores |
| `ControllerBase`, `[ApiController]`, `[Route("api/[controller]")]`, `[HttpGet("{id}")]`… | 0486 03 01 · API introducció |
| `ActionResult<T>`, `Ok()`, `NotFound()`, `BadRequest()`, `CreatedAtAction()` | 0486 03 01 · API introducció |
| Scalar (`MapScalarApiReference`, `launchUrl: "scalar/v1"`) y archivo `.http` | 0486 02 02 y 0486 03 01 |
| Todo síncrono en la API: ni `async`, ni LINQ, ni EF, ni `using (...)` | Apartado 9 de las reglas |
| Escritorio en Windows Forms con .NET Framework 4.7.2 | M06 P1 01 · Crear proyecto |
| Ventanas modales con `ShowDialog()` y paso de datos con constructores con parámetros | M06 P1 05 · Comunicar formularios |
| `MessageBox.Show(...)` | M06 P2 04 / P2 06 |
| Clases con propiedades `{ get; set; }` | M06 P2 05 · Clases |
| `List<T>`, `if`, `while`, `for` | M06 P2 03 y P2 06 |
| Sin lambdas (salvo una en `Program.cs` de la API), sin `?:`, `??`, `?.`, `var` en el escritorio, ni `$"..."` | Lo comprobado en el código |
| Escritorio: `static HttpClient` compartido, manejadores `private async void boton_Click`, `await`, `Task<T>`, `HttpResponseMessage` y `IsSuccessStatusCode` | 0486_02 · Accés a API des d'un client (vídeos Api1, Get, Post y Delete) |

> ⚠️ **`foreach` no sale en clase.**
> - Revisados los vídeos «M06 P2 03 Instrucciones de flujo» (`switch`, `for`, `while` y `do-while`) y «M06 P2 02 Arrays»: en ninguno sale.
> - En «M06 P2 06 Listas» se recorre la lista enlazándola al control, no con bucles.
> - Se usa 12 veces en la API y 93 en el escritorio. Opciones: pasarlo a `for (int i = 0; i < lista.Count; i++)`, que es mecánico, o dejarlo con el comentario obligatorio. Ver D6.

---

## Correcciones al documento anterior

| Lo que decía | Lo que es |
| --- | --- |
| «Solo hay 4 cosas que conviene cambiar» | Faltaba lo más importante: la **regla del apartado 10** de las reglas (comentario obligatorio). Ahora no aparece ni una vez en la API ni en el escritorio. |
| «No hay LINQ, lambdas, …, justo lo que piden las instrucciones» | Es cierto para LINQ y lambdas. Pero la lista de cosas que no se enseñan (apartado 9) también incluye **`ExecuteScalar`** (21 usos en la API), **Newtonsoft.Json**, **`async/await`** (73 `async` y 102 `await` en el escritorio) y los **bloques `using (...)`** (unos 80 en el escritorio). |
| «Las instrucciones dicen que no hay que cambiar la forma de conectar que ya usáis» (2.8) | Eso no está en `docs/contexto`. Pero revisando los vídeos de 0486_02 se ve que **`async/await` y `HttpClient` sí se enseñan en clase**, así que no necesitan el comentario obligatorio. Lo que no se enseña es **Newtonsoft.Json**: en clase se usa `System.Net.Http.Json` (`ReadFromJsonAsync`, `PostAsJsonAsync`…). Ver el apartado 3.0. |
| Las reglas dicen que «`async/await` no se utiliza en ningún vídeo» | Vale para los vídeos de ADO.NET y de la API, que son síncronos. Para el cliente de escritorio **sí se enseña**: la presentación «AccesFormAApi1» tiene diapositivas de `async i await`, `Task` y `HttpClient`. |
| Criterios «0488 RA1.3» y «0488 RA3» | No aparecen en `docs/contexto`. Puede que sean de la rúbrica del módulo, pero hay que confirmarlo con ella antes de usarlos como argumento. |
| «Avisad a Sergi si el móvil lee `POR_HACER`» (1.3) | El móvil todavía no llama a la API, así que no le afecta. |
| Tabla con `DataSource` solo en `UsuariosVista` (1.2) | Hay **dos** `DataGridView` rellenados con `Rows.Add`: `UsuariosVista.cs:247` y `EstadisticasControl.cs:378`. |
| No mencionaba `BindingList` | Es lo más característico del vídeo M06 P2 06 y se usa **0 veces**. Tampoco hay ningún `ComboBox` ni `ListBox`. |
| Clases internas (1.4) | Son 11 (falta `HorasPersona`, en `EstadisticasControl.cs:56`). También hay archivos con varias clases públicas: `UI/Componentes.cs` (10), `Models/DatosEnvio.cs` (8) y `Models/Tarea.cs` (6). |
| Las líneas del PDF y del arrastre del cronograma | **Correctas**, comprobadas una a una. |

---

## 1. Obligatorio: el comentario de lo que no sale en los vídeos

La regla (apartado 10 de `reglas-proyecto-m06-0486.md`) dice que cualquier código, biblioteca o técnica que no salga en los vídeos lleva encima, literal:

```csharp
// Esta parte es de información externa que no sale en los vídeos
```

**Cómo aplicarlo sin llenar el código de comentarios:**

- Un comentario encima de cada **método, clase o bloque** que use algo externo, no uno por línea.
- Si toda una clase es externa (por ejemplo `TokenJwt` o `ApiClient`), basta con uno encima de la clase.

### API: dónde va el comentario

Esto es lo que queda si se aplican los cambios del apartado 2.

| Qué | Dónde |
| --- | --- |
| Cadena de conexión leída de `appsettings.json` | `Program.cs:11` |
| Token JWT: `AddAuthentication` / `AddJwtBearer` (la única lambda) y `[Authorize]` | `Program.cs:23-29`, `Models/TokenJwt.cs` (clase entera), `Models/Sesion.cs` (claims) |
| `AddOpenApi()` / `MapOpenApi()` (.NET 9) | `Program.cs:20` y `:35` |
| BCrypt y la contraseña temporal (`RandomNumberGenerator`) | `Models/Contrasenas.cs` (clase entera) |
| `DateOnly` y su conversión | `Models/BD.cs` (`Fecha`, `LeerFecha`) y los DTO |
| `Unauthorized`, `Conflict`, `NoContent`, `StatusCode(403, …)` | Un comentario por controlador, encima de la clase (no salen en la tabla del apartado 4 de las reglas) |
| `string.Join` | `Models/ProyectosBD.cs:137` |

### Escritorio: dónde va el comentario

| Qué | Dónde | Usos |
| --- | --- | --- |
| ~~`HttpClient` y `async/await`~~ | **No necesitan comentario**: se enseñan en 0486_02 (apartado 3.0) | |
| Newtonsoft.Json (`JsonConvert`, `JsonSerializerSettings`, `[JsonProperty]`) | `Services/ApiClient.cs`, `Models/Usuario.cs:16` y `Models/ResumenProyecto.cs:30-39`. **Desaparece si se aplica el 3.0.** | |
| `HttpRequestMessage` + `SendAsync` genérico y la cabecera `Authorization: Bearer` del token | `Services/ApiClient.cs` (en clase se llama directamente a `GetAsync`, `PostAsJsonAsync`… y no hay token) | |
| Bloques `using (...)` (sobre todo `Graphics`, `Pen` y `Brush`) | Componentes (20), CronogramaControl (16), RoundedControls (11), EstadisticasControl (8), UsuarioDialogo y TableroControl (5), ComponentesEliminar (5), MainForm (4), UsuariosVista (3), ProyectosVista y Program (2), y uno en AvisoTareaDialogo, ConfirmarDialogo y PanelVista | ~80 |
| Dibujo propio: `OnPaint`, `Paint` y `System.Drawing.Drawing2D` (`GraphicsPath`) | Clases de `UI/` y gráficos de Estadísticas y Cronograma (encima de cada clase) | 11 archivos |
| `ConfigurationManager.AppSettings` (URL de la API en `App.config`) | `Services/ApiClient.cs:50` | |
| `PrintDocument` (exportar PDF) | `EstadisticasControl.cs` (desaparece si se quita, apartado 5.1) | |

---

## 2. API: cambios para parecerse más a clase

### 2.1 `ExecuteScalar` → `ExecuteReader` ⭐

| | |
| --- | --- |
| **Ahora** | 21 usos de `ExecuteScalar()`: el id del `INSERT` y los `COUNT(*)` de las comprobaciones. |
| **En clase** | `ExecuteScalar` aparece en la lista de cosas que no se enseñan. Las lecturas se hacen con `ExecuteReader` + `if (reader.Read())`. |
| **Esfuerzo** | Bajo y mecánico. No cambia ningún endpoint. |

```csharp
// Antes
int nuevoId = Convert.ToInt32(cmd.ExecuteScalar());

// Después (como en el vídeo 0486 02 03)
cmd.CommandText = "INSERT INTO proyecto (...) VALUES (...); SELECT CAST(SCOPE_IDENTITY() AS INT) AS id";
SqlDataReader reader = cmd.ExecuteReader();
int nuevoId = 0;
if (reader.Read())
{
    nuevoId = Convert.ToInt32(reader["id"]);
}
reader.Close();
```

Los `COUNT(*)` se leen igual: `SELECT COUNT(*) AS total ...` y luego `reader["total"]`.

### 2.2 `Dictionary` → clase con propiedades

| | |
| --- | --- |
| **Ahora** | `ResumenProyectoDto.TareasPorEstado` es un `Dictionary<string, int>` (`Models/Proyectos.cs`), que se rellena con `ContainsKey` (`ProyectosController.cs:537`). |
| **En clase** | No salen los diccionarios; sí las clases con propiedades. |
| **Cambio** | Clase `TareasPorEstadoDto { PorHacer, EnProgreso, EnRevision, Hecho }` y cuatro `if`. En el escritorio, quitar los `[JsonProperty("POR_HACER")]`… de `Models/ResumenProyecto.cs`. |
| **Efecto en el JSON** | `tareasPorEstado` pasa a tener `porHacer`, `enProgreso`, `enRevision` y `hecho`. Hay que actualizar `docs/api-endpoints.md` (y la T08 de Notion). El móvil no se ve afectado porque aún no lo usa. |

### 2.3 Detalles de nombres (opcional y muy rápido)

- `BDController.vis_errors` → `VisErrors`, como en el vídeo (son 40 llamadas, todas iguales).
- `[FromBody]` en los parámetros de `POST` y `PUT`, como en el vídeo `PutCicla(int id, [FromBody] Cicla cicla)`. No cambia el funcionamiento, porque `[ApiController]` ya lo hace solo.

### 2.4 Bucles como en clase (API y escritorio)

Regla de los profesores (apartado 11.3 de las reglas): solo `for`, `while` y `do-while`, y **nunca se sale de un bucle forzándolo**.

| Qué | Dónde | Cambio |
| --- | --- | --- |
| `foreach` | 12 en la API y 93 en el escritorio | `for (int i = 0; i < lista.Count; i++) { Tarea t = lista[i]; ... }` |
| `continue;` dentro de un bucle | API: `Models/TareasBD.cs:282`. Escritorio: `AsignarDialogo.cs:86`, `EstadisticasControl.cs:230` y `:374`, `ProyectosVista.cs:230`, `TableroControl.cs:162`, `:164` y `:296`, `UsuariosVista.cs:170`, `ApiClient.cs:430` | Invertir la condición: `if (!condicion) { ... }` |
| `return` dentro de un bucle (búsquedas) | API: `TareasController.cs:769`, `TareasBD.cs:278`. Escritorio: `ProyectoDialogo.cs:210`, `TareaConHorasDialogo.cs:88` y `:93`, `EstadisticasControl.cs:213` y `:580`, `PanelVista.cs:157`, `TableroControl.cs:210`, `TareaVista.cs:619` y `:720`, `ApiClient.cs:446`, `Program.cs:23` | `while (i < lista.Count && !encontrado)` con una variable de resultado y un solo `return` al final |

Los números de línea son de un recuento automático, así que hay que revisar cada caso al cambiarlo. El `break` de los `switch` se deja: es obligatorio.

---

## 3. Escritorio: cambios para parecerse más a clase

### 3.0 Conexión con la API como en los vídeos de 0486_02 ⭐

**Cómo se hace en clase.** Proyecto `WindowsFormsAppAPIVideo`: formulario `FormCicle` hecho con el diseñador, modelo `Models/Cicle.cs` y clase `HttpClientCicle`.

```csharp
internal class HttpClientCicle
{
    static HttpClient client = new HttpClient();

    static HttpClientCicle()                       // constructor estático
    {
        client.BaseAddress = new Uri("https://localhost:7086/");
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
    }

    /// <summary>
    /// Crida a l'API per obtenir un cicle per ID.
    /// </summary>
    public static async Task<Cicle> GetCicleAsync(string id)
    {
        Cicle cicle = null;
        string path = "api/Cicles/" + id;
        HttpResponseMessage response = await client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            var data = response.Content.ReadFromJsonAsync<Cicle>();
            cicle = data.Result;
        }
        return cicle;
    }
    // PostCicleAsync / DeleteCicleAsync devuelven el HttpStatusCode de la respuesta
    // (PostAsJsonAsync, PutAsJsonAsync, DeleteAsync).
}
```

```csharp
// En el formulario
private async void buttonPost_Click(object sender, EventArgs e)
{
    cicle = FormToCicle();
    try
    {
        HttpStatusCode statusCode = await HttpClientCicle.PostCicleAsync(cicle);
        if (statusCode == HttpStatusCode.Created)
            MessageBox.Show("Cicle creat correctament");
        else
            MessageBox.Show("Error en crear el cicle. Codi: " + statusCode.ToString());
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error inesperat: " + ex.Message);
    }
}
// En el Delete: if (statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NoContent) ... else if (statusCode == HttpStatusCode.NotFound) ...
```

Puntos clave del vídeo:

- **JSON con `System.Net.Http.Json`** (`ReadFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`), no Newtonsoft.
- **Una clase `HttpClientXxx` por recurso.** Tienen un `static HttpClient` y un constructor estático que pone `BaseAddress` y la cabecera `Accept`.
- **Métodos `public static async Task<T>`**: los de lectura devuelven el objeto (o `null`) y los de escritura devuelven el `HttpStatusCode`.
- **Manejadores `private async void`** con `try` / `catch (Exception ex)`, comprobación de `HttpStatusCode` (Created, OK, NoContent, NotFound) y aviso con `MessageBox`.
- Métodos auxiliares para pasar datos entre el formulario y el objeto: `CicleToForm(cicle)` y `FormToCicle()`.
- Comentarios `/// <summary>` en los métodos.

**Cómo lo tenemos.** Un `ApiClient` estático con un `SendAsync` genérico, Newtonsoft.Json y una `ApiException` propia que lee el `{ error, mensaje }` de la API.

**Qué cambiar para parecerse a clase:**

1. **Newtonsoft → `System.Net.Http.Json`** (paquete NuGet `System.Net.Http.Json`, compatible con .NET Framework 4.7.2). Así desaparecen `JsonConvert`, `JsonSerializerSettings` y los `[JsonProperty]`.
   - ⚠️ **Hay que tratar las fechas.** System.Text.Json envía un `DateTime` como `"2026-10-13T00:00:00"`, y la API (`DateOnly`) solo acepta `"2026-10-13"`.
   - Solución sencilla: que las clases de envío (`TareaGuardar`, `ProyectoGuardar`…) lleven las fechas como `string` con `fecha.ToString("yyyy-MM-dd")`.
   - Las fechas que llegan de la API como `"2026-10-13"` se leen bien en un `DateTime`.
2. **Partir `ApiClient` en una clase por recurso**, como `HttpClientCicle`: `HttpClientAuth`, `HttpClientUsuarios`, `HttpClientProyectos` y `HttpClientTareas`. Cada una con `GetXxxAsync`, `PostXxxAsync`, `PutXxxAsync` y `DeleteXxxAsync`, usando `GetAsync`, `PostAsJsonAsync`, `PutAsJsonAsync` y `DeleteAsync`. El `HttpClient` estático y su configuración (`BaseAddress`, `Accept`) se comparten.
3. **Se mantiene, con el comentario obligatorio**: la cabecera `Authorization: Bearer <token>`. En clase no hay login, pero nuestra API lo exige (0490).
4. **Se mantiene, como mejora**: leer el `{ error, mensaje }` de la API para mostrar el mensaje concreto. El vídeo solo muestra el código (`"Codi: " + statusCode`); lo nuestro da más información y encaja con el contrato de la API.

**Esfuerzo:** medio-alto. `ApiClient.cs` tiene 451 líneas y lo usan todas las pantallas, pero no cambia nada de lo que se ve.

### 3.1 Una ventana hecha con el diseñador de Visual Studio ⭐

| | |
| --- | --- |
| **Ahora** | No hay ningún `.Designer.cs` ni ningún `InitializeComponent()`: todas las pantallas están escritas en código. |
| **En clase** | M06 P1 01: `Form1` con los controles colocados en el diseñador y el código generado en `Form1.Designer.cs`. |
| **Propuesta** | Rehacer `SubtareaDialogo` (43 líneas: un texto y dos botones) como `SubtareaForm` con el diseñador. Después, en el `.cs`, aplicar `Theme` tras `InitializeComponent()` y cambiar un `Button` por `RoundedButton` en el `.Designer.cs`. |
| **Esfuerzo** | Bajo. |

### 3.2 `BindingList<T>` enlazada a un `ComboBox` o `ListBox` ⭐

| | |
| --- | --- |
| **Ahora** | 0 usos de `BindingList` y ningún `ComboBox` ni `ListBox`. Todas las listas son paneles propios (`ListaSuave`). |
| **En clase** | Vídeo «M06 P2 06 Listas y enlace a controles» (proyecto `WindowsFormsAppListasClases`, formulario hecho con el diseñador): `alumnos.Add(alumno)` y después `listBoxAlumnos.DataSource = alumnos; DisplayMember = "Nombre"; ValueMember = "Id";`. Para borrar, `Alumno alumno = (Alumno)listBoxAlumnos.SelectedItem; alumnos.Remove(alumno);` y luego un método `refrescarList()` que vuelve a enlazar la lista. |
| **Propuesta** | `DependenciaDialogo` (85 líneas). Ahora lista cada tarea con un botón «Añadir»; pasaría a un `ListBox` enlazado a `BindingList<Tarea>` (`DisplayMember = "Titulo"`, `ValueMember = "IdTarea"`) con un botón «Añadir» que coge `(Tarea)lista.SelectedItem`. |
| **Ojo** | Cambia un poco el aspecto respecto al Figma: lista estándar en vez de tarjetas con la píldora de estado. |

### 3.3 `DataGridView` con `DataSource`

| | |
| --- | --- |
| **Ahora** | `UsuariosVista.cs:247` y `EstadisticasControl.cs:378` usan `Rows.Add(...)`. `UsuariosVista` además dibuja el avatar y la píldora del rol con `CellPainting` (línea 297). |
| **En clase** | Vídeo «M06 P2 07 DataGridView» (proyecto `WindowsFormsAppDataGrid`, `dataGridViewPokedex`): las **columnas se crean en el diseñador** con «Editar columnas», poniendo `DataPropertyName` y `(Name)` a cada una, y `AllowUserToAddRows` / `AllowUserToDeleteRows` = False. En `Form_Load`: `AutoGenerateColumns = false;`, se rellena la lista y `dataGridViewPokedex.DataSource = pokedex;`. El objeto se recupera con `(Pokemon)dataGridViewPokedex.CurrentRow.DataBoundItem`. También enseña a leer una celda con `Rows[4].Cells[3].Value`. |
| **Propuesta** | Empezar por **`EstadisticasControl`**: es una tabla de datos sin dibujo propio, así que el cambio no afecta al aspecto. En `UsuariosVista` se puede usar `DataSource` y mantener `CellPainting` para el avatar y el rol, porque las dos cosas son compatibles. Las columnas calculadas («Activo», número de proyectos) necesitan una propiedad en la clase, rellenada antes de asignar el `DataSource`. |
| **Esfuerzo** | Medio. |

### 3.4 Clases internas a su propio archivo (solo orden)

Hay 11 clases dentro de otra: `Persona` (AsignarDialogo), `IconoAviso` (ConfirmarDialogo), `OpcionRol` (UsuarioDialogo), `Diagrama` y `Leyenda` (CronogramaControl), `FilaTarea`, `HorasPersona`, `GraficoPersonas` y `GraficoEstados` (EstadisticasControl), `TarjetaCrear` (ProyectosVista) y `FilaResponsable` (TareaVista).

En los vídeos los modelos van uno por archivo (`Alumno.cs`, `Pokemon.cs`). Es el cambio de menos prioridad: no cambia nada de lo que se ve.

---

## 4. Distinto de clase pero se deja (con el comentario del apartado 1 y la frase preparada)

| Qué | Por qué se deja | Frase para la defensa |
| --- | --- | --- |
| API en **.NET 9** (el resumen de los vídeos dice .NET 8) | `AddOpenApi()` / `MapOpenApi()`, que generan el documento que lee Scalar, existen desde .NET 9. **Pendiente de decidir** (ver abajo). | «Usamos .NET 9 porque trae el generador de OpenAPI que usa Scalar sin librerías extra.» |
| Cadena de conexión en `appsettings.json` (en clase iba escrita en `BD`) | **Es la solución que encontramos para no subir la contraseña a GitHub.** La base está en el servidor del centro (`gespro_dam01`), y la cadena lleva el usuario y la contraseña de SQL Server: va en `appsettings.Development.json`, que está en `.gitignore`. Si estuviera escrita en `BD.cs`, la contraseña acabaría en el repositorio, y para usar otro servidor habría que cambiar el código. La clase `BD` y `BD.conexion` son iguales que en clase; solo cambia de dónde se lee el texto. | «En clase la cadena iba en `BD.cs`, pero lleva la contraseña del servidor del centro y no queríamos subirla a GitHub: la pusimos en `appsettings.Development.json`, que no se sube, y así se cambia de servidor sin tocar el código.» |
| `DateOnly` (en clase, `DateTime`) | Encaja con las columnas `DATE` y el JSON sale como `YYYY-MM-DD`, que es el formato acordado. | «`DateOnly` es un `DateTime` sin hora, como el tipo `DATE` de SQL Server.» |
| JWT y `[Authorize]` | El enunciado 0490 pide roles con acciones distintas y que el móvil decida qué puede hacer cada usuario. El token es la forma estándar de que la API lo compruebe en cada petición. | «El token lleva el rol; la API lo comprueba en cada petición y así un técnico no puede hacer lo del administrador.» |
| BCrypt | Lo pide el enunciado 0490 (demanda opcional: «encriptades en Blowfish, utilitzant les classes BCrypt»). | «Es lo que pide el reto 0490: solo guardamos el hash.» |
| Respuestas 204, 401, 403 y 409 (`NoContent`, `Unauthorized`, `StatusCode(403)`, `Conflict`) | Forman parte del contrato de la API (`docs/api-endpoints.md`) y el escritorio los usa para mostrar el mensaje correcto. | «Además de los de clase, usamos los códigos HTTP estándar para que cada cliente sepa por qué ha fallado.» |
| Respuestas 204 y 404 en el cliente | El vídeo «AccesFormAApi4 Delete» ya comprueba `HttpStatusCode.OK \|\| HttpStatusCode.NoContent` y `HttpStatusCode.NotFound`. | «Como en el vídeo del Delete: OK o NoContent es que ha ido bien.» |
| Herencia (`Vista`, `Dialogo`, `override`) | Todo formulario ya hereda de `Form` (como `Form1 : Form`). Las 5 pantallas y los 5 diálogos comparten la cabecera y el control de errores. | «La cabecera y los errores se escriben una vez; cada pantalla solo sobrescribe `Cargar()`.» |
| Menú lateral propio en vez de `MenuStrip` | Es el del wireframe. Los desplegables sí son `ContextMenuStrip` (`ProyectosVista.cs:315`), de la familia de `MenuStrip` y `ToolStrip`. | «El menú lateral sigue el wireframe; para los desplegables usamos `ContextMenuStrip`.» |
| Controles redondeados con `OnPaint` | Aplican el manual de identidad (la marca es obligatoria en PROJ_01). | «Heredan de `Panel` o `Button`, tienen propiedades propias como `Radius` y se dibujan sobrescribiendo `OnPaint`.» |
| Bloques `using (...)` para `Graphics`, `Pen` y `Brush` | Liberan recursos de dibujo. La regla de clase se refiere a `SqlConnection`, y el escritorio no toca la base de datos. | «Liberan los pinceles al terminar de dibujar; la conexión a la base de datos solo la abre la API, como en clase.» |

---

## 5. Se quita (decidido: D4)

Ninguna de las dos cosas la pide un enunciado ni sale en los vídeos. Son lo más difícil de explicar del escritorio.

### 5.1 Exportar a PDF

- **Qué es:** el botón «Exportar PDF» de Estadísticas. Usa `PrintDocument` con la impresora «Microsoft Print to PDF».
- **Contexto:** PROJ_01 pide «informes sobre el rendimiento del proyecto», y eso ya lo cubren las Estadísticas y el CSV.
- **Qué se borra:**
  - En `ProyectoVista.cs`: el campo `btnPdf` (línea 28), las líneas 40, 41 y 49, la línea 99 y `BtnPdf_Click` (línea 232).
  - En `EstadisticasControl.cs`: `ExportarPdf()` (línea 491), `filaImpresa` (línea 524), `Documento_PrintPage` (línea 527) y `using System.Drawing.Printing;` (línea 5).
  - **Se conservan** `PreguntarRuta` y lo demás que usa el CSV.
- **Después:** quitar el botón del wireframe D09 y actualizar la T43.

### 5.2 Arrastrar los extremos de las barras del cronograma

- **Qué es:** arrastrar el borde de una barra del Gantt para cambiar las fechas y guardarlas en la API.
- **Contexto:** PROJ_01 pide cronogramas para ver las tareas críticas, no editarlas arrastrando. El cronograma se sigue viendo igual y un clic abre la tarea para cambiar las fechas con los `DateTimePicker`.
- **Qué se borra** en `CronogramaControl.cs`, dentro de la clase `Diagrama`:
  - Los campos de las líneas 155-157.
  - `MouseDown +=` (línea 163) y el método `Diagrama_MouseDown` (línea 469).
  - Los bloques `if (t == arrastrada)` (líneas 246 y 373).
  - `FechaEn` (línea 228) y `ExtremoEn` (línea 450).
  - `Diagrama_MouseMove` se queda solo con el cambio de cursor.
  - `Diagrama_MouseUp` se queda solo con el clic, que ya existe: `pantalla.EditarTarea(filas[fila])`. Además deja de ser `async`.
  - La línea 17 del comentario de la cabecera.
- **Después:** quitar la nota del wireframe D08.

---

## 6. Decisiones pendientes

| # | Decisión | Opciones |
| --- | --- | --- |
| D1 | Versión de .NET de la API | ✅ **Decidido: se mantiene .NET 9** con el comentario obligatorio. El paquete JWT se alinea a la 9.x. |
| D2 | Conexión del escritorio con la API | ✅ **Resuelto con los vídeos:** se mantiene `async/await` + `HttpClient`, que es lo que se enseña en 0486_02 y no necesita comentario. ✅ **D2b decidido: se adapta todo al vídeo** (apartado 3.0): `System.Net.Http.Json`, una clase `HttpClientXxx` por recurso y comprobación del `HttpStatusCode`. Se mantienen el token y los mensajes de error de la API, con su comentario. |
| D3 | Cadena de conexión | ✅ **Decidido: se queda en `appsettings.json`**, con el comentario obligatorio y una explicación: es la solución que encontramos para la **portabilidad entre equipos**. Cada compañero tiene su servidor SQL Server y así lo cambia sin tocar el código ni crear conflictos en Git, aunque en clase la cadena iba escrita en `BD.cs`. |
| D4 | Quitar el PDF (5.1) y el arrastre del cronograma (5.2) | ✅ **Decidido: se quitan los dos.** |
| D5 | Cambios 3.2 y 3.3 en pantallas con diseño del Figma | ✅ **Decidido: donde no cambia el aspecto.** Estadísticas pasa a `DataSource`; Usuarios a `DataSource` + `CellPainting` (avatar y rol se ven igual); Dependencias a un `ListBox` enlazado. |
| D6 | `foreach` (no sale en los vídeos) | ✅ **Decidido: se pasa a `for`.** También se quitan las salidas forzadas de los bucles (apartado 2.4). |

## 7. Orden de trabajo propuesto

Se trabaja en las ramas del equipo (`dev-borja` para la API y `dev-miguel` para el escritorio, según `GUIA_GIT.md`). Un cambio cada vez: compilar y probar la pantalla afectada antes de pasar al siguiente.

| # | Qué | Parte | Esfuerzo |
| --- | --- | --- | --- |
| 1 | `ExecuteScalar` → `ExecuteReader` (2.1) | API | 1 h |
| 2 | `Dictionary` → clase (2.2) y los detalles de nombres (2.3) | API + escritorio | 1 h |
| 2b | Bucles: `foreach` → `for` y sin salidas forzadas (2.4) | API | 30 min |
| 3 | Quitar el PDF y el arrastre del cronograma (5.1 y 5.2) | Escritorio | 1 h |
| 3b | Conexión con la API como en el vídeo (3.0), según D2b | Escritorio | 3–4 h |
| 4 | Ventana con el diseñador (3.1) | Escritorio | 2 h |
| 5 | `BindingList` en `DependenciaDialogo` (3.2) | Escritorio | 1 h |
| 6 | `DataGridView` con `DataSource` (3.3) | Escritorio | 2–3 h |
| 7 | Comentario obligatorio en todo lo que quede (apartado 1) | API + escritorio | 1–2 h |
| 8 | Clases internas a archivos (3.4) | Escritorio | 1 h |
| 8b | Bucles: `foreach` → `for` y sin salidas forzadas (2.4), en lo que quede del escritorio | Escritorio | 2 h |
| 9 | Actualizar `docs/api-endpoints.md`, la T08 de Notion y los wireframes D08 y D09 | Docs | 30 min |

El comentario obligatorio va al final, para no ponerlo en código que luego se borra o se reescribe.
