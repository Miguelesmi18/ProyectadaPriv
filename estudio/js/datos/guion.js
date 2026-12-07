// =====================================================================
//  Guion de las presentaciones, frases para la defensa y puntos débiles.
//  OJO: las duraciones y el reparto son una PROPUESTA (no salen en los enunciados).
//  Ajustadlas cuando los profesores digan el formato exacto.
// =====================================================================
window.GUION = {
  publica: {
    titulo: 'Presentación pública',
    resumen: 'Para un público que no es técnico: el problema, la solución y una demo corta. Poco código y mucha historia.',
    minutos: 8,
    pasos: [
      { min: 0, dur: 1, quien: 'Todos', titulo: 'Gancho: el caos de Carlos',
        puntos: ['Contar el problema del enunciado: proyectos con plazos incumplidos y tareas olvidadas.', 'Pregunta al público: «¿Quién ha entregado algo tarde por no saber quién hacía qué?»'],
        frase: 'Proyectada nace para que nadie tenga que preguntar «¿esto quién lo hacía?».' },
      { min: 1, dur: 1, quien: 'Borja', titulo: 'Qué es Proyectada',
        puntos: ['Una app para gestionar proyectos en equipo: escritorio para quien organiza y móvil para quien trabaja.', 'Eslogan: Organiza. Colabora. Entrega.', 'Enseñar el logo y los colores (identidad corporativa).'] },
      { min: 2, dur: 3, quien: 'Miguel', titulo: 'Demo escritorio (ADMIN)',
        puntos: ['Login como admin.', 'Panel: proyectos en curso y tareas críticas.', 'Crear un proyecto con un técnico y una tarea.', 'Tablero: arrastrar una tarea; intentar mover una bloqueada y enseñar el aviso.', 'Cronograma y estadísticas (horas y coste).'],
        frase: 'El administrador ve de un vistazo qué tareas bloquean al resto.' },
      { min: 5, dur: 2, quien: 'Sergi', titulo: 'Demo móvil (TÉCNICO)',
        puntos: ['Login como laura y cambio de idioma CA / ES / EN.', 'Sus tareas y filtros, detalle con una tarea bloqueada, cambiar el estado, marcar la subtarea e imputar horas.', 'Tablero del proyecto y resumen con gráficos.'] },
      { min: 7, dur: 1, quien: 'Todos', titulo: 'Cierre',
        puntos: ['Qué hemos aprendido como equipo (Git, sprints, Airtable y Notion).', 'Próximos pasos: mejoras opcionales (RSA, versión de tableta, horas sin conexión).', 'Gracias y preguntas.'],
        frase: 'Organiza. Colabora. Entrega.' }
    ]
  },
  tecnica: {
    titulo: 'Presentación técnica',
    resumen: 'Para los profesores: arquitectura, decisiones y cómo cumplimos los enunciados y lo visto en clase. Enseñar código concreto.',
    minutos: 15,
    pasos: [
      { min: 0, dur: 2, quien: 'Borja', titulo: 'Arquitectura',
        puntos: ['Tres clientes de una API: escritorio WinForms (.NET Framework 4.7.2), móvil Kotlin y la API ASP.NET Core .NET 10.', 'Solo la API toca SQL Server (ADO.NET).', 'JSON camelCase, fechas YYYY-MM-DD, errores { error, mensaje }, JWT de 8 h, puerto 5080.'],
        frase: 'Una sola API hace cumplir las reglas: da igual desde qué cliente se llame.' },
      { min: 2, dur: 3, quien: 'Borja', titulo: 'Base de datos',
        puntos: ['9 tablas y 2 vistas: enseñar el diagrama E-R.', 'Decisiones: «bloqueada» se calcula; subtarea 1:1 con UNIQUE; FK compuesta de registro_horas; email con índice filtrado.', 'Problema de las cascadas en tarea_dependencia y cómo lo resolvimos.', 'Facturación: v_resumen_proyecto (horas × coste_hora).'] },
      { min: 5, dur: 3, quien: 'Borja', titulo: 'API',
        puntos: ['Patrón de clase: BD.conexion, SqlCommand con parámetros, try / catch (SqlException) / finally y VisErrors.', 'BD.LeerValor en lugar de ExecuteScalar.', 'Reglas de negocio: tarea bloqueada (409), ciclos de dependencias, proyecto con horas → CANCELADO.', 'Demo en Scalar: login, copiar el token y llamar a un endpoint protegido.'] },
      { min: 8, dur: 2, quien: 'Borja', titulo: 'Seguridad (0490)',
        puntos: ['Roles ADMIN / TECNICO y cliente ESCRITORIO / MOVIL dentro del token.', 'BCrypt coste 11 y política de contraseñas.', 'Contraseña temporal con RandomNumberGenerator.', 'RSA: opcional y no hecho; nos centramos en lo obligatorio y en BCrypt.'] },
      { min: 10, dur: 3, quien: 'Miguel', titulo: 'Escritorio',
        puntos: ['Cliente HTTP como el vídeo: HttpClientApi + una clase por recurso, System.Net.Http.Json, HttpStatusCode.', 'BindingList (dependencias), DataGridView con DataSource (usuarios y estadísticas), FormSubtarea con el diseñador.', 'Herencia: FormPantalla y FormDialogo (los dos son Form).', 'Tablero kanban con arrastrar y soltar y cronograma dibujado en OnPaint.'] },
      { min: 13, dur: 1.5, quien: 'Sergi', titulo: 'Móvil',
        puntos: ['Hecho como TheLibrary: una interfaz Api… y un Retrofit…Client por llamada, RecyclerView y activities.', 'Multiidioma con values / values-ca / values-en y setApplicationLocales.', 'Sesión en la carpeta files, API en 10.0.2.2 y targetSdk 36 (red local de Android 17).'] },
      { min: 14.5, dur: 0.5, quien: 'Todos', titulo: 'Metodología y cierre',
        puntos: ['Ramas por persona, PR a main, commits Txx, Airtable y Notion.', 'Qué mejoraríamos: HTTPS, una conexión por petición, RSA.'] }
    ]
  },
  demo: [
    'Abrir SSMS, conectar al servidor del centro (base gespro_dam01) y ejecutar database/gestion_proyectos.sql (F5) para tener los datos de prueba limpios.',
    'Comprobar appsettings.json (cadena de conexión de la base del centro y clave JWT).',
    'Arrancar la API (dotnet run en api/Proyectada/Proyectada.Api) y abrir http://localhost:5080/health.',
    'Tener Scalar abierto en /scalar/v1 con el login de admin ya probado.',
    'Abrir el escritorio y comprobar el ApiUrl de App.config.',
    'Arrancar el emulador antes de empezar (tarda) y comprobar que llega a 10.0.2.2:5080.',
    'Usuarios a mano: admin / Admin1234! y laura / Usuario1234!.',
    'Plan B: capturas o vídeo de la demo por si falla algo.',
    'Cerrar notificaciones, subir el tamaño de letra de Visual Studio y poner el modo presentación.'
  ]
};

// Frases preparadas para defender lo que es distinto de clase (de docs/PROYECTADA_comparacion_con_clase.md, apartado 4)
window.DEFENSA = [
  { tema: 'API en .NET 10', frase: 'Usamos .NET 10 porque es la versión de compatibilidad a largo plazo, la misma del vídeo 0486_02, y trae AddOpenApi / MapOpenApi para Scalar.' },
  { tema: 'Cadena de conexión en appsettings.json', frase: 'En clase la cadena iba en BD.cs; nosotros la leemos de appsettings.json para poder cambiar de servidor o de contraseña sin tocar el código. Todo el equipo usa la misma base del centro y, si alguien necesita otra en su ordenador, la pone en appsettings.Development.json, que no se sube.' },
  { tema: 'DateOnly (en clase DateTime)', frase: 'DateOnly es un DateTime sin hora, como el tipo DATE de SQL Server.' },
  { tema: 'JWT y [Authorize]', frase: 'El token lleva el rol; la API lo comprueba en cada petición y así un técnico no puede hacer lo del administrador.' },
  { tema: 'BCrypt', frase: 'Es lo que pide el reto 0490: solo guardamos el hash.' },
  { tema: 'Códigos 204, 401, 403 y 409', frase: 'Además de los de clase, usamos los códigos HTTP estándar para que cada cliente sepa por qué ha fallado.' },
  { tema: 'NoContent y NotFound en el cliente', frase: 'Como en el vídeo del Delete: OK o NoContent es que ha ido bien.' },
  { tema: 'Herencia (FormPantalla, FormDialogo, override)', frase: 'La cabecera y los errores se escriben una vez; cada pantalla solo sobrescribe Cargar().' },
  { tema: 'Menú lateral en vez de MenuStrip', frase: 'El menú lateral sigue el wireframe; para los desplegables usamos ContextMenuStrip.' },
  { tema: 'Controles redondeados con OnPaint', frase: 'Heredan de Panel o Button, tienen propiedades propias como Radius y se dibujan sobrescribiendo OnPaint.' },
  { tema: 'Bloques using en el escritorio', frase: 'Liberan los pinceles al terminar de dibujar; la conexión a la base de datos solo la abre la API, como en clase.' },
  { tema: 'Lambda en Program.cs', frase: 'Es la única de la API y es la forma obligatoria de configurar el token JWT en ASP.NET Core.' }
];

// Puntos débiles que conviene conocer antes de que los pregunten (respuesta honesta + mejora)
window.PUNTOS_DEBILES = [
  { tema: 'Una sola conexión estática compartida', resp: 'Es el patrón de clase. Con peticiones simultáneas fallaba (500), así que BD.Abrir() / BD.Cerrar() llevan un cerrojo (Monitor): las peticiones esperan su turno. La mejora sería una SqlConnection por petición (con el pool de ADO.NET).' },
  { tema: 'HTTP sin HTTPS', resp: 'En local es suficiente, pero al desplegar habría que activar HTTPS: por HTTP el token y la contraseña del login viajan sin cifrar.' },
  { tema: 'Alcance del móvil', resp: 'Está hecho todo lo obligatorio del 0489, más la subtarea, el tablero y la cabecera de horas, y probado en el emulador. Quedan fuera la tableta (fragments), las horas sin conexión, arrastrar en el tablero y RSA: son opcionales y se decidió centrarse en lo obligatorio.' },
  { tema: 'Clave JWT en appsettings', resp: 'En appsettings.json hay un texto de ejemplo; la clave real va en appsettings.Development.json, que no se sube a Git. En producción iría en una variable de entorno o un almacén de secretos.' },
  { tema: 'Permisos del resumen', resp: 'GET /resumen lee la vista antes de comprobar si el técnico es miembro; no devuelve datos si no lo es (responde 403), pero el orden ideal sería comprobar primero.' },
  { tema: 'RSA sin hacer', resp: 'Es una demanda opcional del 0490 y no la hemos hecho: nos centramos en lo obligatorio (usuarios, roles y login) y en BCrypt para las contraseñas.' }
];
