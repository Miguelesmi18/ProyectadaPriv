# Endpoints de la API

La API REST tiene **41 endpoints** en 6 controladores, todos bajo `/api`. Aparte hay `GET /health`, que no pide token y sirve para comprobar que la API está encendida. Está hecha con ASP.NET Core Web API y ADO.NET (`Microsoft.Data.SqlClient`) contra SQL Server, y se prueba con Scalar (`/scalar/v1`) y con `Proyectada.Api.http`.

> Copia de la tarea T08 de Notion (código en T16–T21 y pruebas en T46). Si cambia algo, se actualiza primero en Notion y luego aquí.

## Convenciones

- **URL base**: `http://localhost:5080/api/`. Desde el emulador Android, `http://10.0.2.2:5080/api/`.
- **Formato**: JSON en camelCase (`idUsuario`, `fechaInicio`), que es lo que genera ASP.NET Core por defecto.
- **Fechas**: `YYYY-MM-DD`. Estados y prioridades en mayúsculas, igual que en la base de datos (`EN_PROGRESO`, `ALTA`).
- **Autenticación**: `POST /api/auth/login` devuelve un **JWT** válido durante 8 h. El resto de endpoints lo pide en la cabecera `Authorization: Bearer <token>`. El token guarda el id, el nombre de usuario, el rol y el **cliente** (`ESCRITORIO` o `MOVIL`).
- **Roles**:
  - `ADMIN`: lo gestiona todo desde el escritorio. En el móvil solo consulta: cualquier escritura con un token `MOVIL` devuelve 403.
  - `TECNICO`: solo móvil. Si intenta entrar en el escritorio, el login devuelve 403.
- **Permisos** (columna Permiso):
  - **Admin**: rol ADMIN con token `ESCRITORIO`.
  - **Admin (lectura)**: rol ADMIN con cualquier cliente.
  - **Miembro**: el ADMIN o un técnico que sea miembro del proyecto.
  - **Propio**: el técnico solo accede a sus datos; el ADMIN, a los de todos.
- **Errores**: `{ "error": "CODIGO", "mensaje": "texto legible" }`.

  | Código HTTP | Cuándo | Valores de `error` |
  | --- | --- | --- |
  | 400 | Datos inválidos o error de base de datos | `DATOS_INVALIDOS`, `ERROR_BBDD` |
  | 401 | Sin sesión o login incorrecto | `LOGIN_INCORRECTO`, `SIN_SESION` |
  | 403 | Sin permiso | `SIN_PERMISO` |
  | 404 | No existe | `NO_ENCONTRADO` |
  | 409 | Conflicto | Ver cada endpoint |

- **Respuestas**: `POST` devuelve 201 con el objeto creado, `PUT` y `PATCH` devuelven 200 con el objeto actualizado y `DELETE` devuelve 204 sin cuerpo. La contraseña nunca se devuelve.

## Endpoints

### Autenticación (2)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Recibe `{usuario, password, cliente}`. `cliente` es `ESCRITORIO` o `MOVIL`; si no llega, `MOVIL`. Comprueba el hash con BCrypt y devuelve `{idUsuario, usuario, nombre, apellidos, email, rol, token, expira}`. 401 si falla o el usuario está inactivo; 403 si un TECNICO entra con `ESCRITORIO` | Público |
| GET | `/api/auth/me` | Usuario de la sesión a partir del token, con su `cliente` | Con sesión |

### Roles (1)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| GET | `/api/roles` | Lista `{idRol, codigo, nombre}` para el desplegable del alta de usuarios | Admin (lectura) |

### Usuarios (8)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| GET | `/api/usuarios` | Lista usuarios. Filtros `?activo=true` y `?rol=TECNICO` | Admin (lectura) |
| GET | `/api/usuarios/{id}` | Detalle de un usuario | Propio |
| POST | `/api/usuarios` | Alta: `{usuario, nombre, apellidos, email?, password, rol, costeHora}`. La contraseña necesita 8 caracteres o más, con mayúscula, minúscula, número y símbolo, y se guarda como hash BCrypt. 409 `USUARIO_REPETIDO` / `EMAIL_REPETIDO` | Admin |
| PUT | `/api/usuarios/{id}` | Edita datos, rol y `activo` (`true` reactiva al usuario). 409 `TECNICO_CON_PROYECTOS` si se pasa a ADMIN un técnico con proyectos; 409 `PROPIO_USUARIO` si el ADMIN se quita su propio rol o se desactiva | Admin |
| DELETE | `/api/usuarios/{id}` | Desactiva (`activo = 0`) sin borrar, para conservar sus horas. 409 `PROPIO_USUARIO` si el ADMIN se desactiva a sí mismo | Admin |
| POST | `/api/usuarios/{id}/restablecer-password` | Genera una contraseña temporal de 12 caracteres y la devuelve: `{passwordTemporal}` | Admin |
| GET | `/api/usuarios/{id}/tareas` | Tareas asignadas al usuario. Filtro `?estado=` | Propio |
| GET | `/api/usuarios/{id}/horas` | Horas imputadas. Filtros `?desde=&hasta=` | Propio |

### Proyectos (10)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| GET | `/api/proyectos` | Lista proyectos con `totalTareas`, `tareasHechas`, `progreso` y miembros. Filtro `?estado=`. Un técnico solo ve aquellos de los que es miembro | Con sesión |
| GET | `/api/proyectos/{id}` | Detalle del proyecto | Miembro |
| POST | `/api/proyectos` | Crea: `{nombre, descripcion, fechaInicio, fechaFin?, estado?, miembros: [idUsuario]}`. Solo admite técnicos activos como miembros. 400 si `fechaFin` < `fechaInicio` | Admin |
| PUT | `/api/proyectos/{id}` | Edita, incluido el estado (`PLANIFICADO`, `EN_CURSO`, `FINALIZADO` o `CANCELADO`). Si llega `miembros`, sustituye la lista entera. 409 `MIEMBRO_CON_TAREAS` si se quita a un miembro que tiene tareas | Admin |
| DELETE | `/api/proyectos/{id}` | Si el proyecto tiene horas imputadas **no se borra**: pasa a `CANCELADO` y devuelve 200 con el proyecto. Si no tiene horas, lo borra con sus tareas y miembros (204) | Admin |
| GET | `/api/proyectos/{id}/tareas` | Tareas del proyecto con `bloqueada: true/false` | Miembro |
| GET | `/api/proyectos/{id}/miembros` | Técnicos miembros del proyecto | Miembro |
| POST | `/api/proyectos/{id}/miembros` | Añade un miembro: `{idUsuario}`. Tiene que ser un técnico activo. 409 `YA_ES_MIEMBRO` | Admin |
| DELETE | `/api/proyectos/{id}/miembros/{idUsuario}` | Quita un miembro. 409 `MIEMBRO_CON_TAREAS` | Admin |
| GET | `/api/proyectos/{id}/resumen` | Tareas por estado (`tareasPorEstado: {porHacer, enProgreso, enRevision, hecho}`), tareas bloqueadas, horas estimadas frente a reales y desglose por persona y por tarea. `presupuesto`, `costeReal` y `costeHora` solo los ve el ADMIN (para el técnico van a `null`) | Miembro |

### Tareas (17)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| GET | `/api/tareas` | Lista todas las tareas. Filtros `?estado=` e `?idProyecto=` | Admin (lectura) |
| GET | `/api/tareas/{id}` | Detalle con responsables, dependencias, subtarea, horas estimadas y reales y `bloqueada` | Miembro |
| POST | `/api/tareas` | Crea: `{idProyecto, titulo, descripcion, prioridad?, fechaInicioPrev, fechaFinPrev}`. Si no llega `prioridad`, es `MEDIA` | Admin |
| PUT | `/api/tareas/{id}` | Edita los datos, incluida `fechaFinReal` | Admin |
| PATCH | `/api/tareas/{id}/estado` | Cambia el estado: `{estado}`. 409 `TAREA_BLOQUEADA` si está bloqueada y pasa a `EN_PROGRESO` | Admin o técnico asignado |
| DELETE | `/api/tareas/{id}` | Borra la tarea con su subtarea, asignaciones y dependencias. 409 `TAREA_CON_HORAS` si tiene horas imputadas | Admin |
| GET | `/api/tareas/{id}/subtarea` | La subtarea de la tarea; 404 si no tiene | Miembro |
| POST | `/api/tareas/{id}/subtarea` | Crea la subtarea: `{titulo}`. 409 `YA_TIENE_SUBTAREA` (solo puede haber una) | Admin |
| PUT | `/api/tareas/{id}/subtarea` | Edita `{titulo?, completada?}`. El técnico asignado solo puede marcar `completada` | Admin o técnico asignado |
| DELETE | `/api/tareas/{id}/subtarea` | Borra la subtarea | Admin |
| GET | `/api/tareas/{id}/asignaciones` | Técnicos asignados, con horas estimadas y reales | Miembro |
| PUT | `/api/tareas/{id}/asignaciones/{idUsuario}` | Asigna o cambia horas estimadas: `{horasEstimadas}` (entre 0 y 9999). Solo para técnicos activos miembros del proyecto | Admin |
| DELETE | `/api/tareas/{id}/asignaciones/{idUsuario}` | Quita la asignación. 409 `ASIGNACION_CON_HORAS` si ya ha imputado horas | Admin |
| GET | `/api/tareas/{id}/dependencias` | Tareas previas con su estado | Miembro |
| POST | `/api/tareas/{id}/dependencias` | Añade una previa: `{idTareaPrevia}`. 400 si es la misma tarea o es de otro proyecto; 409 `DEPENDENCIA_REPETIDA` o `CICLO_DEPENDENCIAS` | Admin |
| DELETE | `/api/tareas/{id}/dependencias/{idTareaPrevia}` | Quita la dependencia | Admin |
| GET | `/api/tareas/{id}/horas` | Horas imputadas a la tarea, por persona y día | Miembro |

### Registro de horas (3)

| Método | Ruta | Qué hace | Permiso |
| --- | --- | --- | --- |
| POST | `/api/registros-horas` | Imputa horas: `{idTarea, fecha, horas, comentario}`. El usuario sale del token y tiene que estar asignado a la tarea. 400 si horas ≤ 0, > 24, con más de 2 decimales o con fecha futura | TECNICO asignado |
| PUT | `/api/registros-horas/{id}` | Corrige un registro propio: `{fecha, horas, comentario}` | TECNICO (propio) |
| DELETE | `/api/registros-horas/{id}` | Borra un registro propio | TECNICO (propio) |

## Ejemplos

### Login

```json
POST /api/auth/login
{ "usuario": "laura", "password": "Usuario1234!", "cliente": "MOVIL" }

200 OK
{ "idUsuario": 2, "usuario": "laura", "nombre": "Laura", "apellidos": "Martín", "email": "laura@proyectada.com",
  "rol": "TECNICO", "token": "eyJhbGciOi...", "expira": "2026-11-12T20:00:00Z" }
```

### Tarea en la lista del móvil

```json
{ "idTarea": 3, "idProyecto": 1, "nombreProyecto": "Portal de cursos", "titulo": "Pantalla de login en escritorio",
  "descripcion": null, "estado": "POR_HACER", "prioridad": "ALTA",
  "fechaInicioPrev": "2026-10-13", "fechaFinPrev": "2026-10-20", "fechaFinReal": null,
  "bloqueada": true, "horasEstimadas": 12, "horasReales": 0,
  "responsables": [ { "idUsuario": 3, "usuario": "pau", "nombre": "Pau", "apellidos": "Serra", "horasEstimadas": 8 },
                    { "idUsuario": 4, "usuario": "nerea", "nombre": "Nerea", "apellidos": "Gómez", "horasEstimadas": 4 } ],
  "dependencias": [ { "idTareaPrevia": 2, "titulo": "Implementar API de usuarios", "estado": "EN_PROGRESO" } ],
  "subtarea": null }
```
