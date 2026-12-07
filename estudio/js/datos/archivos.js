// Explicación corta de los archivos más importantes (sale encima del código en «Código»).
// clave = ruta del archivo · d = qué es · puntos = qué mirar · v = vídeo o enunciado relacionado
(function () {
  var A = 'api/Proyectada/Proyectada.Api/';
  var D = 'desktop/GestionProyectos.Desktop/GestionProyectos.Desktop/';
  var M = 'mobile/app/src/main/java/com/example/proyectadamobileapp/';

  window.ARCHIVOS = {};
  function poner(ruta, d, puntos, v) { window.ARCHIVOS[ruta] = { d: d, puntos: puntos || [], v: v || '' }; }

  poner('database/gestion_proyectos.sql', 'Script completo de la base gespro_dam01 (servidor del centro) v4.0: borra y crea nuestras 9 tablas y 2 vistas (no la base) y los datos de prueba.',
    ['Índice filtrado del email', 'subtarea con id_tarea UNIQUE', 'NO ACTION en tarea_dependencia y registro_horas', 'Vistas v_tareas_bloqueadas y v_resumen_proyecto'], 'Entrega DAM: «model relacional i script SQL amb els INSERT»');
  poner(A + 'Program.cs', 'Arranque de la API: conexión, datos del JWT, servicios, Scalar y el orden de los middleware.',
    ['BD.conexion desde appsettings.json (portabilidad)', 'AddJwtBearer con JwtBearerEvents: 401 SIN_SESION y 403 SIN_PERMISO con { error, mensaje }', 'UseAuthentication antes de UseAuthorization'], '0486 03 01 API introducció · 0486 02 02 (Scalar)');
  poner(A + 'Models/BD.cs', 'Conexión estática compartida y ayudas para leer y escribir valores con ADO.NET.',
    ['Abrir / Cerrar con un cerrojo (Monitor) para peticiones a la vez', 'LeerValor / LeerEntero en lugar de ExecuteScalar', 'Nulo → DBNull.Value', 'Fecha / LeerFecha con DateOnly'], 'M06 P4 02 Conexión a ADO.NET · 0486 02 03 Selects');
  poner(A + 'Controllers/BDController.cs', 'Traduce los errores de SQL Server (ex.Number) a mensajes entendibles.',
    ['2 y 53 sin conexión', '547 datos relacionados', '2627 y 2601 duplicado'], '0486 02 04 Control de errores a ADONET');
  poner(A + 'Controllers/AuthController.cs', 'Login (escritorio y móvil), «quién soy» y /health.',
    ['Mismo mensaje si el usuario no existe o la contraseña falla', 'TECNICO en ESCRITORIO → 403', 'Cliente MOVIL por defecto'], '0490 (usuarios y roles)');
  poner(A + 'Controllers/UsuariosController.cs', 'Alta, edición, baja (desactivar) y restablecer contraseña; tareas y horas de un usuario.',
    ['Política de contraseña', 'TECNICO_CON_PROYECTOS y PROPIO_USUARIO', 'DELETE = activo 0'], '0486: «Creació d\'usuaris»');
  poner(A + 'Controllers/ProyectosController.cs', 'Proyectos, miembros y el resumen de horas y costes.',
    ['Técnico: solo sus proyectos', 'Con horas → CANCELADO', 'Borrado en orden', 'Resumen: dinero solo para ADMIN'], '0486: «Definir projectes… data d\'inici i de fi»');
  poner(A + 'Controllers/TareasController.cs', 'Tareas, cambio de estado, subtarea, asignaciones, dependencias y horas de una tarea.',
    ['409 TAREA_BLOQUEADA', 'Asignar = INSERT o UPDATE', 'Dependencias: mismo proyecto, sin repetir y sin ciclos'], '0486: «Assignar usuaris a tasques» · extra subtasques');
  poner(A + 'Controllers/RegistrosHorasController.cs', 'Imputar, corregir y borrar horas. Solo técnicos y solo en sus tareas.',
    ['El usuario sale del token', 'Validar: > 0, ≤ 24, 2 decimales, no futuras'], '0489: «assignar hores dedicades… a cada tasca»');
  poner(A + 'Models/TareasBD.cs', 'Consultas de tareas que comparten varios controladores.',
    ['previas_sin_acabar → Bloqueada', 'reader.Close() antes de otra consulta', 'CreaCiclo (recorrido en anchura)'], '');
  poner(A + 'Models/ProyectosBD.cs', 'Consultas de proyectos y miembros.', ['Filtros opcionales con @x = 0', 'EsTecnicoActivo', 'Porcentaje'], '');
  poner(A + 'Models/TokenJwt.cs', 'Crea y valida el token JWT.', ['Claims: id, usuario, rol y cliente', 'HmacSha256', 'Validación de emisor, audiencia, caducidad y firma'], '0490');
  poner(A + 'Models/Contrasenas.cs', 'Política, hash BCrypt y contraseña temporal.', ['HashPassword(password, 11)', 'RandomNumberGenerator', 'Alfabeto sin caracteres confundibles'], '0490: BCrypt (opcional)');
  poner(A + 'Models/Sesion.cs', 'Lee los datos del token de quien hace la petición.', ['DesdeEscritorio', 'PuedeVerUsuario'], '');
  poner(A + 'Models/Constantes.cs', 'Roles, clientes y estados como constantes (const).', ['EsEstadoTarea, EsEstadoProyecto, EsPrioridad'], 'M06 P2 01 Variables y constantes');

  poner(D + 'Program.cs', 'Entrada del escritorio: login → ventana principal → y vuelta al login al cerrar sesión.', ['while con variable de control otraVez', 'ShowDialog del login'], 'M06 P1 05 Comunicar formularios');
  poner(D + 'Services/HttpClientApi.cs', 'HttpClient estático compartido y tratamiento de errores de la API.', ['Constructor estático', 'GuardarError lee { error, mensaje }', 'UltimoError, UltimoCodigo y UltimoCodigoApi', 'MensajeErrorInesperado si la API no responde'], '0486_02 Accés a API des d\'un client Forms');
  poner(D + 'Services/HttpClientAuth.cs', 'Login del escritorio y cabecera Bearer.', ['Cliente = ESCRITORIO', 'DefaultRequestHeaders.Authorization'], '0486_02');
  poner(D + 'Services/HttpClientProyectos.cs', 'Llamadas a la API de proyectos.', ['Lecturas devuelven el objeto', 'Escrituras devuelven HttpStatusCode'], '0486_02 (GetCicleAsync / PostCicleAsync)');
  poner(D + 'Services/HttpClientTareas.cs', 'Llamadas a la API de tareas, subtarea, responsables y dependencias.', ['PatchAsJsonAsync para el estado'], '0486_02');
  poner(D + 'Forms/FormLogin.cs', 'Pantalla de login (D01).', ['Recordarme guarda solo el usuario', 'async void Entrar'], '');
  poner(D + 'Forms/Dialogos/FormSubtarea.cs', 'Ventana de la subtarea hecha con el diseñador de Visual Studio.', ['partial class + InitializeComponent', 'Constructor con parámetro', 'DialogResult.OK'], 'M06 P1 01 Crear proyecto');
  poner(D + 'Forms/Dialogos/FormDependencia.cs', '«Añadir dependencia» con ListBox y BindingList.', ['DisplayMember / ValueMember', 'SelectedItem', 'RefrescarList'], 'M06 P2 06 Listas y enlace a controles');
  poner(D + 'Forms/Vistas/FormUsuarios.cs', 'Gestión de usuarios (D03) con DataGridView.', ['AutoGenerateColumns = false', 'DataBoundItem', 'CellPainting', 'USUARIOS_POR_PAGINA = 7'], 'M06 P2 07 DataGridView');
  poner(D + 'Forms/Vistas/FormTablero.cs', 'Tablero kanban (D06).', ['Arrastrar y soltar → PATCH estado', 'No se suelta en «Bloqueada»'], 'PROJ_01: control del flujo de trabajo');
  poner(D + 'Forms/Vistas/Diagrama.cs', 'El cronograma dibujado en OnPaint (D08).', ['Críticas con borde rojo', 'Fuera de fechas, discontinuo', 'Línea de hoy'], 'PROJ_01: cronogramas y tareas críticas');
  poner(D + 'Forms/Vistas/FormEstadisticas.cs', 'Estadísticas del proyecto (D09) y exportación a CSV.', ['DataGridView con DataPropertyName', 'Tareas por estado (GraficoEstados) contadas como en el tablero', 'CSV con «;»'], 'PROJ_01: anàlisi, estadístiques i facturació');
  poner(D + 'Forms/Vistas/FormPantalla.cs', 'Clase base de todas las pantallas: un Form metido en el panel de FormPrincipal.', ['TopLevel = false', 'virtual Task<bool> Cargar()', 'CargarConAvisos'], 'M06 P1 05 Comunicar formularios');
  poner(D + 'UI/Theme.cs', 'Colores y tipografías del manual de identidad.', ['Colores de estado', 'Montserrat / Inter con Segoe UI de reserva'], 'Manual d\'identitat corporativa');
  poner(M + 'activities/LoginActivity.kt', 'M02 · Inicio de sesión del móvil (cliente = MOVIL) y botones de idioma.', ['Login con Retrofit (POST /auth/login)', 'GestorSesion.guardar', 'Navegacion.abrirPrincipal según el rol'], '0489 · TheLibrary');
  poner(M + 'activities/TareasActivity.kt', 'M03 · Mis tareas (técnico) y M12 · Tareas (ADMIN, solo lectura).', ['RecyclerView + TareasAdapter', 'Filtros por estado', 'Llamadas una detrás de otra'], '0489: llistes amb RecyclerView');
  poner(M + 'activities/DetalleTareaActivity.kt', 'M04 · Detalle de tarea y M04b · tarea bloqueada.', ['PATCH estado y PUT subtarea', 'Bloqueada: solo «Por hacer»', 'registerForActivityResult al volver de M05'], '0489 · TheLibrary');
  poner(M + 'Idiomas.kt', 'Idioma de la app: el del dispositivo o el elegido en el login y el perfil.', ['setApplicationLocales', 'values, values-ca y values-en'], '0489: multiidioma');
  poner(M + 'GestorSesion.kt', 'Sesión guardada en la carpeta files (sesion.txt).', ['FileWriter / BufferedReader', 'Cabecera Authorization: Bearer'], '0489: dades en local a la carpeta files');
  poner(M + 'api/ApiGetMisTareas.kt', 'Ejemplo de llamada: una interfaz por llamada y su RetrofitGetMisTareasClient.', ['@GET con @Header y @Path', 'GsonConverterFactory'], '0489 · TheLibrary (Retrofit)');
})();
