# Modelo de datos

Base de datos `gespro_dam01` en **Microsoft SQL Server** (SQL Server 2022 en el servidor del centro, `vps-5d4cfa08.vps.ovh.net`; en local vale 2019 o superior, también Express), gestionada con SQL Server Management Studio: 9 tablas y 2 vistas. El script es [`../database/gestion_proyectos.sql`](../database/gestion_proyectos.sql), **versión 4.0 (28/10/2026), en T-SQL**.

> Copia de la tarea T15 de Notion ("Script SQL Server (T-SQL) · versión 4.0"). Si cambia algo, se actualiza primero en Notion y luego aquí. El modelo MySQL anterior (hasta la v3.1, con `equipo` y `cliente`) queda como histórico en T06 y T07.

## Diagrama entidad-relación

```mermaid
erDiagram
    rol ||--o{ usuario : "tiene"
    proyecto ||--o{ miembros_proyecto : "tiene"
    usuario ||--o{ miembros_proyecto : "participa"
    proyecto ||--|{ tarea : "contiene"
    tarea ||--o| subtarea : "tiene"
    tarea ||--o{ tarea_dependencia : "espera a"
    tarea ||--o{ tarea_dependencia : "bloquea a"
    tarea ||--o{ tarea_asignacion : "se asigna"
    usuario ||--o{ tarea_asignacion : "recibe"
    tarea_asignacion ||--o{ registro_horas : "acumula"
```

Se lee en tres bloques:

- **Administración** (escritorio): usuarios con su rol y los técnicos que son miembros de cada proyecto.
- **Planificación**: un proyecto contiene tareas. Cada tarea puede tener **una subtarea o ninguna** y puede depender de otras tareas del mismo proyecto.
- **Ejecución** (móvil): cada tarea se asigna a uno o varios técnicos con horas estimadas, y cada técnico imputa por día las horas reales de sus tareas.

## Modelo relacional

La clave primaria va en **negrita**.

| Tabla | Columnas | Claves y restricciones |
| --- | --- | --- |
| rol | **id_rol**, codigo, nombre, descripcion | codigo UNIQUE (`ADMIN`, `TECNICO`) |
| usuario | **id_usuario**, nombre, apellidos, nombre_usuario, email, contrasena, id_rol, coste_hora, activo, fecha_alta | nombre_usuario UNIQUE · email opcional, único si se informa (índice filtrado) · FK id_rol → rol · coste_hora ≥ 0 · activo BIT (1 por defecto) |
| proyecto | **id_proyecto**, nombre, descripcion, fecha_inicio, fecha_fin, estado | estado `PLANIFICADO`/`EN_CURSO`/`FINALIZADO`/`CANCELADO` (por defecto `PLANIFICADO`) · fecha_fin NULL o ≥ fecha_inicio |
| tarea | **id_tarea**, id_proyecto, titulo, descripcion, estado, prioridad, fecha_inicio_prev, fecha_fin_prev, fecha_fin_real | FK → proyecto (CASCADE) · estado `POR_HACER`/`EN_PROGRESO`/`EN_REVISION`/`HECHO` · prioridad `BAJA`/`MEDIA`/`ALTA` · fecha_fin_prev ≥ fecha_inicio_prev |
| subtarea | **id_subtarea**, id_tarea, titulo, completada | id_tarea UNIQUE (1:1) · FK → tarea (CASCADE) · completada BIT |
| miembros_proyecto | **id_proyecto, id_usuario** | FK → proyecto, usuario (CASCADE). Que el usuario sea `TECNICO` lo comprueba la API |
| tarea_dependencia | **id_tarea, id_tarea_previa** | FK id_tarea → tarea (CASCADE) · FK id_tarea_previa → tarea (NO ACTION) · id_tarea ≠ id_tarea_previa |
| tarea_asignacion | **id_tarea, id_usuario**, horas_estimadas | FK → tarea, usuario (CASCADE) · horas_estimadas ≥ 0 |
| registro_horas | **id_registro**, id_tarea, id_usuario, fecha, horas, comentario | FK compuesta (id_tarea, id_usuario) → tarea_asignacion (NO ACTION) · 0 < horas ≤ 24 |

### Vistas

- `v_tareas_bloqueadas`: tareas con alguna previa que no está en `HECHO`, con el número de previas pendientes. La API la usa para impedir que una tarea bloqueada pase a `EN_PROGRESO`.
- `v_resumen_proyecto`: por proyecto, tareas totales y hechas, horas estimadas y reales, **presupuesto** (horas estimadas × coste_hora) y **coste real** (horas imputadas × coste_hora).

## Decisiones de diseño

| Tema | Decisión | Por qué |
| --- | --- | --- |
| Motor | SQL Server con SSMS (cambio del 28/10/2026; antes MySQL) | El profesor trabaja con SQL Server y el temario usa ADO.NET con `SqlConnection`. Los enunciados no exigen un motor concreto. |
| Alojamiento | Base `gespro_dam01` en el servidor del centro (desde el 18/11/2026; antes cada uno en su SQL Server local) | Los tres trabajamos contra los mismos datos. En ese servidor solo tenemos nuestra base, así que el script borra y crea nuestras tablas y vistas, no la base. |
| Roles | Tabla `rol` con `codigo` `ADMIN` y `TECNICO` | Solo hay dos roles. ADMIN: escritorio (lo gestiona todo) y móvil en solo lectura. TECNICO: solo móvil. |
| Login | Por `nombre_usuario` + contraseña; email opcional | No hay registro ni "olvidé mi contraseña": el ADMIN crea los usuarios y restablece las contraseñas desde el escritorio. |
| Miembros | `miembros_proyecto` (N:M, solo técnicos) | Un técnico solo ve los proyectos de los que es miembro y puede estar en varios. Cualquier ADMIN gestiona cualquier proyecto. |
| Estados de tarea | `POR_HACER`, `EN_PROGRESO`, `EN_REVISION`, `HECHO` | Son los estados de T05 y los colores del manual de identidad. |
| Tarea bloqueada | Se calcula, no se guarda | Está bloqueada si alguna previa no está en `HECHO`; así nunca queda desincronizada. |
| Subtareas | Tabla `subtarea` 1:1 con `tarea` | Es el extra del enunciado 0486: una subtarea o ninguna por tarea. |
| Contraseñas | Columna `contrasena` con hash BCrypt | Lo pide el reto 0490. Nunca se guarda en claro ni se devuelve. |
| Borrar usuarios | Se desactivan (`activo = 0`) | Sus horas sirven para facturar y no deben perderse. |
| Horas | FK compuesta a `tarea_asignacion`, NO ACTION | Solo imputa quien tiene la tarea asignada y las horas no se borran en cascada. Un proyecto con horas no se borra: pasa a `CANCELADO`. |
| Facturación | `usuario.coste_hora` y `v_resumen_proyecto` | No hay precio por proyecto ni tabla de clientes. |

### Diferencias de SQL Server que afectan al código

- ENUM sustituidos por `NVARCHAR` + `CHECK`, y `BIT` en lugar de `BOOLEAN`.
- Email único con índice filtrado (`WHERE email IS NOT NULL`), porque un `UNIQUE` normal solo admite un `NULL`.
- `tarea_dependencia.id_tarea_previa` es NO ACTION (SQL Server no permite dos cascadas desde la misma tabla), así que la API borra antes esas dependencias al borrar una tarea o un proyecto.
- `COUNT(*)` en las vistas devuelve `INT`.

## Datos de prueba

| Usuario | Contraseña | Rol | Proyectos |
| --- | --- | --- | --- |
| `admin` | `Admin1234!` | ADMIN | Todos |
| `marta` | `Admin1234!` | ADMIN | Todos |
| `laura` | `Usuario1234!` | TECNICO | Portal de cursos |
| `pau` | `Usuario1234!` | TECNICO | Portal de cursos |
| `nerea` | `Usuario1234!` | TECNICO | Portal de cursos y Rediseño de la marca |

Con estos datos, las tareas 3 y 4 salen como bloqueadas (dependen de la 2, que está `EN_PROGRESO`).
