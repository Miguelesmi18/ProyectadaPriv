# Proyectada · Web de estudio

Web local para preparar la presentación pública, la técnica y la mesa de preguntas. Tiene tests, un simulacro de mesa con reloj, tarjetas, el código del repositorio con explicaciones, los endpoints, el modelo de datos, el guion con cronómetro y el progreso de cada uno.

No hace falta instalar nada: el servidor es un script de PowerShell (`HttpListener`, que viene con Windows) y la web es HTML, CSS y JavaScript sin librerías.

## Cómo arrancarla

1. Doble clic en `estudio/iniciar.bat`.
2. Se abre el navegador en `http://localhost:5590/`. Si ese puerto está ocupado, usa el siguiente libre hasta el 5599; la ventana negra dice cuál.
3. Para cerrarla, cierra la ventana negra o pulsa `Ctrl+C` en ella.

Desde una terminal:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File estudio\servidor.ps1
# Sin abrir el navegador:
$env:PROYECTADA_SIN_NAVEGADOR = '1'; powershell -NoProfile -ExecutionPolicy Bypass -File estudio\servidor.ps1
```

Si se abre `index.html` con doble clic (sin servidor), los tests y las tarjetas funcionan, pero el código, los endpoints, el modelo y los cambios no, porque se leen del repositorio. La web lo avisa.

### Qué lee el servidor

Solo lectura y solo dentro del repositorio: `api/`, `desktop/`, `mobile/`, `database/`, `docs/` y algunos archivos de la raíz. Nunca enseña `appsettings.Development.json`, `local.properties`, `secrets.json` ni las carpetas de compilación (`bin`, `obj`, `build`…).

| Ruta | Qué devuelve |
| --- | --- |
| `/api/estado` | Si el servidor está vivo |
| `/api/archivos` | Lista de archivos que se pueden ver |
| `/api/archivo?ruta=` | El texto de un archivo |
| `/api/buscar?q=` | Líneas que contienen un texto (máximo 400) |
| `/api/cambios` | Los últimos 25 commits con sus archivos |

## Pantallas

| Pantalla | Para qué |
| --- | --- |
| Inicio | Cuenta atrás a la entrega, progreso por ámbito y fallos para repasar |
| Test | Por ámbito, nivel y tipo. Teclas `1`–`4` para responder y `Enter` para seguir. Cada respuesta explica por qué y enlaza al código |
| Simulacro de mesa | Pregunta abierta con reloj, respuesta modelo, puntos clave, repreguntas y nota Bien / Regular / Mal. Puede leer la pregunta en voz alta |
| Tarjetas | Glosario, abiertas o test. Clic o espacio para girar y flechas para pasar |
| Banco de preguntas | Todas las preguntas con filtros y buscador |
| Código | Árbol del repositorio, visor con números de línea (clic para marcar) y buscador en todo el código |
| Endpoints | Se lee `docs/api-endpoints.md` en directo y tiene el juego «adivina el endpoint» |
| Modelo de datos | Se lee `docs/modelo-datos.md` y enseña el `CREATE TABLE` de cada tabla del script |
| Guion | Presentación pública y técnica con cronómetro de ensayo y la lista para la demo |
| Frases y puntos débiles | Cómo defender lo que no es como en clase y las preguntas con truco |
| Mi progreso | Estadísticas, exportar, importar y reiniciar |
| Cambios y revisión | Últimos commits, qué preguntas tocan y **Comprobar referencias** |

`Ctrl+K` abre el buscador de pantallas, preguntas, términos y archivos. El botón de la luna cambia entre tema claro y oscuro, y el del altavoz activa el sonido (empieza apagado). En el móvil hay una barra inferior con Inicio, Test, Mesa, Tarjetas y Más.

### Experiencia, niveles y racha

Para que estudiar enganche, cada cosa suma experiencia (XP), que se ve en la cápsula de arriba del menú:

| Acción | XP |
| --- | --- |
| Acertar una pregunta de test | 10 (15 si vas en combo de 3 o más seguidas) |
| Fallar una pregunta de test | 2 (también se aprende) |
| Terminar un test de 5 o más preguntas | 20 (50 si es perfecto) |
| Pregunta de la mesa | 15 bien · 8 regular · 3 mal |
| Marcar una tarjeta como sabida (la primera vez) | 3 |
| Acertar en «adivina el endpoint» | 5 |

Para pasar del nivel *n* al siguiente hacen falta 100 · *n* XP. Los rangos van de *Becario* a *Leyenda de DAM*. La llama cuenta los días seguidos con algo estudiado. La «misión de hoy» del inicio propone las falladas o, si no hay, el ámbito más flojo.

El progreso se guarda en el navegador (`localStorage`). Cada uno tiene el suyo; para pasarlo a otro ordenador se usa **Exportar** e **Importar** en «Mi progreso».

## Cómo añadir o actualizar preguntas

Todo está en `estudio/js/datos/`. Son archivos JavaScript con listas, así que se editan con cualquier editor. Después basta con recargar la página.

> **No cambies el `id`** de una pregunta que ya existe: el progreso se guarda con él. Para una pregunta nueva, usa un id nuevo (por ejemplo, `api-31`).

### Pregunta tipo test (`preguntas.js`)

```js
{ id: 'api-31', area: 'api', nivel: 2,
  p: '¿Qué devuelve la API si la tarea está bloqueada?',
  o: ['409 TAREA_BLOQUEADA', '400 DATOS_INVALIDOS', '403 SIN_PERMISO', '404 NO_ENCONTRADO'],
  e: 'Explicación que sale al responder (admite <code>código</code>).',
  r: [{ a: 'api/Proyectada/Proyectada.Api/Controllers/TareasController.cs', b: 'TAREA_BLOQUEADA' }] },
```

- `area`: uno de los ids de `areas.js` (`general`, `bd`, `api`, `seguridad`, `escritorio`, `movil`, `clase`, `equipo`, `diseno`).
- `nivel`: 1 básica, 2 media, 3 difícil.
- `o`: la **primera** opción es la correcta (en pantalla se barajan). Si se prefiere otra, se pone `c: 2` (índice desde 0).
- `r`: referencias al código. `a` es la ruta desde la raíz del repositorio y `b` un texto que está tal cual en ese archivo. El enlace abre el archivo en esa línea.

### Pregunta con código (`preguntas-codigo.js`)

Igual que la anterior, pero con `frag` en vez de copiar el código. El fragmento se lee del archivo al abrir la pregunta, así que siempre se ve la versión actual.

```js
frag: { a: 'api/Proyectada/Proyectada.Api/Models/BD.cs', desde: 'public static object LeerValor' }
```

- Solo `desde`: se enseña el bloque `{ … }` completo que empieza en esa línea.
- `desde` + `hasta`: desde la línea con `desde` hasta la primera con `hasta`.
- `desde` + `lineas`: ese número de líneas.

### Pregunta abierta (`abiertas.js`)

```js
{ id: 'ab-api-09', area: 'api', nivel: 2, trampa: false,
  p: 'La pregunta tal como la haría un profesor',
  resp: '<p>Respuesta modelo en HTML sencillo.</p>',
  claves: ['Punto que no se puede olvidar', 'Otro punto'],
  rep: ['Repregunta que puede venir después'],
  r: [{ a: 'ruta/del/archivo', b: 'texto que se busca' }] },
```

`trampa: true` la marca como pregunta con truco: sale en «Frases y puntos débiles» y se puede filtrar en la mesa.

### Otros datos

| Archivo | Contenido |
| --- | --- |
| `areas.js` | Los ámbitos (nombre, color, icono). Uno nuevo aparece solo en todas las pantallas |
| `glosario.js` | Términos `{ t, area, d }` |
| `guion.js` | `GUION` (pasos con minuto, duración, quién, puntos y frase), `DEFENSA` y `PUNTOS_DEBILES`. **Las duraciones y el reparto son una propuesta** |
| `archivos.js` | Explicación de los archivos importantes (`d`, `puntos`, `v`), que sale encima del código |

## Cuando cambia el código

1. Abre **Cambios y revisión** y pulsa **Comprobar referencias**. Busca cada `b` de `r` y cada `desde` / `hasta` de `frag` en el código actual.
2. Si alguna sale rota, abre la pregunta (enlace «ver pregunta»), mira el archivo y actualiza el texto en `js/datos/`. Si la respuesta ha cambiado, cambia también `o` o `e`.
3. La lista de commits dice qué preguntas citan cada archivo cambiado, para revisarlas aunque la referencia siga existiendo.

Los endpoints y el modelo de datos no hay que tocarlos: se leen de `docs/` cada vez. Si los títulos de `docs/api-endpoints.md` no cuadran con el número de filas, la pantalla «Endpoints» lo avisa.

## Archivos

```
estudio/
├── iniciar.bat           arranque con doble clic
├── servidor.ps1          servidor local (solo lectura)
├── index.html            estructura, menú e iconos SVG (rejilla 24 × 24)
├── css/estilos.css       colores y tipografías del manual de identidad, tema claro y oscuro
├── img/logo.svg
└── js/
    ├── app.js            rutas, progreso, XP y todas las pantallas
    ├── efectos.js        sonido sintetizado, confeti, «+XP» flotante, contadores y subida de nivel
    ├── resaltado.js      colores del código (C#, Kotlin, SQL, JS, PowerShell, XML, Markdown)
    └── datos/            preguntas, glosario, guion y explicaciones
```
