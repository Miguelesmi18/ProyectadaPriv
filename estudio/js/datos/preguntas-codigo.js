// =====================================================================
//  Preguntas con un fragmento de NUESTRO código.
//  El fragmento no está copiado aquí: se lee del repositorio al abrir la pregunta,
//  así que si el código cambia, la pregunta enseña la versión nueva.
//    frag.a      ruta del archivo
//    frag.desde  texto de la primera línea del fragmento
//    frag.hasta  (opcional) texto de la última línea
//    frag.lineas (opcional) número de líneas a enseñar
//    Si no hay ni "hasta" ni "lineas", se enseña el bloque { … } completo que empieza en "desde".
//  El resto de campos es igual que en preguntas.js (la correcta es la primera).
// =====================================================================
(function () {
  var A = 'api/Proyectada/Proyectada.Api/';
  var D = 'desktop/GestionProyectos.Desktop/GestionProyectos.Desktop/';
  var SQL = 'database/gestion_proyectos.sql';

  window.PREGUNTAS_CODIGO = [
    { id: 'cod-01', area: 'api', nivel: 2,
      p: 'Este método de la clase BD, ¿qué sustituye de lo que no se enseña en clase?',
      frag: { a: A + 'Models/BD.cs', desde: 'public static object LeerValor' },
      o: ['ExecuteScalar', 'ExecuteNonQuery', 'Un bloque using', 'Entity Framework'],
      e: 'Devuelve la primera columna de la primera fila (o null) con ExecuteReader + if (reader.Read()), como en el vídeo de Selects. Así no hace falta ExecuteScalar.' },

    { id: 'cod-02', area: 'seguridad', nivel: 2,
      p: '¿Qué devuelve <code>CumplePolitica("abcdefg1!")</code>?',
      frag: { a: A + 'Models/Contrasenas.cs', desde: 'public static bool CumplePolitica' },
      o: ['false: no tiene ninguna mayúscula', 'true', 'false: es demasiado corta', 'Lanza una excepción'],
      e: 'Tiene 9 caracteres (≥ 8), minúsculas, un número y un símbolo, pero <code>mayuscula</code> se queda en false.' },

    { id: 'cod-03', area: 'clase', nivel: 2,
      p: '¿Por qué la condición del while es <code>pendientes.Count &gt; 0 &amp;&amp; !ciclo</code>?',
      frag: { a: A + 'Models/TareasBD.cs', desde: 'public static bool CreaCiclo' },
      o: ['Para dejar de buscar en cuanto se encuentra el ciclo sin usar break (variable de control)', 'Para que el bucle no termine nunca', 'Porque C# obliga a poner dos condiciones', 'Para ordenar la lista'],
      e: 'Regla de clase: no se sale de un bucle con break, continue ni return. La variable <code>ciclo</code> hace que la condición sea falsa y el bucle acabe solo.' },

    { id: 'cod-04', area: 'seguridad', nivel: 2,
      p: 'Si el usuario existe pero la contraseña es incorrecta, ¿qué devuelve este trozo del login?',
      frag: { a: A + 'Controllers/AuthController.cs', desde: 'if (!activo || !Contrasenas.Verificar', lineas: 10 },
      o: ['401 LOGIN_INCORRECTO con el mismo mensaje que si el usuario no existiera', '403 SIN_PERMISO', '404 NO_ENCONTRADO', '400 DATOS_INVALIDOS'],
      e: 'Unauthorized con «Usuario o contraseña incorrectos». El 403 solo sale si la contraseña es buena pero es un TECNICO entrando en el escritorio.' },

    { id: 'cod-05', area: 'api', nivel: 3,
      p: 'Con este código, ¿a qué estados NO puede pasar una tarea bloqueada?',
      frag: { a: A + 'Controllers/TareasController.cs', desde: 'Bloqueada: alguna tarea previa no está HECHO', lineas: 5 },
      o: ['EN_PROGRESO, EN_REVISION y HECHO (solo puede quedarse en POR_HACER)', 'Solo EN_PROGRESO', 'Solo HECHO', 'A ninguno: el código no hace nada'],
      e: 'La condición es «estado distinto de POR_HACER y bloqueada» → 409 TAREA_BLOQUEADA.' },

    { id: 'cod-06', area: 'api', nivel: 1,
      p: 'Un INSERT repite un nombre_usuario que ya existe (UNIQUE). ¿Qué mensaje devuelve este método?',
      frag: { a: A + 'Controllers/BDController.cs', desde: 'public static string VisErrors' },
      o: ['«Registro duplicado.» (error 2627)', '«El registro tiene datos relacionados.»', '«No se puede conectar a la base de datos…»', '«Error SQL (…)»'],
      e: '2627 es violación de UNIQUE o PRIMARY KEY; 2601 es fila duplicada en un índice único (como el índice filtrado del email). En la práctica la API comprueba antes y responde 409 USUARIO_REPETIDO.' },

    { id: 'cod-07', area: 'escritorio', nivel: 2,
      p: '¿Cuántas veces se ejecuta este constructor durante toda la ejecución de la app?',
      frag: { a: D + 'Services/HttpClientApi.cs', desde: 'static HttpClientApi()' },
      o: ['Una sola vez, la primera vez que se usa la clase', 'En cada petición', 'Una vez por formulario', 'Nunca, hay que llamarlo a mano'],
      e: 'Es un constructor estático. Por eso el HttpClient compartido se configura una vez (BaseAddress y Accept) y se reutiliza siempre, como en el vídeo.' },

    { id: 'cod-08', area: 'escritorio', nivel: 2,
      p: '¿Por qué se pone <code>DataSource = null</code> antes de volver a asignar la lista?',
      frag: { a: D + 'Forms/Dialogos/FormDependencia.cs', desde: 'private void RefrescarList()' },
      o: ['Para obligar al ListBox a soltar la lista y volver a enlazarla, como el refrescarList() del vídeo', 'Para borrar las tareas de la API', 'Para liberar memoria', 'No hace nada'],
      e: 'Es el patrón del vídeo «M06 P2 06»: desenlazar y volver a enlazar para que el control se repinte con los datos actuales.' },

    { id: 'cod-09', area: 'api', nivel: 2,
      p: '¿Qué devuelve <code>Porcentaje(1, 3)</code>?',
      frag: { a: A + 'Models/ProyectosBD.cs', desde: 'public static int Porcentaje' },
      o: ['33', '0', '33,33', '1'],
      e: '100.0 * 1 / 3 = 33,33… y Math.Round lo deja en 33. El 100.0 (double) evita la división entera, que daría 0. Si total es 0 devuelve 0 para no dividir entre cero.' },

    { id: 'cod-10', area: 'api', nivel: 2,
      p: 'Un técnico intenta imputar 2,555 horas para hoy. ¿Qué devuelve Validar?',
      frag: { a: A + 'Controllers/RegistrosHorasController.cs', desde: 'private string Validar(decimal horas, DateOnly fecha)' },
      o: ['«Las horas admiten como máximo 2 decimales»', '"" (todo correcto)', '«No se pueden imputar horas en una fecha futura»', '«Las horas tienen que ser mayores que 0…»'],
      e: 'decimal.Round(2.555, 2) = 2.56, que es distinto de 2.555 → error.' },

    { id: 'cod-11', area: 'bd', nivel: 3,
      p: '¿Por qué este DELETE de proyecto borra las tablas en este orden concreto?',
      frag: { a: A + 'Controllers/ProyectosController.cs', desde: 'Borramos en orden: primero lo que depende de las tareas', lineas: 12 },
      o: ['Primero lo que apunta a las tareas (dependencias con NO ACTION, asignaciones, subtareas), luego las tareas, los miembros y el proyecto', 'Por orden alfabético', 'El orden da igual', 'Para que vaya más rápido'],
      e: 'Si se borrara antes la tarea, las filas de tarea_dependencia que la tienen como previa (NO ACTION) harían fallar el borrado con el error 547.' },

    { id: 'cod-12', area: 'escritorio', nivel: 2,
      p: '¿Cuándo termina el programa de escritorio?',
      frag: { a: D + 'Program.cs', desde: 'bool otraVez = true;', hasta: 'otraVez = principal.CerroSesion;' },
      o: ['Cuando se cierra el login sin entrar o se cierra la ventana principal sin «Salir»', 'Nunca', 'Al pulsar «Salir» en el menú', 'A las 8 horas, cuando caduca el token'],
      e: '«Salir» pone CerroSesion = true, así que otraVez sigue en true y vuelve al login.' },

    { id: 'cod-13', area: 'escritorio', nivel: 2,
      p: '¿En qué columna del tablero sale una tarea EN_PROGRESO con Bloqueada = true?',
      frag: { a: D + 'Models/Tarea.cs', desde: 'public string Columna()' },
      o: ['BLOQUEADA', 'EN_PROGRESO', 'POR_HACER', 'En ninguna'],
      e: 'Bloqueada y no terminada → «BLOQUEADA». (Con la API actual no debería pasar a EN_PROGRESO estando bloqueada, pero sí si se bloquea después, al añadirle una dependencia.)' },

    { id: 'cod-14', area: 'bd', nivel: 2,
      p: 'Esta vista agrupa por tarea. ¿Qué cuenta <code>COUNT(*)</code>?',
      frag: { a: SQL, desde: 'CREATE VIEW v_tareas_bloqueadas', hasta: 'GROUP BY' },
      o: ['Cuántas tareas previas de esa tarea no están en HECHO', 'Cuántas tareas tiene el proyecto', 'Cuántos técnicos tiene la tarea', 'Cuántas horas lleva'],
      e: 'El WHERE deja solo las previas sin terminar; al agrupar por tarea, COUNT(*) es el número de previas pendientes.' },

    { id: 'cod-15', area: 'seguridad', nivel: 1,
      p: '¿Qué dato NO va dentro del token?',
      frag: { a: A + 'Models/TokenJwt.cs', desde: 'public static string Crear' },
      o: ['La contraseña', 'El id del usuario', 'El rol', 'El cliente (ESCRITORIO / MOVIL)'],
      e: 'Claims: NameIdentifier (id), Name (usuario), Role y "cliente". La contraseña nunca va: el JWT se puede leer, solo está firmado.' },

    { id: 'cod-16', area: 'bd', nivel: 2,
      p: 'Con este índice, ¿pueden existir dos usuarios sin email?',
      frag: { a: SQL, desde: 'En SQL Server un UNIQUE normal solo admite un NULL', lineas: 4 },
      o: ['Sí: el índice solo mira las filas con email; lo que no puede haber es dos emails iguales', 'No', 'Solo si son ADMIN', 'Solo uno'],
      e: 'Es un índice único filtrado (WHERE email IS NOT NULL). En los datos de prueba pau y marta no tienen email.' },

    { id: 'cod-17', area: 'api', nivel: 3,
      p: 'El ADMIN conectado (id 1) se edita a sí mismo y pone rol TECNICO. ¿Qué responde la API?',
      frag: { a: A + 'Controllers/UsuariosController.cs', desde: 'Un ADMIN no puede quitarse a sí mismo el rol ni desactivarse', lineas: 5 },
      o: ['409 PROPIO_USUARIO', '200 y deja de ser ADMIN', '403', '400'],
      e: 'Evita que el sistema se quede sin el administrador que lo está usando. Lo mismo si se intenta desactivar (activo = false).' },

    { id: 'cod-18', area: 'escritorio', nivel: 2,
      p: 'Se edita un proyecto FINALIZADO y se cambia su fecha de inicio a la semana que viene. ¿Qué estado se envía?',
      frag: { a: D + 'Forms/Dialogos/FormProyecto.cs', desde: 'private string CalcularEstado' },
      o: ['FINALIZADO: los finalizados y cancelados no cambian', 'PLANIFICADO', 'EN_CURSO', 'CANCELADO'],
      e: 'La primera comprobación devuelve el estado original si es FINALIZADO o CANCELADO.' },

    { id: 'cod-19', area: 'api', nivel: 2,
      p: '¿Qué hace este método con la lista <code>[2, 3, 2, 4, 3]</code>?',
      frag: { a: A + 'Controllers/ProyectosController.cs', desde: 'private List<int> SinRepetidos' },
      o: ['Devuelve [2, 3, 4]', 'Devuelve [2, 2, 3, 3, 4]', 'Devuelve [4]', 'Lanza una excepción'],
      e: 'Recorre con for y solo añade los que todavía no están (Contains). Así un mismo técnico no se inserta dos veces en miembros_proyecto (daría error de clave primaria).' },

    { id: 'cod-20', area: 'escritorio', nivel: 3,
      p: 'La API responde 409 con <code>{ "error": "TAREA_BLOQUEADA", "mensaje": "La tarea está bloqueada…" }</code>. ¿Qué queda guardado después de este método?',
      frag: { a: D + 'Services/HttpClientApi.cs', desde: 'public static async Task GuardarError' },
      o: ['UltimoCodigo = 409 (Conflict), UltimoCodigoApi = "TAREA_BLOQUEADA" y UltimoError = el mensaje de la API', 'UltimoError = «No se puede conectar con la API»', 'UltimoError = «Error 409 en la API»', 'UltimoError = «No tienes permiso para esta acción»'],
      e: 'Primero intenta leer el JSON de error; si trae mensaje, lo usa tal cual. Los mensajes genéricos solo salen si la respuesta no era JSON.' },

    { id: 'cod-21', area: 'api', nivel: 2,
      p: 'Si un técnico pide la lista de proyectos, ¿qué valor tiene <code>idMiembro</code>?',
      frag: { a: A + 'Controllers/ProyectosController.cs', desde: '0 = sin filtro (ADMIN). Si es técnico, filtramos por sus proyectos.', lineas: 6 },
      o: ['Su propio id de usuario (sale del token)', '0', 'El id del proyecto', 'null'],
      e: 'Para el ADMIN se queda en 0 (sin filtro) y para el técnico es su id, así ProyectosBD.Listar solo devuelve sus proyectos.' },

    { id: 'cod-22', area: 'api', nivel: 2,
      p: '¿Qué hace este bucle con cada id de la lista?',
      frag: { a: A + 'Controllers/ProyectosController.cs', desde: 'private void GuardarMiembros' },
      o: ['Limpia los parámetros, añade @idProyecto e @idUsuario y ejecuta un INSERT por miembro', 'Hace un único INSERT con todos', 'Borra los miembros', 'Nada si la lista tiene más de uno'],
      e: 'El mismo SqlCommand se reutiliza: por eso Parameters.Clear() va dentro del for, antes de cada AddWithValue.' }
  ];
})();
