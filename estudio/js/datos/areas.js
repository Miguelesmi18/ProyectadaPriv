// Ámbitos del proyecto. Cada pregunta lleva uno en su campo "area".
// Para añadir un ámbito nuevo basta con añadirlo aquí.
window.AREAS = [
  { id: 'general',    nombre: 'Proyecto y enunciados', color: '#3D5AFE', icono: '◎', descripcion: 'Qué es Proyectada, qué piden PROJ_01, 0486, 0489 y 0490 y cómo encaja todo.' },
  { id: 'bd',         nombre: 'Base de datos',         color: '#0EA5E9', icono: '▦', descripcion: 'SQL Server, las 9 tablas, las 2 vistas, claves, restricciones y datos de prueba.' },
  { id: 'api',        nombre: 'API REST',              color: '#22C55E', icono: '⇄', descripcion: 'ASP.NET Core con ADO.NET: controladores, endpoints, códigos HTTP y reglas de negocio.' },
  { id: 'seguridad',  nombre: 'Seguridad (0490)',      color: '#EF4444', icono: '⚿', descripcion: 'Roles, BCrypt, token JWT, contraseñas temporales y RSA (opcional).' },
  { id: 'escritorio', nombre: 'Escritorio WinForms',   color: '#8B5CF6', icono: '▣', descripcion: 'La app del ADMIN: HttpClient, formularios, BindingList, DataGridView, tablero y cronograma.' },
  { id: 'movil',      nombre: 'Móvil Kotlin',          color: '#FFB547', icono: '▯', descripcion: 'La app del técnico: idiomas, emulador, qué endpoints usa y qué pide el reto 0489.' },
  { id: 'clase',      nombre: 'Reglas de clase',       color: '#F97316', icono: '✎', descripcion: 'Lo que se enseña en los vídeos (M06 y 0486) y cómo lo cumple el código.' },
  { id: 'equipo',     nombre: 'Git y metodología',     color: '#64748B', icono: '⑂', descripcion: 'Ramas, Pull Requests, commits Txx, Airtable y Notion.' },
  { id: 'diseno',     nombre: 'Identidad y wireframe', color: '#EC4899', icono: '◐', descripcion: 'Manual de identidad corporativa, colores de estado y pantallas del Figma.' }
];
