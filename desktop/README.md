# App de escritorio · C# WinForms

App para el rol **ADMIN**: gestiona usuarios (alta, edición, desactivación y restablecer contraseña), proyectos (con fecha de inicio y fin y sus técnicos miembros), tareas, la subtarea de cada tarea, dependencias y asignaciones. Habla solo con la API, nunca directamente con la base de datos. Un TECNICO no puede entrar: el login con `cliente = "ESCRITORIO"` le devuelve 403.

## Proyecto

- Solución `GestionProyectos.Desktop`, plantilla **Aplicación de Windows Forms (.NET Framework)**, versión **4.7.2**, como en los vídeos del módulo M06.
- Carpetas:

```
GestionProyectos.Desktop/
├── Forms/       FormLogin, FormPrincipal, Vistas/ (pantallas) y Dialogos/ (ventanas modales)
├── Models/      Clases que coinciden con el JSON de la API
├── Services/    ApiClient: todas las llamadas a la API
└── UI/          Tema corporativo y controles propios
```

## Conexión con la API

- URL base en `App.config` (`http://localhost:5080/api/`).
- Login: `POST /api/auth/login` con `{usuario, password, cliente: "ESCRITORIO"}`. El token que devuelve se manda en `Authorization: Bearer <token>`.
- Endpoints y formatos: [`../docs/api-endpoints.md`](../docs/api-endpoints.md).
- Lo que no sale en los vídeos lleva encima el comentario `// Esta parte es de información externa que no sale en los vídeos` y, debajo, `// Por qué: ...` con el motivo. La lista completa está en [`../docs/REGLAS_CODIGO.md`](../docs/REGLAS_CODIGO.md).

## Identidad corporativa

| Uso | Color |
| --- | --- |
| Azul Proyecta (primario) | `#3D5AFE` |
| Tinta (texto) | `#0B0B0B` |
| Nube (fondos suaves) | `#F4F5FA` |
| Ámbar Impulso (secundario) | `#FFB547` |
| Grafito (texto suave) | `#5B6270` |

Estados de tarea: Por hacer `#94A3B8` · En progreso `#FFB547` · En revisión `#8B5CF6` · Hecho `#22C55E` · Bloqueada `#EF4444`.

Tipografías: **Montserrat** para títulos y **Inter** para textos.
