# Base de datos · Microsoft SQL Server

Script: [`gestion_proyectos.sql`](gestion_proyectos.sql) (T-SQL, versión 4.0). Crea 9 tablas, 2 vistas y datos de prueba en la base `gespro_dam01`.

La base está en el **servidor SQL Server del centro**:

| Dato | Valor |
| --- | --- |
| Servidor | `51.83.192.177` (`vps-5d4cfa08.vps.ovh.net`, SQL Server 2022 en Linux) |
| Autenticación | Autenticación de SQL Server |
| Usuario | `gespro_dam01` |
| Base de datos | `gespro_dam01` |
| Contraseña | Está en la cadena de conexión de `api/Proyectada/Proyectada.Api/appsettings.json` (decisión del equipo del 26/11/2026) |

Cada equipo tiene su propia base en ese servidor: la nuestra es `gespro_dam01` y las demás son de otros alumnos, así que no se tocan. Nuestro usuario solo puede crear y borrar objetos dentro de nuestra base, no crear ni borrar bases.

## Crear las tablas

**SQL Server Management Studio**: conecta al servidor del centro con *Autenticación de SQL Server* (usuario y contraseña del equipo), abre `gestion_proyectos.sql` y ejecútalo entero (F5).

**Terminal**:

```bash
sqlcmd -S vps-5d4cfa08.vps.ovh.net -U gespro_dam01 -P <contraseña> -d gespro_dam01 -I -f 65001 -i database/gestion_proyectos.sql
```

`-I` activa `QUOTED_IDENTIFIER` y `-f 65001` lee el archivo en UTF-8 (tildes y €).

Cuidado: el script borra y vuelve a crear nuestras 9 tablas y 2 vistas, así que se pierden los datos que hubiera. No borra la base ni toca nada más. En un SQL Server local, si la base `gespro_dam01` no existe, la crea.

## Comprobar que está bien

```sql
USE gespro_dam01;
SELECT name, type_desc FROM sys.objects WHERE type IN ('U','V') ORDER BY type, name;  -- 9 tablas y 2 vistas
SELECT * FROM v_tareas_bloqueadas;  -- salen las tareas 3 y 4
SELECT * FROM v_resumen_proyecto;   -- el proyecto 1 suma 14,5 h y 350,50 €
```

## Tablas

| Tabla | Para qué |
| --- | --- |
| `rol` | Roles `ADMIN` y `TECNICO` |
| `usuario` | Personas, rol, nombre de usuario, hash BCrypt de la contraseña y coste por hora |
| `proyecto` | Proyectos con fechas y estado |
| `miembros_proyecto` | Técnicos de cada proyecto |
| `tarea` | Tareas con estado y prioridad |
| `subtarea` | Una subtarea o ninguna por tarea |
| `tarea_dependencia` | Qué tarea tiene que acabar antes de otra |
| `tarea_asignacion` | Quién hace cada tarea y horas estimadas |
| `registro_horas` | Horas reales por persona, tarea y día |

Vistas: `v_tareas_bloqueadas` (tareas con dependencias sin acabar) y `v_resumen_proyecto` (horas, presupuesto y coste real).

El diagrama y las decisiones de diseño están en [`../docs/modelo-datos.md`](../docs/modelo-datos.md).
