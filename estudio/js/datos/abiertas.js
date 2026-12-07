// =====================================================================
//  Preguntas abiertas para el simulacro de mesa y las tarjetas.
//    p           la pregunta tal como la haría un profesor
//    resp        respuesta modelo (HTML sencillo). Explícala con tus palabras.
//    claves      puntos que no se te pueden olvidar (te autoevalúas con ellos)
//    rep         repreguntas típicas que pueden venir después
//    r           referencias al código { a: ruta, b: texto que se busca }
//    trampa      true si es una pregunta «con truco» o sobre un punto débil
// =====================================================================
(function () {
  var A = 'api/Proyectada/Proyectada.Api/';
  var D = 'desktop/GestionProyectos.Desktop/GestionProyectos.Desktop/';
  var SQL = 'database/gestion_proyectos.sql';

  window.ABIERTAS = [
    // ---------- Visión general ----------
    { id: 'ab-gen-01', area: 'general', nivel: 1,
      p: 'Explícanos en un minuto qué es Proyectada y cómo está montada.',
      resp: '<p>Es una aplicación de gestión de proyectos con <b>tres partes conectadas por una API REST</b>: la API en ASP.NET Core con ADO.NET contra SQL Server, la app de escritorio en WinForms para el <b>ADMIN</b> (usuarios, proyectos, tareas, asignaciones, dependencias, cronograma y estadísticas) y la app móvil en Kotlin para el <b>TÉCNICO</b> (sus tareas, cambio de estado e imputación de horas). Solo la API toca la base de datos. La seguridad va con roles, contraseñas con BCrypt y un token JWT de 8 horas.</p>',
      claves: ['Tres clientes / partes y una sola API', 'Solo la API se conecta a SQL Server', 'ADMIN en escritorio, TÉCNICO en móvil', 'BCrypt + JWT + roles'],
      rep: ['¿Por qué no se conecta el escritorio directamente a la base de datos?', '¿Qué pasa si un técnico abre el escritorio?'] },

    { id: 'ab-gen-02', area: 'general', nivel: 2,
      p: '¿Por qué separar escritorio y móvil por roles? ¿No sería más fácil una sola app?',
      resp: '<p>Lo marca el enunciado PROJ_01: el escritorio es la <b>administración</b> (gestión global de usuarios, equipos y tareas) y el móvil es para <b>técnicos</b> que registran su actividad diaria. Cada cliente tiene las pantallas que necesita su usuario. La API es la que hace cumplir los permisos: el token lleva el rol y el cliente, así que aunque alguien use otro cliente, la API decide.</p>',
      claves: ['Lo pide PROJ_01 (dos plataformas)', 'Cada usuario ve solo lo que necesita', 'Los permisos los comprueba la API, no la interfaz'],
      rep: ['¿Dónde se comprueba exactamente que el ADMIN no escriba desde el móvil?'],
      r: [{ a: A + 'Models/Sesion.cs', b: 'DesdeEscritorio' }] },

    { id: 'ab-gen-03', area: 'general', nivel: 2,
      p: '¿Qué parte del enunciado os ha costado más y cómo la habéis resuelto?',
      resp: '<p>Respuesta propuesta (adáptala a lo que viviste): las <b>dependencias entre tareas</b>. Hay que impedir ciclos (A espera a B y B a A), calcular si una tarea está bloqueada sin guardarlo y que SQL Server deje borrar tareas sin dos cascadas. Lo resolvimos con la tabla <code>tarea_dependencia</code>, la función <code>CreaCiclo</code> (recorrido en anchura), el cálculo de «bloqueada» en la consulta y el borrado manual en orden.</p>',
      claves: ['Un problema real y concreto', 'Cómo lo resolvisteis', 'Qué aprendisteis'],
      rep: ['¿Cómo funciona CreaCiclo paso a paso?', '¿Por qué no guardáis el estado BLOQUEADA?'] },

    // ---------- Base de datos ----------
    { id: 'ab-bd-01', area: 'bd', nivel: 1,
      p: 'Dibújanos el modelo de datos: tablas y relaciones principales.',
      resp: '<p>Tres bloques. <b>Administración</b>: <code>rol</code> 1:N <code>usuario</code>; <code>miembros_proyecto</code> es la N:M entre proyecto y usuario (técnicos). <b>Planificación</b>: <code>proyecto</code> 1:N <code>tarea</code>; <code>tarea</code> 1:0..1 <code>subtarea</code>; <code>tarea_dependencia</code> es una N:M de tarea consigo misma (la que espera y la previa). <b>Ejecución</b>: <code>tarea_asignacion</code> N:M tarea–usuario con horas estimadas, y <code>registro_horas</code> cuelga de la asignación con una FK compuesta. Dos vistas: <code>v_tareas_bloqueadas</code> y <code>v_resumen_proyecto</code>.</p>',
      claves: ['9 tablas y 2 vistas', 'Dos N:M (miembros y asignaciones) y una reflexiva (dependencias)', 'Subtarea 1:1 con UNIQUE', 'registro_horas → tarea_asignacion (FK compuesta)'],
      rep: ['¿Por qué registro_horas no apunta directamente a tarea y a usuario?', '¿Qué es una relación reflexiva?'],
      r: [{ a: 'docs/modelo-datos.md', b: 'erDiagram' }] },

    { id: 'ab-bd-02', area: 'bd', nivel: 2,
      p: '¿Por qué «bloqueada» no es un estado guardado en la tabla tarea?',
      resp: '<p>Porque depende de otras tareas. Si lo guardáramos, cada vez que una previa cambiara de estado habría que actualizar a mano todas las que dependen de ella, y podría quedar <b>desincronizado</b>. Se calcula al vuelo: una tarea está bloqueada si alguna de sus previas no está en HECHO (subconsulta <code>previas_sin_acabar</code> o la vista <code>v_tareas_bloqueadas</code>). Es un dato derivado, como en normalización no se guardan datos calculables.</p>',
      claves: ['Dato derivado / calculado', 'Evita incoherencias', 'Se calcula con tarea_dependencia + estado de la previa'],
      rep: ['¿Qué consulta lo calcula?', '¿Y no es más lento calcularlo cada vez?'],
      r: [{ a: A + 'Models/TareasBD.cs', b: 'previas_sin_acabar' }] },

    { id: 'ab-bd-03', area: 'bd', nivel: 3,
      p: 'Explícame el problema de las cascadas en tarea_dependencia y cómo lo habéis solucionado.',
      resp: '<p><code>tarea_dependencia</code> tiene dos FK hacia <code>tarea</code>. Si las dos fueran ON DELETE CASCADE, al borrar una tarea habría <b>dos caminos de cascada</b> hacia la misma tabla y SQL Server no lo permite (en MySQL sí). Por eso <code>id_tarea</code> es CASCADE e <code>id_tarea_previa</code> es NO ACTION. Como consecuencia, la API, antes de borrar una tarea o un proyecto, borra a mano las dependencias <b>en los dos sentidos</b> (<code>WHERE id_tarea = @id OR id_tarea_previa = @id</code>) y luego el resto en orden.</p>',
      claves: ['Dos FK a la misma tabla', 'SQL Server no permite múltiples rutas de cascada', 'id_tarea_previa NO ACTION', 'La API borra antes las dependencias'],
      rep: ['¿Qué error daría SQL Server si no lo hicierais así?', '¿Qué pasa si borro una tarea que es previa de otra?'],
      r: [{ a: SQL, b: 'CREATE TABLE tarea_dependencia' }] },

    { id: 'ab-bd-04', area: 'bd', nivel: 2,
      p: '¿Por qué los usuarios no se borran y los proyectos con horas tampoco?',
      resp: '<p>Porque las <b>horas imputadas</b> son la base de la facturación y de los informes. Si borráramos un usuario o un proyecto, perderíamos ese histórico. Los usuarios se desactivan (<code>activo = 0</code>; no pueden entrar, pero sus horas siguen). Un proyecto con horas pasa a <code>CANCELADO</code>. Además <code>registro_horas</code> tiene FK NO ACTION, así que la base tampoco deja borrar en cascada las horas.</p>',
      claves: ['Conservar el histórico para facturar', 'Usuario → activo = 0', 'Proyecto con horas → CANCELADO', 'NO ACTION en registro_horas'],
      rep: ['¿Y una tarea con horas?', '¿Se puede reactivar un usuario?'],
      r: [{ a: A + 'Controllers/UsuariosController.cs', b: 'no borra, desactiva para conservar sus horas' }] },

    { id: 'ab-bd-05', area: 'bd', nivel: 2,
      p: '¿Por qué elegisteis SQL Server y no MySQL?',
      resp: '<p>Empezamos con MySQL (hasta la v3.1 del modelo) y el 28/10/2026 cambiamos a <b>SQL Server</b> porque es con lo que trabaja el profesor y lo que se usa en los vídeos de ADO.NET (<code>SqlConnection</code>, T-SQL, SSMS). Los enunciados no exigen un motor concreto. El cambio nos obligó a adaptar cosas: ENUM → NVARCHAR + CHECK, BOOLEAN → BIT, email único con índice filtrado y la regla de las cascadas.</p>',
      claves: ['Alineado con clase (ADO.NET + SQL Server)', 'El enunciado no exige motor', 'Diferencias que tuvimos que adaptar'],
      rep: ['Dime dos diferencias entre MySQL y SQL Server que os afectaran'] },

    { id: 'ab-bd-06', area: 'bd', nivel: 3,
      p: '¿Cómo garantizáis que solo imputa horas quien tiene la tarea asignada?',
      resp: '<p>En <b>dos niveles</b>. En la base de datos: <code>registro_horas</code> tiene una FK compuesta <code>(id_tarea, id_usuario)</code> hacia <code>tarea_asignacion</code>; si esa pareja no existe, el INSERT falla. En la API: el id del técnico sale del token (no del cuerpo) y <code>TareasBD.EstaAsignado</code> se comprueba antes para devolver un 403 con un mensaje claro.</p>',
      claves: ['FK compuesta a tarea_asignacion', 'El usuario sale del token', 'La API responde 403 antes de que falle la base'],
      rep: ['¿Qué pasa si quito la asignación de alguien que ya imputó horas?'],
      r: [{ a: SQL, b: 'fk_rh_asignacion' }, { a: A + 'Controllers/RegistrosHorasController.cs', b: 'Solo puedes imputar horas en tareas que tienes asignadas' }] },

    // ---------- API ----------
    { id: 'ab-api-01', area: 'api', nivel: 1,
      p: 'Explica paso a paso qué pasa cuando el escritorio pide GET /api/proyectos.',
      resp: '<ol><li>El escritorio llama a <code>HttpClientProyectos.GetProyectosAsync</code>, que hace <code>client.GetAsync("api/proyectos")</code> con la cabecera <code>Authorization: Bearer</code>.</li><li>ASP.NET Core valida el token (UseAuthentication) y comprueba [Authorize].</li><li>Se ejecuta <code>ProyectosController.Listar</code>: valida el filtro de estado y decide si filtra por miembro (técnico) o no (ADMIN).</li><li>Abre <code>BD.conexion</code>, <code>ProyectosBD.Listar</code> lanza la SELECT con parámetros y lee con <code>SqlDataReader</code>; luego pide los miembros de cada proyecto.</li><li>Devuelve <code>Ok(lista)</code> → JSON camelCase. El finally cierra la conexión.</li><li>El escritorio lo convierte con <code>ReadFromJsonAsync&lt;List&lt;Proyecto&gt;&gt;</code> y pinta las tarjetas.</li></ol>',
      claves: ['Token en la cabecera', 'Controlador → clase BD (ADO.NET)', 'Parámetros y DataReader', 'Ok → JSON', 'finally cierra la conexión'],
      rep: ['¿Qué pasa si la base de datos está apagada?', '¿Y si el token ha caducado?'],
      r: [{ a: A + 'Controllers/ProyectosController.cs', b: 'public ActionResult<List<ProyectoDto>> Listar' }] },

    { id: 'ab-api-02', area: 'api', nivel: 2,
      p: '¿Cómo evitáis la inyección SQL?',
      resp: '<p>Nunca concatenamos valores del usuario dentro del texto SQL. Todos los valores van como <b>parámetros</b>: <code>cmd.Parameters.Clear()</code> y <code>cmd.Parameters.AddWithValue("@usuario", valor)</code>. El motor recibe el texto SQL y los valores por separado, así un valor como <code>\' OR 1=1 --</code> se trata como texto y no como código.</p>',
      claves: ['Consultas parametrizadas', 'Parameters.Clear + AddWithValue', 'Nunca concatenar entradas del usuario'],
      rep: ['¿Hay algún sitio donde concatenéis texto en un SQL?', '¿Qué es AddWithValue frente a Add con tipo?'],
      r: [{ a: A + 'Controllers/AuthController.cs', b: 'WHERE u.nombre_usuario = @usuario' }] },

    { id: 'ab-api-03', area: 'api', nivel: 2,
      p: '¿Cómo gestionáis los errores de la base de datos?',
      resp: '<p>Todos los endpoints tienen <code>try / catch (SqlException ex) / finally</code>, como en el vídeo «Control de errores». En el catch se llama a <code>BDController.VisErrors(ex)</code>, que traduce <code>ex.Number</code> a un mensaje entendible (2 y 53 sin conexión, 547 datos relacionados, 2627 y 2601 duplicado) y se devuelve <code>BadRequest</code> con <code>{ error: "ERROR_BBDD", mensaje }</code>. El finally cierra la conexión siempre. Los errores de negocio (permisos, conflictos) se comprueban antes y devuelven 403, 404 o 409 con su código.</p>',
      claves: ['try/catch(SqlException)/finally', 'VisErrors según ex.Number', 'Formato { error, mensaje }', 'Errores de negocio con su código HTTP'],
      rep: ['¿Qué código HTTP devolvéis para un error de base de datos y por qué?'],
      r: [{ a: A + 'Controllers/BDController.cs', b: 'switch (ex.Number)' }] },

    { id: 'ab-api-04', area: 'api', nivel: 3, trampa: true,
      p: 'Usáis una única conexión estática (BD.conexion) para toda la API. ¿Qué pasa si llegan dos peticiones a la vez?',
      resp: '<p>Es el patrón que se enseña en clase (clase estática <code>BD</code> con <code>BD.conexion</code>) y para nuestro uso (un ADMIN y pocos técnicos) funciona. Pero <code>SqlConnection</code> <b>no está pensada para usarse desde dos hilos a la vez</b>, y nos pasó: con el móvil y el escritorio a la vez, una petición cerraba la conexión mientras la otra la usaba y la API se quedaba dando 500. Lo arreglamos con un cerrojo (<code>Monitor</code>): <code>BD.Abrir()</code> hace <code>Monitor.Enter</code> antes de <code>Open()</code> y <code>BD.Cerrar()</code> cierra y hace <code>Monitor.Exit</code> en el <code>finally</code>, así la segunda petición espera a que acabe la primera. Lleva el comentario de información externa. En un entorno real lo normal sería una <code>SqlConnection</code> nueva por petición (el <i>pool</i> de ADO.NET la hace barata).</p>',
      claves: ['Es el patrón de clase', 'Pasó de verdad: error 500', 'Cerrojo con Monitor en BD.Abrir / BD.Cerrar', 'Mejora real: una conexión por petición + pool'],
      rep: ['¿Qué es el pool de conexiones?', '¿Por qué no lo cambiasteis por una conexión por petición?', '¿Qué pasa si una petición lanza una excepción con el cerrojo cogido?'],
      r: [{ a: A + 'Models/BD.cs', b: 'public static SqlConnection conexion { get; set; }' }, { a: A + 'Models/BD.cs', b: 'Monitor.Enter(cerrojo);' }] },

    { id: 'ab-api-05', area: 'api', nivel: 2,
      p: '¿Qué códigos HTTP devuelve vuestra API y cuándo?',
      resp: '<ul><li><b>200</b> OK (lecturas, PUT y PATCH con el objeto actualizado; DELETE de un proyecto con horas → CANCELADO).</li><li><b>201</b> Created (POST con el objeto creado; asignación nueva).</li><li><b>204</b> No Content (DELETE correcto).</li><li><b>400</b> datos inválidos o error de base de datos.</li><li><b>401</b> sin sesión o login incorrecto.</li><li><b>403</b> sin permiso (técnico en el escritorio, ADMIN escribiendo desde el móvil…).</li><li><b>404</b> no existe.</li><li><b>409</b> conflicto (TAREA_BLOQUEADA, YA_TIENE_SUBTAREA, CICLO_DEPENDENCIAS, USUARIO_REPETIDO…).</li></ul>',
      claves: ['200/201/204 para éxito', '400 / 401 / 403 / 404 / 409', 'Diferencia entre 401 y 403'],
      rep: ['¿Cuál es la diferencia entre 401 y 403?', '¿Por qué 409 y no 400 para una tarea bloqueada?'],
      r: [{ a: 'docs/api-endpoints.md', b: '| 409 | Conflicto' }] },

    { id: 'ab-api-06', area: 'api', nivel: 3,
      p: 'Explica cómo funciona CreaCiclo.',
      resp: '<p>Queremos saber si «idTarea pasa a depender de idPrevia» crea un ciclo. Empezamos en <code>idPrevia</code> y vamos <b>hacia atrás</b>: sus previas, las previas de esas… Si en algún momento aparece <code>idTarea</code>, habría un ciclo. Se usa una lista <code>pendientes</code> como cola y otra <code>vistas</code> para no repetir. El <code>while (pendientes.Count &gt; 0 &amp;&amp; !ciclo)</code> termina cuando no queda nada por mirar o cuando se encuentra el ciclo (variable de control, sin break). Es un recorrido en anchura de un grafo.</p>',
      claves: ['Recorrido hacia atrás desde la previa', 'Lista de pendientes y de vistas', 'Variable de control ciclo', 'Grafo / anchura'],
      rep: ['¿Para qué sirve la lista de vistas?', '¿Qué responde la API si hay ciclo?'],
      r: [{ a: A + 'Models/TareasBD.cs', b: 'public static bool CreaCiclo' }] },

    { id: 'ab-api-07', area: 'api', nivel: 2,
      p: '¿Cómo se calcula el resumen de un proyecto (estadísticas)?',
      resp: '<p><code>GET /api/proyectos/{id}/resumen</code>: 1) lee los totales de la vista <code>v_resumen_proyecto</code> (tareas totales y hechas, horas estimadas y reales, presupuesto y coste real); 2) recorre las tareas del proyecto para contar cuántas hay en cada estado (<code>TareasPorEstadoDto</code>) y cuántas bloqueadas, y hace el desglose por tarea; 3) una consulta más para el desglose por persona. El dinero (presupuesto, coste real, coste/hora) solo se rellena si el que pregunta es ADMIN; para el técnico va a null.</p>',
      claves: ['Vista v_resumen_proyecto', 'Recuento por estado', 'Desglose por persona y por tarea', 'Dinero solo para ADMIN'],
      rep: ['¿Cómo se calcula el presupuesto?', '¿Por qué el técnico no ve el dinero?'],
      r: [{ a: A + 'Controllers/ProyectosController.cs', b: 'public ActionResult<ResumenProyectoDto> Resumen' }] },

    { id: 'ab-api-08', area: 'api', nivel: 2,
      p: '¿Qué es Scalar y cómo habéis probado la API?',
      resp: '<p>Scalar es la interfaz web que se enseña en clase para ver y probar los endpoints (<code>/scalar/v1</code>). En .NET 10, como en el vídeo 0486_02, el documento OpenAPI lo generan <code>AddOpenApi</code> y <code>MapOpenApi</code> y Scalar lo pinta. Además tenemos <code>Proyectada.Api.http</code> con peticiones de los 41 endpoints para lanzarlas desde Visual Studio, y probamos contra LocalDB con los usuarios de prueba.</p>',
      claves: ['Scalar en /scalar/v1', 'OpenAPI de .NET 10', 'Archivo .http con las pruebas'],
      rep: ['¿Cómo probáis un endpoint que pide token en Scalar?'],
      r: [{ a: A + 'Proyectada.Api.http', b: 'login' }] },

    { id: 'ab-api-09', area: 'api', nivel: 3,
      p: 'En el login, ¿por qué se cierra el reader antes de verificar la contraseña con BCrypt?',
      resp: '<p>Se leen los datos que hacen falta (id, rol, hash, activo) a variables y se cierra el reader enseguida. BCrypt.Verify es lento a propósito (coste 11) y no necesita la base de datos, así que no tiene sentido tener el reader abierto mientras tanto. Además la conexión es compartida: cuanto antes se libere, mejor.</p>',
      claves: ['Leer lo necesario y cerrar', 'BCrypt es lento a propósito', 'No retener recursos de la base'],
      r: [{ a: A + 'Controllers/AuthController.cs', b: 'string hash = reader["contrasena"].ToString();' }] },

    // ---------- Seguridad ----------
    { id: 'ab-seg-01', area: 'seguridad', nivel: 1,
      p: '¿Cómo guardáis y comprobáis las contraseñas?',
      resp: '<p>Con <b>BCrypt</b> (lo propone el reto 0490). Al crear un usuario o restablecer la contraseña se guarda <code>BCrypt.HashPassword(password, 11)</code>: un hash de un solo sentido que lleva dentro una <b>sal aleatoria</b> y el coste (11 → 2<sup>11</sup> rondas). En el login se usa <code>BCrypt.Verify(password, hash)</code>, que repite el cálculo con esa sal y compara. Nunca se guarda ni se devuelve la contraseña en claro.</p>',
      claves: ['Hash, no cifrado', 'Sal incluida en el hash', 'Coste 11 (lento a propósito)', 'Verify para comprobar'],
      rep: ['¿Qué es la sal y para qué sirve?', '¿Por qué BCrypt y no SHA-256?', '¿Qué pasa si dos usuarios tienen la misma contraseña?'],
      r: [{ a: A + 'Models/Contrasenas.cs', b: 'public static string Hash' }] },

    { id: 'ab-seg-02', area: 'seguridad', nivel: 2,
      p: '¿Qué es un JWT y cómo lo usáis?',
      resp: '<p>Un <b>JSON Web Token</b> son tres partes en Base64 (cabecera, datos y firma). Al hacer login correcto la API genera uno con el id, el usuario, el rol y el cliente, <b>firmado con HMAC-SHA256</b> y la clave de appsettings, válido 8 horas. El cliente lo manda en cada petición en <code>Authorization: Bearer</code>. La API comprueba la firma, el emisor, la audiencia y la caducidad, y con el rol decide los permisos (<code>[Authorize(Roles = "ADMIN")]</code>). No hace falta guardar sesiones en el servidor.</p>',
      claves: ['Cabecera.datos.firma', 'Firmado, no cifrado', 'Lleva rol y cliente', 'Caduca en 8 h', 'Bearer en cada petición'],
      rep: ['¿Se puede modificar el rol dentro del token?', '¿Qué pasa cuando caduca?', '¿Dónde está la clave?'],
      r: [{ a: A + 'Models/TokenJwt.cs', b: 'public static string Crear' }] },

    { id: 'ab-seg-03', area: 'seguridad', nivel: 3, trampa: true,
      p: 'La API va por HTTP, no por HTTPS. ¿No es un problema de seguridad?',
      resp: '<p>Sí, en producción lo sería: por HTTP la contraseña del login y el token viajan sin cifrar y alguien en la misma red podría leerlos. Para el proyecto la API corre en local (<code>localhost</code> y el emulador) y así se trabaja en clase. La mejora es clara: activar HTTPS con un certificado (<code>UseHttpsRedirection</code>) al desplegarla. El hash BCrypt protege la base de datos, pero no el viaje de los datos.</p>',
      claves: ['Reconocer el riesgo', 'Contexto: local y de clase', 'Solución: HTTPS al desplegar', 'BCrypt protege en reposo, no en tránsito'],
      rep: ['¿Qué protege entonces el RSA opcional del 0490?'] },

    { id: 'ab-seg-04', area: 'seguridad', nivel: 2,
      p: '¿Cómo funcionan los permisos? Pon un ejemplo de cada rol.',
      resp: '<p>Dos niveles: el atributo <code>[Authorize(Roles = "ADMIN")]</code> o <code>"TECNICO"</code> en el controlador o método, y comprobaciones dentro del método con la clase <code>Sesion</code> (<code>DesdeEscritorio</code>, <code>PuedeVerUsuario</code>, <code>EsMiembro</code>, <code>EstaAsignado</code>). Ejemplos: el ADMIN crea proyectos solo desde el escritorio; desde el móvil le da 403. El técnico solo ve proyectos de los que es miembro, solo cambia el estado de tareas que tiene asignadas y solo edita o borra sus propios registros de horas.</p>',
      claves: ['Atributo Authorize con roles', 'Comprobaciones con Sesion', 'ADMIN: escrituras solo desde escritorio', 'TÉCNICO: miembro / asignado / propio'],
      rep: ['¿Qué pasa si un técnico intenta GET /api/tareas?'],
      r: [{ a: A + 'Models/Sesion.cs', b: 'public static class Sesion' }] },

    { id: 'ab-seg-05', area: 'seguridad', nivel: 3,
      p: '¿Qué es el RSA del 0490 y cómo lo haríais?',
      resp: '<p>Es una demanda <b>opcional</b>: cifrar los JSON con RSA, un algoritmo <b>asimétrico</b> (clave pública para cifrar, clave privada para descifrar). Según el enunciado, el escritorio cifra los datos al crearlos y el móvil los descifra antes de leerlos. No lo hemos hecho (las tareas T44 y T45 se quitaron del tablero): nos centramos en lo obligatorio y en BCrypt. Si se hiciera, la clave privada nunca se sube a Git (<code>*.pem</code> y <code>*.key</code> están en .gitignore).</p>',
      claves: ['Opcional en el 0490', 'Asimétrico: pública cifra, privada descifra', 'Escritorio cifra, móvil descifra', 'La privada nunca en Git'],
      rep: ['¿Qué diferencia hay entre cifrado simétrico y asimétrico?', '¿Por qué no cifráis las contraseñas con RSA?'] },

    { id: 'ab-seg-06', area: 'seguridad', nivel: 2,
      p: '¿Cómo funciona el «restablecer contraseña»? ¿Por qué no hay «olvidé mi contraseña»?',
      resp: '<p>No hay registro ni recuperación por email: los usuarios los crea el ADMIN, que es quien los gestiona (lo dice el 0490). Desde D12 el ADMIN pulsa «Restablecer contraseña» → <code>POST /api/usuarios/{id}/restablecer-password</code>. La API genera una temporal de 12 caracteres con <code>RandomNumberGenerator</code> (con mayúscula, minúscula, número y símbolo, sin caracteres confundibles), guarda solo su hash y la devuelve <b>una única vez</b>. El escritorio la enseña y la copia al portapapeles.</p>',
      claves: ['La gestión de usuarios es del ADMIN', 'Temporal de 12 caracteres segura', 'Solo se guarda el hash', 'Se ve una sola vez'],
      rep: ['¿Por qué RandomNumberGenerator y no Random?'],
      r: [{ a: A + 'Models/Contrasenas.cs', b: 'public static string GenerarTemporal' }] },

    // ---------- Escritorio ----------
    { id: 'ab-esc-01', area: 'escritorio', nivel: 1,
      p: '¿Cómo se conecta el escritorio a la API?',
      resp: '<p>Como en los vídeos de 0486_02: una clase <code>HttpClientApi</code> con un <code>static HttpClient</code> y un constructor estático que pone la <code>BaseAddress</code> (de App.config) y la cabecera <code>Accept: application/json</code>. Luego hay una clase por recurso (<code>HttpClientAuth</code>, <code>HttpClientUsuarios</code>, <code>HttpClientProyectos</code>, <code>HttpClientTareas</code>) con métodos <code>static async Task&lt;T&gt;</code> que usan <code>GetAsync</code>, <code>PostAsJsonAsync</code>, <code>PutAsJsonAsync</code> y <code>DeleteAsync</code> de <code>System.Net.Http.Json</code>. Los formularios los llaman con <code>await</code> desde manejadores <code>async void</code> y comprueban el <code>HttpStatusCode</code>.</p>',
      claves: ['static HttpClient compartido', 'Una clase HttpClientXxx por recurso', 'System.Net.Http.Json', 'async/await y HttpStatusCode'],
      rep: ['¿Por qué un HttpClient estático y no uno por petición?', '¿Qué añadís respecto al vídeo?'],
      r: [{ a: D + 'Services/HttpClientApi.cs', b: 'internal class HttpClientApi' }] },

    { id: 'ab-esc-02', area: 'escritorio', nivel: 2,
      p: '¿Qué habéis añadido al cliente HTTP respecto a lo que se ve en el vídeo, y por qué?',
      resp: '<p>Dos cosas, con su comentario de «información externa»: 1) la cabecera <code>Authorization: Bearer</code> con el token, porque nuestra API tiene login (0490) y en el vídeo no; 2) <code>GuardarError</code>: cuando la respuesta no es correcta, lee el JSON <code>{ error, mensaje }</code> de la API y lo deja en <code>UltimoError</code>, <code>UltimoCodigo</code> y <code>UltimoCodigoApi</code>. Así el usuario ve «La tarea está bloqueada…» en vez de «Codi: 409». Lo demás es como en el vídeo: las lecturas devuelven el objeto (o null) y las escrituras el <code>HttpStatusCode</code>, que el formulario comprueba. Si la API está apagada salta una excepción y el <code>catch</code> del formulario enseña «No se puede conectar con la API… ¿Está arrancada?» (<code>MensajeErrorInesperado</code>).</p>',
      claves: ['Token Bearer', 'GuardarError lee { error, mensaje }', 'El formulario decide por el HttpStatusCode', 'API apagada → catch con mensaje claro'],
      r: [{ a: D + 'Services/HttpClientApi.cs', b: 'public static async Task GuardarError(HttpResponseMessage response)' }, { a: D + 'Services/HttpClientAuth.cs', b: 'new AuthenticationHeaderValue("Bearer", sesion.Token)' }] },

    { id: 'ab-esc-03', area: 'escritorio', nivel: 2,
      p: '¿Dónde usáis BindingList y DataGridView y cómo?',
      resp: '<p><b>BindingList</b> en «Añadir dependencia» (<code>FormDependencia</code>): un <code>ListBox</code> con <code>DataSource = tareas</code>, <code>DisplayMember = "Titulo"</code> y <code>ValueMember = "IdTarea"</code>; al añadir se coge <code>(Tarea)listBox.SelectedItem</code>, se quita de la lista y se vuelve a enlazar (<code>RefrescarList</code>). <b>DataGridView</b> en Usuarios y Estadísticas: <code>AutoGenerateColumns = false</code>, columnas con <code>DataPropertyName</code> y <code>DataSource</code> a la lista; el objeto de una fila se recupera con <code>DataBoundItem</code>. En Usuarios, el avatar y la píldora del rol se dibujan con <code>CellPainting</code>.</p>',
      claves: ['ListBox + BindingList + DisplayMember/ValueMember', 'SelectedItem con cast', 'AutoGenerateColumns = false + DataPropertyName', 'DataBoundItem'],
      r: [{ a: D + 'Forms/Dialogos/FormDependencia.cs', b: 'RefrescarList' }, { a: D + 'Forms/Vistas/FormEstadisticas.cs', b: 'dataGridViewHoras.AutoGenerateColumns = false;' }] },

    { id: 'ab-esc-04', area: 'escritorio', nivel: 2,
      p: '¿Cómo se pasan datos entre formularios en vuestra app?',
      resp: '<p>Como en el vídeo «Comunicar formularios»: por el <b>constructor con parámetros</b> (por ejemplo, <code>new FormSubtarea(tituloActual)</code> o <code>new FormUsuario(usuario)</code>, que con null crea y con un usuario edita). De vuelta, el diálogo se abre con <code>ShowDialog()</code> y deja el resultado en un campo público (<code>Titulo</code>, <code>Elegidas</code>, <code>Elegidos</code>) y en <code>DialogResult.OK</code>.</p>',
      claves: ['Constructor con parámetros', 'ShowDialog modal', 'DialogResult.OK', 'Campos públicos de resultado'],
      r: [{ a: D + 'Forms/Dialogos/FormSubtarea.cs', b: 'public FormSubtarea(string tituloActual)' }] },

    { id: 'ab-esc-05', area: 'escritorio', nivel: 2,
      p: '¿Por qué usáis herencia (FormPantalla, FormDialogo) en el escritorio?',
      resp: '<p>Todas las pantallas tienen la misma cabecera (título, subtítulo, botones, buscador) y el mismo control de errores; todos los diálogos tienen el mismo marco (título, ✕, botones Cancelar y principal). En vez de repetirlo, <code>FormPantalla</code> y <code>FormDialogo</code> (los dos heredan de <code>Form</code>) lo hacen una vez y cada pantalla solo sobrescribe <code>Cargar()</code> y cada diálogo <code>Aceptar()</code> con <code>override</code>. Es lo mismo que ya hace <code>Form1</code> al heredar de <code>Form</code> en clase. Las pantallas se meten en un panel de <code>FormPrincipal</code> con <code>TopLevel = false</code>, como en el proyecto de clase.</p>',
      claves: ['Evitar repetir código', 'virtual / override', 'Cargar() y Aceptar()', 'TopLevel = false para meterlas en un panel'],
      r: [{ a: D + 'Forms/Vistas/FormPantalla.cs', b: 'public virtual async Task<bool> Cargar()' }, { a: D + 'Forms/Dialogos/FormDialogo.cs', b: 'protected virtual async Task<bool> Aceptar()' }] },

    { id: 'ab-esc-06', area: 'escritorio', nivel: 2,
      p: 'Enséñanos el tablero kanban: ¿qué pasa al mover una tarjeta?',
      resp: '<p>El tablero (D06) tiene 5 columnas: Por hacer, En progreso, En revisión, Hecho y Bloqueada. Al arrastrar una tarjeta (drag &amp; drop de WinForms) y soltarla en otra columna se llama a <code>PATCH /api/tareas/{id}/estado</code>. Si la tarea está bloqueada y no se suelta en «Por hacer», la API responde 409 TAREA_BLOQUEADA y se enseña el mensaje. En «Bloqueada» no se puede soltar porque esa columna la calcula la API. Un clic abre la tarea para editarla (D07).</p>',
      claves: ['5 columnas, una calculada', 'Arrastrar → PATCH estado', '409 si está bloqueada', 'Clic → editar'],
      r: [{ a: D + 'Forms/Vistas/FormTablero.cs', b: 'D06 · Tablero kanban del proyecto.' }] },

    { id: 'ab-esc-07', area: 'escritorio', nivel: 3,
      p: '¿Por qué hay tanto dibujo propio (OnPaint, GraphicsPath) si no sale en los vídeos?',
      resp: '<p>Para aplicar el <b>manual de identidad</b>, que es obligatorio en PROJ_01: esquinas redondeadas, píldoras de estado con sus colores, el cronograma y los gráficos de estadísticas. Los controles heredan de <code>Panel</code> o <code>Button</code>, tienen propiedades propias (como <code>Radius</code>) y se dibujan sobrescribiendo <code>OnPaint</code>. Todo lleva el comentario de «información externa», y los bloques <code>using</code> que aparecen son para liberar los pinceles al terminar de dibujar.</p>',
      claves: ['Lo pide la identidad corporativa', 'Herencia + OnPaint', 'Comentario obligatorio puesto'],
      r: [{ a: D + 'UI/RoundedControls.cs', b: 'public class RoundedPanel : Panel' }] },

    { id: 'ab-esc-08', area: 'escritorio', nivel: 2,
      p: '¿Por qué quitasteis «Exportar PDF» y el arrastre del cronograma?',
      resp: '<p>Ninguna de las dos la pide un enunciado ni sale en los vídeos, y eran lo más difícil de explicar del escritorio (decisión D4 en T51). El informe que pide PROJ_01 ya lo cubren las Estadísticas y el CSV. El cronograma sigue enseñando lo mismo: para cambiar fechas se hace clic en la tarea y se editan con los DateTimePicker. También se quitaron del wireframe.</p>',
      claves: ['No lo pide el enunciado', 'Cubierto por Estadísticas + CSV', 'Se edita con clic en la tarea'] },

    { id: 'ab-esc-09', area: 'escritorio', nivel: 2,
      p: '¿Cómo se ven y se exportan las estadísticas de un proyecto?',
      resp: '<p>La pestaña Estadísticas (D09) pide <code>GET /api/proyectos/{id}/resumen</code> y las horas de cada tarea. Enseña 4 indicadores (horas reales, presupuesto, coste real…), un gráfico de horas por persona (estimadas frente a reales), otro de tareas por estado y una tabla por tarea con la desviación (en rojo si se pasa de lo previsto). Se puede filtrar por periodo y exportar a CSV separado por «;» con <code>SaveFileDialog</code> y <code>File.WriteAllText</code>.</p>',
      claves: ['Endpoint resumen', 'Indicadores, gráficos y tabla', 'Desviación', 'CSV con ;'],
      r: [{ a: D + 'Forms/Vistas/FormEstadisticas.cs', b: 'D09 · Estadísticas del proyecto.' }] },

    // ---------- Móvil ----------
    { id: 'ab-mov-01', area: 'movil', nivel: 1,
      p: '¿Qué hace la app móvil?',
      resp: '<p>Es la app del <b>técnico</b>. Entra con <code>cliente = MOVIL</code> y la sesión se guarda en la carpeta <code>files</code> (M01 entra directo si el token sigue valiendo). En «Mis tareas» (M03) ve sus tareas con filtros por estado y las horas de hoy y de la semana; en el detalle (M04) cambia el estado, marca la subtarea y ve de qué tareas depende; si está bloqueada (M04b), solo puede dejarla en «Por hacer». Registra horas (M05), ve sus proyectos (M06) con el tablero por columnas (M07), un resumen con gráficos de barras (M08) y el perfil con el idioma (M09). El <b>ADMIN</b> entra en solo lectura: todos los proyectos (M10) y todas las tareas (M12). Se probó entero en el emulador el 19/11/2026.</p><p>Queda fuera, por alcance: la versión de tableta, guardar horas sin conexión, arrastrar en el tablero y RSA.</p>',
      claves: ['Rol técnico; ADMIN solo lectura', 'Estado, subtarea y horas', 'Tablero y resumen con gráficos', 'Lo que queda fuera y por qué'],
      rep: ['¿Cómo guardáis el token en el móvil?', '¿Y si no hay conexión al imputar horas?', '¿Por qué no hay versión de tableta?'],
      r: [{ a: 'mobile/README.md', b: '## Pantallas' }, { a: 'mobile/app/src/main/java/com/example/proyectadamobileapp/Navegacion.kt', b: 'fun abrirPrincipal' }] },

    { id: 'ab-mov-02', area: 'movil', nivel: 2,
      p: '¿Cómo funciona el multiidioma del móvil?',
      resp: '<p>Con los recursos de Android: <code>res/values</code> (castellano, el de por defecto), <code>values-ca</code> y <code>values-en</code>, con los mismos <code>strings.xml</code> traducidos; no hay ningún texto escrito a mano en los layouts. Android elige solo según el idioma del dispositivo. Para cambiarlo dentro de la app (botones CA · ES · EN del login y del perfil), la clase <code>Idiomas</code> usa <code>AppCompatDelegate.setApplicationLocales(LocaleListCompat.forLanguageTags("ca"))</code>, que vuelve a crear la pantalla con el idioma nuevo y lo recuerda. Eso no sale en los vídeos y lleva el comentario. Los textos con número tienen versión en singular (<code>…_uno</code>) y se elige con un <code>if</code>.</p>',
      claves: ['values, values-ca y values-en', 'Idioma del dispositivo por defecto', 'setApplicationLocales para cambiarlo', 'Login y perfil'],
      r: [{ a: 'mobile/app/src/main/java/com/example/proyectadamobileapp/Idiomas.kt', b: 'fun cambiar(context: Context, codigo: String)' }] },

    { id: 'ab-mov-03', area: 'movil', nivel: 2,
      p: '¿Por qué el emulador usa 10.0.2.2 y no localhost?',
      resp: '<p>El emulador de Android es una máquina virtual con su propia red: dentro de él, <code>localhost</code> es el propio emulador. Android reserva la dirección <code>10.0.2.2</code> para llegar al <code>localhost</code> del PC, donde corre la API en el puerto 5080. Con un móvil real habría que usar la IP del PC en la wifi, y por eso la API escucha en <code>0.0.0.0</code>.</p>',
      claves: ['localhost = el emulador', '10.0.2.2 = el PC', 'Móvil real → IP del PC (0.0.0.0)'] },

    { id: 'ab-mov-04', area: 'movil', nivel: 2,
      p: '¿En qué se parece la app móvil a lo que se ha hecho en clase?',
      resp: '<p>Sigue el proyecto de clase <b>TheLibrary</b> (0489): paquetes <code>activities</code>, <code>adapters</code>, <code>datamodel</code> y <code>api</code>; una interfaz <code>Api…</code> y un <code>object Retrofit…Client</code> por llamada; las llamadas con <code>GlobalScope.launch</code> + <code>call.execute()</code> y la vuelta a la pantalla con <code>runOnUiThread</code>; listas con <code>RecyclerView</code> y su adaptador; datos entre pantallas con extras y un <code>object …Constants</code>; y <code>registerForActivityResult</code> para recargar al volver con <code>RESULT_OK</code>. Los bucles, como en C#: solo <code>for</code> y <code>while</code>, sin <code>break</code> ni <code>continue</code>. Lo que no sale en los vídeos (<code>@Header</code>, <code>@Path</code>, <code>@Body</code>, <code>@PATCH</code>, <code>@PUT</code>, <code>response.code()</code>, el cambio de idioma, <code>fitsSystemWindows</code>…) lleva el comentario <code>// Esta parte es de información externa que no sale en los vídeos</code>.</p>',
      claves: ['TheLibrary 0489', 'Api + Retrofit…Client por llamada', 'GlobalScope + execute + runOnUiThread', 'Lo externo marcado'],
      rep: ['¿Por qué no usáis corrutinas con suspend o ViewModel?', '¿Dónde se ve que el ADMIN no puede escribir desde el móvil?'],
      r: [{ a: 'mobile/app/src/main/java/com/example/proyectadamobileapp/activities/DetalleTareaActivity.kt', b: 'object tareaConstants' }, { a: 'mobile/app/src/main/java/com/example/proyectadamobileapp/activities/DetalleTareaActivity.kt', b: 'registerForActivityResult' }] },

    // ---------- Reglas de clase ----------
    { id: 'ab-cla-01', area: 'clase', nivel: 2,
      p: '¿Qué habéis hecho para que el código se parezca a lo que se enseña en clase?',
      resp: '<p>En la tarea T51 revisamos todo contra los vídeos: ADO.NET puro con <code>BD.conexion</code>, parámetros y <code>try/catch/finally</code>; <code>ExecuteScalar</code> cambiado por <code>ExecuteReader</code> (<code>BD.LeerValor</code>); <code>VisErrors</code>; bucles solo <code>for</code>/<code>while</code> sin <code>foreach</code> ni salidas forzadas. En la revisión general del 26/11 lo repasamos otra vez contra el proyecto de clase: API en .NET 10 con un solo <code>return</code> por método, sin <code>[FromBody]</code>, lectura por nombre de columna y constantes en mayúsculas; en el escritorio, formularios <code>FormXxx</code>, cliente HTTP que decide por el <code>HttpStatusCode</code>, llaves siempre, <code>Dispose()</code> a mano en vez de <code>using</code>, pantallas como <code>Form</code> y login con el diseñador; en el móvil, medidas, colores y textos en recursos. Lo que no sale en los vídeos lleva el comentario obligatorio y debajo su <code>// Por qué:</code>.</p>',
      claves: ['Tarea T51 y revisión general del 26/11', 'ADO.NET como en clase', 'Bucles sin foreach/break', 'Comentario + Por qué en lo externo'],
      r: [{ a: 'docs/PROYECTADA_comparacion_con_clase.md', b: 'Estado: todo aplicado' }] },

    { id: 'ab-cla-02', area: 'clase', nivel: 2,
      p: '¿Por qué no usáis foreach ni break dentro de los bucles?',
      resp: '<p><code>foreach</code> no sale en el vídeo «M06 P2 03 Instrucciones de flujo» (solo <code>for</code>, <code>while</code> y <code>do-while</code>), y los profesores consideran mala práctica salir de un bucle forzándolo con <code>break</code>, <code>continue</code> o un <code>return</code> dentro. Usamos <code>for (int i = 0; i &lt; lista.Count; i++)</code> y, cuando hay que parar antes, una variable de control en la condición: <code>while (i &lt; lista.Count &amp;&amp; !encontrado)</code>. El único break permitido es el del switch.</p>',
      claves: ['Lo visto en M06 P2 03', 'Variable de control', 'break del switch sí'],
      r: [{ a: A + 'Controllers/TareasController.cs', b: 'while (posicion < actuales.Count && !repetida)' }] },

    { id: 'ab-cla-03', area: 'clase', nivel: 3, trampa: true,
      p: 'Aquí usáis una lambda (opciones => …) en Program.cs. ¿No dijisteis que no usabais lambdas?',
      resp: '<p>Las lambdas solo están en <code>Program.cs</code>, en la configuración, y son <b>obligatorias</b>: <code>AddOpenApi</code> (para Scalar) y <code>AddJwtBearer</code> con sus eventos <code>OnChallenge</code> y <code>OnForbidden</code> (para devolver los 401 y 403 con <code>{ error, mensaje }</code>) solo se pueden configurar así en ASP.NET Core. Llevan el comentario de «información externa» y su <code>// Por qué:</code>. Los controladores y las clases de datos no usan lambdas ni LINQ.</p>',
      claves: ['Solo en Program.cs', 'Obligatorias para OpenAPI y JWT', 'Están comentadas', 'Ninguna en controladores'],
      r: [{ a: A + 'Program.cs', b: 'Las lambdas (opciones => ..., OnChallenge y OnForbidden con su Task) son la forma obligatoria' }] },

    // ---------- Equipo ----------
    { id: 'ab-eq-01', area: 'equipo', nivel: 1,
      p: '¿Cómo os habéis organizado como equipo?',
      resp: '<p>Cada uno lleva una parte y tiene su rama: Borja la API y la base de datos (<code>dev-borja</code>), Miguel el escritorio (<code>dev-miguel</code>) y Sergi el móvil (<code>dev-sergi</code>). Nadie hace commit en <code>main</code>: se integra por Pull Request. Las tareas (T01–T55) están en Airtable con estado, fechas y horas, en sprints de dos semanas; la documentación de cada tarea está en Notion; el diseño en Figma. Los commits empiezan por el código de la tarea («T51: …»).</p>',
      claves: ['Una rama por persona', 'PR a main', 'Airtable para tareas y sprints', 'Notion para documentación', 'Commits Txx'],
      rep: ['¿Cómo resolvéis un conflicto de Git?', '¿Cómo repartisteis las horas?'] },

    { id: 'ab-eq-02', area: 'equipo', nivel: 2,
      p: '¿Qué hacéis si al integrar sale un conflicto de Git?',
      resp: '<p>Según nuestra guía: antes de la PR cada uno trae <code>main</code> a su rama y los conflictos se arreglan <b>en su propia rama</b>, no en main. Se abren los archivos marcados, se elige qué queda entre <code>&lt;&lt;&lt;&lt;&lt;&lt;&lt;</code> y <code>&gt;&gt;&gt;&gt;&gt;&gt;&gt;</code>, se compila y se prueba, y luego se hace commit y la PR. Como cada uno trabaja en una carpeta distinta (api, desktop, mobile), los conflictos son raros.</p>',
      claves: ['Se resuelven en la rama propia', 'Traer main antes de la PR', 'Compilar y probar', 'Carpetas separadas'],
      r: [{ a: 'GUIA_GIT.md', b: 'Si sale un conflicto' }] },

    // ---------- Identidad ----------
    { id: 'ab-dis-01', area: 'diseno', nivel: 1,
      p: 'Explica la identidad visual de Proyectada y dónde se aplica.',
      resp: '<p>Manual de identidad en Figma: <b>Azul Proyecta #3D5AFE</b> (principal), Tinta #0B0B0B, Nube #F4F5FA, <b>Ámbar Impulso #FFB547</b> (acento) y Grafito #5B6270. Tipografías <b>Montserrat</b> (títulos) e <b>Inter</b> (texto). Eslogan «Organiza. Colabora. Entrega.». Cada estado tiene color: Por hacer gris, En progreso ámbar, En revisión violeta, Hecho verde y Bloqueada rojo. En el escritorio todo sale de la clase <code>Theme</code>; en el móvil, de <code>colors.xml</code> y las fuentes de <code>res/font</code>.</p>',
      claves: ['Colores principales', 'Tipografías', 'Colores de estado', 'Theme en escritorio / colors.xml en móvil'],
      r: [{ a: D + 'UI/Theme.cs', b: 'Colores y tipografías del Manual de identidad' }] }
  ];
})();
