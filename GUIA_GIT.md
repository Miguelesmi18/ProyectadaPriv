# Guía de trabajo con Git · PROYECTADA

> **Organiza. Colabora. Entrega.**
> Cómo trabajamos 3 técnicos a la vez en el mismo repositorio sin pisarnos.

Repositorio: https://github.com/BorjaDelgadoA/Proyectada

---

## 1. La idea en 30 segundos

```
main            ●────────●─────────────●──────────●      ← solo código que funciona
                 \      ↑ PR          ↑ PR        ↑ PR
rama dev-borja    ●──●──●──●──●       |           |
rama dev-miguel     \──●──●──●──●──●──●           |
rama dev-sergi        \──●──●──●──●──●──●──●──●───●
```

- **`main`** es la versión buena del proyecto. **Nadie trabaja ni hace commit directamente en `main`.**
- Cada técnico tiene **su propia rama** y trabaja solo en ella.
- El código llega a `main` **únicamente mediante Pull Request (PR)** en GitHub, revisada por otro compañero.
- Cada vez que `main` cambia, los demás **traen esos cambios a su rama** ("refrescar").

### Ramas del equipo

| Rama | Técnico | Zona principal |
| --- | --- | --- |
| `main` | Todos (solo vía PR) | Versión estable |
| `dev-borja` | Borja | `api/` + `database/` |
| `dev-miguel` | Miguel | `desktop/` (WinForms) |
| `dev-sergi` | Sergi | `mobile/` (Kotlin) |

> Cada carpeta tiene un **"dueño"**: así casi nunca dos personas tocan el mismo archivo. Si necesitas cambiar algo en la zona de otro, avísale antes.

---

## 2. Preparación (solo una vez)

### 2.1 Quien administra el repositorio (Borja)

1. Añadir a los compañeros: **Settings → Collaborators → Add people**.
2. Crear las ramas desde `main` y subirlas:

```bash
git checkout main
git pull
git checkout -b dev-borja
git push -u origin dev-borja
git checkout main
git checkout -b dev-miguel
git push -u origin dev-miguel
git checkout main
git checkout -b dev-sergi
git push -u origin dev-sergi
git checkout main
```

> 💡 Escribe cada comando en su línea. En PowerShell de Windows no funciona `&&` para encadenar comandos.

3. Proteger `main`: **Settings → Branches → Add branch protection rule** (o *Rulesets*), patrón `main`:
   - ✅ *Require a pull request before merging*
   - ✅ *Require approvals* → 1
   - ✅ *Do not allow force pushes* / *Do not allow deletions*

> ⚠️ En repositorios **privados** con cuenta GitHub Free la protección de ramas no se aplica. Si os sale ese aviso: con el **GitHub Student Developer Pack** (GitHub Pro gratis para estudiantes) sí funciona. Si no, la regla "nadie hace push a `main`" queda como **acuerdo del equipo** y hay que cumplirla igual.

4. Subir los archivos `.gitignore` y `.gitattributes` del apartado 8 **antes** de que nadie empiece.

### 2.2 Cada técnico en su PC

```bash
# 1. Decirle a Git quién eres (una vez por PC)
git config --global user.name "Tu Nombre"
git config --global user.email "tu-email-de-github@ejemplo.com"
git config --global pull.rebase false        # pull = merge (lo más sencillo)
git config --global core.autocrlf true       # solo en Windows

# 2. Descargar el proyecto
git clone https://github.com/BorjaDelgadoA/Proyectada.git
cd Proyectada

# 3. Ponerte en TU rama (ejemplo: dev-miguel)
git checkout dev-miguel

# 4. Comprobar
git status          # debe decir: On branch dev-miguel
git branch -a       # lista todas las ramas
```

5. La API ya trae en `appsettings.json` la cadena de conexión de la base del centro, la misma para todos. Solo si quieres otra base en tu ordenador, copia `api/appsettings.Development.example.json` a `api/Proyectada/Proyectada.Api/appsettings.Development.json` y cambia la cadena. Ese archivo no se sube nunca (está en `.gitignore`).

---

## 3. El día a día

### 3.1 Al empezar a trabajar → REFRESCAR

Antes de tocar nada, trae lo último de `main` a tu rama:

```bash
git checkout dev-miguel      # tu rama
git status                     # debe estar limpio ("nothing to commit")
git fetch origin               # mira qué hay nuevo en GitHub
git pull                       # trae lo último de TU rama (por si trabajas en 2 PCs)
git merge origin/main          # mete en tu rama lo nuevo de main
```

- Si sale *"Already up to date"*: perfecto, no había nada nuevo.
- Si se abre un editor pidiendo mensaje de merge: guarda y cierra (en Vim: `Esc` y luego `:wq` + Enter).
- Si sale **CONFLICT**: ve al apartado 5.

> 💡 Si tienes cambios a medias sin commit y quieres refrescar: primero haz commit (apartado 3.2). Como alternativa rápida: `git stash` → refrescar → `git stash pop`.

### 3.2 Mientras trabajas → COMMITS PEQUEÑOS

Cada vez que termines algo que tenga sentido (y compile):

```bash
git status                     # qué has cambiado
git add .                      # o archivo a archivo: git add api/Controllers/TareasController.cs
git commit -m "T19: añade endpoint de dependencias de tarea"
```

**Formato del mensaje:** `Txx: qué hace el cambio` (el código de la tarea de Airtable/Notion). Ejemplos:

- `T23: conecta ApiClient con el login`
- `T31: pantalla M04 lista de tareas`
- `fix: corrige cálculo de horas en resumen`

### 3.3 Al terminar la sesión → SUBIR TU RAMA

```bash
git push                       # sube tu rama a GitHub
```

Hazlo **siempre** antes de apagar el PC: así tu trabajo está a salvo y los demás pueden verlo.

---

## 4. Cuándo y cómo se hace merge a `main`

### 4.1 ¿Cuándo?

| Momento | Qué se hace |
| --- | --- |
| Terminas una tarea (Txx) y **compila y funciona** | Abres una PR de tu rama a `main` |
| Como mínimo **cada 2–3 días** | PR aunque sea pequeña (cuanto más esperes, más conflictos) |
| Final de cada bloque de 2 semanas (13/11, 27/11, 11/12) | **Todo** lo terminado tiene que estar en `main` |
| 14–18/12 (script final, README, entrega) | Solo se trabaja sobre `main` vía PR; nada de funcionalidades nuevas |

**Nunca** se abre PR con código que no compila o que rompe lo que ya funcionaba.

### 4.2 ¿Cómo? (paso a paso)

```bash
# 1. Refresca tu rama con main y arregla conflictos EN TU RAMA
git checkout dev-miguel
git fetch origin
git merge origin/main

# 2. Compila y prueba (Visual Studio / Android Studio). Si funciona:
git push
```

3. En GitHub: **Pull requests → New pull request**
   - *base:* `main` ← *compare:* `dev-miguel`
   - Título: `T23 + T24: escritorio conectado a la API`
   - Descripción: qué has hecho y cómo probarlo.
4. Asigna como **reviewer** a un compañero.
5. El revisor mira los cambios (pestaña *Files changed*), y si está bien → **Approve**.
6. Quien abrió la PR pulsa **Merge pull request** → *Create a merge commit*.
7. **No borres tu rama** (si GitHub ofrece *Delete branch*, ignóralo: la seguimos usando).
8. Avisa en el grupo: **"He mergeado en main: T23 + T24"**.

### 4.3 Después de cada merge en `main` → TODOS REFRESCAN

Cuando alguien avisa de que ha mergeado, los otros dos hacen (cuando puedan, pero **antes de su siguiente PR**):

```bash
git checkout mi-rama
git fetch origin
git merge origin/main
git push
```

---

## 5. Si sale un conflicto

Un conflicto pasa cuando dos personas han cambiado **las mismas líneas** del mismo archivo. Git no sabe cuál quedarse y te pregunta.

```bash
git status       # los archivos en conflicto salen como "both modified"
```

Dentro del archivo verás:

```
<<<<<<< HEAD
lo que tienes TÚ en tu rama
=======
lo que viene de main
>>>>>>> origin/main
```

**Para resolverlo:**

1. Abre el archivo (Visual Studio y VS Code tienen botones *Accept Current / Accept Incoming / Accept Both*).
2. Deja el código como debe quedar y **borra las marcas** `<<<<<<<`, `=======`, `>>>>>>>`.
3. Compila para comprobar que funciona.
4. Termina:

```bash
git add archivo-arreglado.cs
git commit -m "merge: resuelve conflicto con main en Dtos.cs"
git push
```

**Si te lías y quieres volver atrás** (antes del commit del merge):

```bash
git merge --abort
```

> Si el conflicto es en código de otro compañero y no sabes qué debe quedar: **para y pregúntale**. No adivines.

---

## 6. Reglas de oro para no pisarnos

1. **Nunca** trabajar en `main` ni hacer `git push` a `main`.
2. **Nunca** usar `git push --force` (ni `-f`) en ramas compartidas.
3. Refrescar con `main` **al empezar cada sesión** y **antes de cada PR**.
4. Commits pequeños y frecuentes; `git push` al final de cada sesión.
5. **Cada carpeta tiene dueño.** Si necesitas tocar la zona de otro, avísale antes.
6. **Archivos compartidos** — avisar en el grupo **antes** de cambiarlos y hacer PR rápida:
   - `database/gestion_proyectos.sql` (un solo responsable: quien lleve la base de datos)
   - `Dtos.cs` (lo comparten la API y el escritorio)
   - `api/Program.cs`, archivos `.csproj` y `.sln`
   - El modelo de datos (tablas, campos, estados)
7. **Nunca** subir: contraseñas reales (salvo la cadena de la base del centro en `appsettings.json`, decisión del 26/11/2026), tu `appsettings.Development.json`, carpetas `bin/`, `obj/`, `.vs/`, `build/`, `.gradle/`.
8. Antes de pulsar *Merge*, la PR la ha **aprobado otra persona**.
9. Si algo se rompe en `main`, se avisa enseguida y se arregla antes de seguir con cosas nuevas.

---

## 7. Chuleta de comandos

| Quiero… | Comando |
| --- | --- |
| Ver en qué rama estoy y qué he cambiado | `git status` |
| Cambiar a mi rama | `git checkout mi-rama` |
| Traer lo nuevo de GitHub (sin aplicar) | `git fetch origin` |
| Meter lo nuevo de `main` en mi rama | `git merge origin/main` |
| Preparar todos mis cambios | `git add .` |
| Guardar un commit | `git commit -m "Txx: mensaje"` |
| Subir mi rama | `git push` |
| Ver el historial | `git log --oneline --graph --all` |
| Ver qué he cambiado línea a línea | `git diff` |
| Guardar cambios a medias temporalmente | `git stash` / recuperarlos: `git stash pop` |
| Descartar cambios de un archivo (¡se pierden!) | `git restore archivo` |
| Quitar un archivo del `git add` | `git restore --staged archivo` |
| Cancelar un merge con conflictos | `git merge --abort` |
| Deshacer el último commit (sin perder los cambios) | `git reset --soft HEAD~1` *(solo si NO has hecho push)* |

### Rutina resumida

```
EMPEZAR       git checkout mi-rama → git fetch origin → git pull → git merge origin/main
TRABAJAR      git add . → git commit -m "Txx: ..."   (repetir)
TERMINAR      git push
TAREA LISTA   git fetch origin → git merge origin/main → probar → git push → PR en GitHub
ALGUIEN MERGEA  git fetch origin → git merge origin/main → git push
```

---

## 8. Archivos de configuración del repositorio

### 8.1 `.gitignore` (en la raíz)

```gitignore
# ---------- Visual Studio / .NET (api, desktop) ----------
.vs/
bin/
obj/
*.user
*.suo
*.rsuser
*.cache
TestResults/
packages/
*.nupkg

# Configuración local de cada uno (cadena de conexión)
**/appsettings.Development.json
**/appsettings.Local.json

# ---------- Android Studio / Kotlin (mobile) ----------
.gradle/
**/build/
local.properties
.idea/
*.iml
captures/
.externalNativeBuild/
.cxx/
*.apk
*.aab
*.keystore
*.jks

# ---------- SQL Server ----------
*.mdf
*.ldf
*.bak

# ---------- Sistema / editores ----------
.DS_Store
Thumbs.db
.vscode/
*.log
```

### 8.2 `.gitattributes` (en la raíz)

Evita que Windows y otros sistemas se peleen por los finales de línea:

```gitattributes
* text=auto
*.cs      text eol=crlf
*.sln     text eol=crlf
*.csproj  text eol=crlf
*.sql     text
*.kt      text eol=lf
*.gradle  text eol=lf
*.sh      text eol=lf
*.png     binary
*.jpg     binary
*.pdf     binary
```

### 8.3 `api/appsettings.Development.example.json` (sí se sube)

Plantilla para quien quiera otra base solo en su ordenador (la de todo el equipo ya va en `appsettings.json`):

```json
{
  "ConnectionStrings": {
    "GestionProyectos": "Server=vps-5d4cfa08.vps.ovh.net;Database=gespro_dam01;User Id=gespro_dam01;Password=CONTRASENA;TrustServerCertificate=True;"
  }
}
```

### 8.4 Si ya se subieron archivos que no tocaban (bin/, obj/, .vs/…)

Después de añadir el `.gitignore`, quien tenga la rama al día ejecuta una vez:

```bash
git rm -r --cached .
git add .
git commit -m "chore: aplica .gitignore y deja de seguir bin/obj/.vs"
git push
```

(No borra nada de tu disco; solo deja de seguirlos en Git.) Luego se hace PR a `main` como siempre.

---

## 9. Problemas típicos

| Mensaje | Qué pasa | Solución |
| --- | --- | --- |
| `rejected ... (fetch first)` al hacer push | Tu rama en GitHub tiene commits que no tienes (otro PC) | `git pull` y luego `git push` |
| `Your local changes would be overwritten` | Tienes cambios sin commit | `git add .` + `git commit`, o `git stash` |
| `You are in 'detached HEAD' state` | Has hecho checkout de un commit, no de una rama | `git checkout mi-rama` |
| `CONFLICT (content)` | Mismas líneas cambiadas por dos personas | Apartado 5 |
| La PR dice *"Can't automatically merge"* | Tu rama no está al día con `main` | Refresca tu rama (`git merge origin/main`), resuelve, `git push` |
| He hecho commit en `main` por error (sin push) | — | `git branch temp` → `git reset --hard origin/main` → `git checkout mi-rama` → `git merge temp` → `git branch -d temp` |

---

*Proyectada · Proyecto intermodular DAM · Entrega 20/12/2026*
