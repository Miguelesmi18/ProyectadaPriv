# App móvil · Kotlin (Android)

App para el rol **TECNICO** (el ADMIN solo consulta): inicio de sesión, tareas y proyectos, cambio de estado, registro de horas y resumen con gráficos de las tareas finalizadas. Sigue el wireframe v3 del Figma (pantallas M01–M12 y M04b).

Se abre con el Android Studio 2026.1.2 (AGP 9.3.3, `compileSdk` 37, `targetSdk` 36, `minSdk` 30).

`targetSdk` es 36 y no 37 a propósito: con 37, Android 17 bloquea las conexiones de la app a la red local (por ejemplo `10.0.2.2`, la API vista desde el emulador) si no se pide en tiempo de ejecución el permiso `ACCESS_LOCAL_NETWORK`. La conexión no da error, simplemente caduca a los 10 segundos.

## Pantallas

| Wireframe | Activity | Layout | Qué hace |
| --- | --- | --- | --- |
| M01 | `MainActivity` | `activity_main` | Si hay sesión guardada y el token sigue valiendo, va a la pantalla principal; si no, al login |
| M02 | `LoginActivity` | `activity_login` | Login con `cliente = MOVIL` y selector de idioma |
| M03 / M12 | `TareasActivity` | `activity_tareas` | Técnico: sus tareas y las horas de hoy y de la semana. ADMIN: todas las tareas (solo lectura). Filtros por estado |
| M04 / M04b | `DetalleTareaActivity` | `activity_detalle_tarea` | Cambiar el estado, marcar la subtarea, horas estimadas frente a reales, «Depende de» y aviso de tarea bloqueada |
| M05 | `RegistrarHorasActivity` | `activity_registrar_horas` | Imputar horas (vuelve al detalle con `RESULT_OK`) |
| M06 / M10 | `ProyectosActivity` | `activity_proyectos` | Proyectos con su progreso. El ADMIN ve todos y las tareas bloqueadas |
| M07 | `TableroActivity` | `activity_tablero` | Tablero del proyecto por columnas de estado (y la de bloqueadas), con horas y, para el ADMIN, presupuesto y coste |
| M08 | `ResumenActivity` | `activity_resumen` | Gráficos de barras: horas de los últimos 7 días (o tareas por estado para el ADMIN) y tareas finalizadas con horas reales frente a estimadas |
| M09 | `PerfilActivity` | `activity_perfil` | Datos del usuario, idioma, datos locales y cerrar sesión |

Barra de abajo: técnico «Tareas · Proyectos · Resumen · Perfil»; ADMIN «Proyectos · Tareas · Resumen · Perfil».

## Estructura

```
com.example.proyectadamobileapp
├── activities/   una activity por pantalla
├── adapters/     TareasAdapter, ProyectosAdapter, DependenciasAdapter, HechasAdapter (RecyclerView)
├── api/          una interfaz Api… y un object Retrofit…Client por llamada (13 llamadas)
├── datamodel/    data class del JSON de la API con @SerializedName
├── SharedData    URL de la API y constantes (roles y estados)
├── GestorSesion  sesión guardada en la carpeta files (sesion.txt)
├── Navegacion    barra de navegación según el rol
├── Formato       horas, fechas, textos y colores de los estados
├── Fechas        cálculo de fechas (java.time)
├── Graficos      barras con layout_weight
├── Idiomas       cambio de idioma dentro de la app
└── Avisos        Toast y errores de la API según el código HTTP
```

## Requisitos del enunciado (0489)

- Varias activities y listas con `RecyclerView`.
- Imágenes propias en `res/drawable` (logo y fondos).
- Tres idiomas: `res/values` (castellano), `res/values-ca` (català) y `res/values-en` (English). Por defecto, el idioma del dispositivo, y se puede cambiar en el login y en el perfil.
- Datos locales en la carpeta `files` de la app: la sesión (`sesion.txt`).
- Gráficos hechos con vistas (`LinearLayout` y `layout_weight`), sin librerías.
- El ADMIN solo consulta: los botones de cambio están desactivados y la API responde 403 a cualquier escritura con un token `MOVIL`.

## Conexión con la API

- URL en `SharedData.PROJECT_ROOT`: `http://10.0.2.2:5080/api/` (la API del ordenador vista desde el emulador). Para un móvil real, se pone la IP del ordenador.
- La API va por `http` en desarrollo, así que el manifest lleva `usesCleartextTraffic="true"`.
- El token JWT se envía en la cabecera `Authorization: Bearer …`. Si caduca (8 h), la app vuelve al login.
- Cada pantalla hace sus llamadas a la API **una detrás de otra**, nunca dos a la vez: la API usa una sola conexión a la base de datos (`BD.conexion`, como en clase). Además, la API serializa el uso de esa conexión con un cerrojo (`BD.Abrir()` / `BD.Cerrar()`), para aguantar a varios clientes a la vez.

## Probar en el emulador

1. Arrancar la API (`dotnet run` en `api/Proyectada/Proyectada.Api`, puerto 5080).
2. El emulador necesita el hipervisor de Windows encendido. Si VirtualBox está instalado, con el hipervisor encendido VirtualBox va lento (sale la tortuga).
3. Ejecutar la app desde Android Studio. Usuarios de prueba: `laura` / `Usuario1234!` (técnico) y `admin` / `Admin1234!` (ADMIN).
- Endpoints que usa: `POST /auth/login`, `GET /auth/me`, `GET /usuarios/{id}/tareas`, `GET /usuarios/{id}/horas`, `GET /tareas`, `GET /tareas/{id}`, `GET /tareas/{id}/asignaciones`, `PATCH /tareas/{id}/estado`, `PUT /tareas/{id}/subtarea`, `POST /registros-horas`, `GET /proyectos`, `GET /proyectos/{id}/tareas` y `GET /proyectos/{id}/resumen`. Detalle en [`../docs/api-endpoints.md`](../docs/api-endpoints.md).

## Lo que no sale en los vídeos

Está marcado en el código con el comentario `// Esta parte es de información externa que no sale en los vídeos` y, debajo, `// Por qué: ...` con el motivo (lista completa en [`../docs/REGLAS_CODIGO.md`](../docs/REGLAS_CODIGO.md)):

- En Retrofit: `@Body` (JSON en el cuerpo), `@Path`, `@Header` (el token), `@PATCH` y `@PUT`. La API pide estos formatos.
- `response.code()`, para distinguir los errores de la API (401, 403, 409…).
- El cambio de idioma dentro de la app (`AppCompatDelegate.setApplicationLocales`).
- `java.time.LocalDate` para las fechas y `DatePickerDialog` para elegir la fecha de las horas.
- Cambiar el `layout_weight` desde el código (barras de los gráficos) y el icono de los botones de la barra de navegación.
- `usesCleartextTraffic` en el manifest.
- `android:fitsSystemWindows="true"` en la raíz de cada layout (menos el de M01). Desde Android 15, con `targetSdk` 35 o más, las pantallas se dibujan por debajo de la barra de estado y de la de gestos; así el título y la barra de navegación no quedan tapados.

## Pruebas en el emulador (19/11/2026)

Medium Phone, Android 17, contra la base `gespro_dam01` del servidor del centro.

| Pantalla | Técnico (`laura`) | ADMIN (`admin`) |
| --- | --- | --- |
| M01 · Inicio | Con sesión guardada entra directo a M03 | — |
| M02 · Login | OK, también en catalán e inglés | OK, entra a M10 |
| M03 / M12 · Tareas | Lista, los seis filtros y cabecera «Hoy llevas / Semana» | Todas las tareas y cabecera de abiertas, bloqueadas y hechas |
| M04 · Detalle | Cambio de estado (`EN_PROGRESO → EN_REVISION → EN_PROGRESO`), marcar y desmarcar la subtarea, «Depende de» | Solo lectura: chips y casilla desactivados |
| M04b · Bloqueada | Aviso rojo con la tarea previa; solo se puede dejar en «Por hacer» | — |
| M05 · Registrar horas | Guardar 0,5 h actualiza el detalle, M03 y M08 | — (no aparece el botón) |
| M06 / M10 · Proyectos | Progreso y miembros | Todos los proyectos, en curso y bloqueadas |
| M07 · Tablero | Columnas por estado y bloqueadas, con horas del proyecto | — |
| M08 · Resumen | Semana, Mes y Total; barras de 7 días y tareas finalizadas | Tareas por estado y finalizadas |
| M09 · Perfil | Idioma, datos locales y cerrar sesión | Igual |

Las escrituras de prueba se deshicieron después: la tarea 2 volvió a `EN_PROGRESO` con la subtarea sin marcar, y el registro de 0,5 h se borró con `DELETE /api/registros-horas/{id}`.

Retoques tras las pruebas: hueco para las barras del sistema, textos en singular («1 proyecto», «Espera a 1 tarea»), chips de estado de M04 con el color de cada estado y, en M04b, la línea «Cuando esté en Hecho, se desbloquea esta tarea», como en el wireframe.

Diferencias con el wireframe que se mantienen a propósito:

- M05 es una pantalla y no una hoja inferior (*bottom sheet*), porque en clase se navega entre activities.
- M07 usa chips en vez de pestañas con columnas que se deslizan, y no se puede arrastrar (fuera del alcance).
- M09 no tiene notificaciones ni modo oscuro, y M10 no tiene el filtro de proyecto: quedan fuera del alcance acordado para el móvil.
- Al pulsar «Atrás» en una pantalla de la barra de abajo, la app se cierra, porque cada pestaña cierra la anterior para no apilar pantallas.
