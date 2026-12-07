# Reglas del Proyecto y Guía de Referencia: M06 Windows Forms y 0486 API con ADO.NET

Este documento constituye la guía de referencia oficial y las reglas del proyecto basadas de forma exclusiva en los contenidos impartidos en las fuentes audiovisuales y textuales de los módulos M06 (Windows Forms) y 0486 (ASP.NET Core API y ADO.NET). Todo el código que se desarrolle para este proyecto debe ceñirse strictly a las técnicas, sintaxis, clases y arquitecturas aquí expuestas.

---

## 1. Tecnologías y Versiones

A partir de los recursos lectivos del curso, se establecen las siguientes tecnologías, marcos de trabajo, versiones e IDEs autorizados:

*   **Lenguaje de Programación**: **C# (C-Sharp)** de Microsoft (Vídeos: *M06 P2 01 Variables, constantes y tipos*, *0486 03 01 API introducció*).
*   **Frameworks y Plataformas**:
    *   **Windows Forms (.NET Framework)**: Utilizado para el desarrollo de aplicaciones de escritorio con interfaz gráfica (Vídeo: *M06 P1 01 Crear proyecto*).
    *   **ASP.NET Core Web API**: Framework modular y multiplataforma utilizado para construir servicios web API RESTful basados en el patrón Modelo-Controlador (Vídeo: *0486 03 01 API introducció*).
*   **Versiones del Framework .NET**:
    *   **.NET Framework 4.7.2**: Versión seleccionada para proyectos de escritorio de Windows Forms (Vídeo: *M06 P1 01 Crear proyecto*).
    *   **.NET 8.0 (LTS)**: Versión de soporte a largo plazo utilizada para los proyectos de ASP.NET Core Web API (Vídeo: *0486 03 01 API introducció*).
*   **Entornos de Desarrollo Integrado (IDE)**:
    *   **Visual Studio 2019**: Entorno empleado en la creación de proyectos de Windows Forms (Vídeo: *M06 P1 01 Crear proyecto*).
    *   **Visual Studio Community 2022**: Entorno utilizado para el desarrollo y depuración de ASP.NET Core Web API (Vídeo: *0486 03 01 API introducció*).
*   **Plantillas de Proyecto Utilizadas**:
    *   `Aplicación de Windows Forms (.NET Framework)` en Visual Studio 2019 (Vídeo: *M06 P1 01 Crear proyecto*).
    *   `ASP.NET Core Web API` en Visual Studio 2022 (Vídeo: *0486 03 01 API introducció*).

---

## 2. Bibliotecas, Paquetes NuGet y Usings

### Paquetes NuGet
En los vídeos se especifica e instala de forma explícita la siguiente biblioteca externa mediante el administrador de paquetes NuGet:

*   **`Scalar.AspNetCore`**: Paquete NuGet instalado en proyectos Web API para generar documentación interactiva y la interfaz de pruebas del backend accesible desde el navegador web (Vídeo: *0486 02 02 Insert, delete i update a ADONET*).

Para el acceso a datos en SQL Server, se utiliza el proveedor ADO.NET:
*   **`System.Data.SqlClient`** / **`Microsoft.Data.SqlClient`**: Ensamblado de acceso a datos para SQL Server (Vídeos: *M06 P4 02 Conexión a ADO NET*, *0486 02 04 Control de errores a ADONET*).

### Directivas `using` Presentes en los Vídeos
A continuación se listan todas las directivas de espacio de nombres (`using`) que se emplean en las fuentes:

*   `using System;` (Vídeo: *M06 P2 01 Variables, constantes y tipos*)
*   `using System.Collections.Generic;` (Vídeo: *M06 P2 06 Listas y enlace a controles*)
*   `using System.ComponentModel;` (para el uso de `BindingList<T>`) (Vídeo: *M06 P2 06 Listas y enlace a controles*)
*   `using System.Data;` y `using System.Data.SqlClient;` (Vídeos: *M06 P4 02 Conexión a ADO NET*, *0486 02 04 Control de errores a ADONET*)
*   `using System.Windows.Forms;` (Vídeos de Windows Forms, ej. *M06 P1 01 Crear proyecto*)
*   `using Microsoft.AspNetCore.Mvc;` (Vídeos de API, ej. *0486 03 01 API introducció*)
*   Directivas de espacio de nombres del proyecto propio:
    *   `using [NombreProyecto].Models;` (ej. `using webappods;` o `using WindowsFormsApp.Models;`) para importar las clases de modelos y acceso a datos ubicadas en carpetas secundarias (Vídeos: *0486 02 02*, *M06 P4 02*).

---

## 3. Estructura del Proyecto

### Estructura en Proyectos ASP.NET Core Web API
La arquitectura de una solución de API Web en ASP.NET Core sigue la distribución de carpetas y archivos mostrada a continuación (Vídeos: *0486 03 01 API introducció*, *0486 02 02 Insert, delete i update a ADONET*):

```text
NombreSolucion/
├── Properties/
│   └── launchSettings.json       (Configura "launchBrowser": true y "launchUrl": "scalar/v1")
├── Controllers/
│   ├── CicleController.cs        (Controlador CRUD con ADO.NET)
│   ├── CicleListController.cs    (Controlador de prueba en memoria)
│   └── BDController.cs           (Controlador centralizado de errores de base de datos)
├── Models/
│   ├── Cicla.cs                  (Clase de entidad/modelo de datos)
│   ├── BD.cs                     (Clase de conexión estática a SQL Server)
│   └── CiclasBD.cs               (Clase de operaciones CRUD con ADO.NET en WinForms/API)
├── Program.cs                    (Configuración de servicios y pipeline con app.MapScalarApiReference())
└── [Proyecto].http               (Archivo HTTP para probar endpoints dentro de Visual Studio)
```

> **Nota sobre `appsettings.json`**: En los vídeos de la asignatura no se almacena ni se lee la cadena de conexión desde el archivo `appsettings.json`. La cadena de conexión se define directamente en código C# dentro de clases estáticas de acceso a datos (Vídeo: *M06 P4 02 Conexión a ADO NET*).

### Estructura en Proyectos Windows Forms (.NET Framework)
Los proyectos de escritorio se organizan del siguiente modo (Vídeos: *M06 P1 01 Crear proyecto*, *M06 P4 02 Conexión a ADO NET*):

```text
NombreSolucion/
├── NombreSolucion.sln            (Archivo de solución de Visual Studio)
└── NombreProyecto/
    ├── Program.cs                (Punto de entrada: contiene Main() y Application.Run(new Form1()))
    ├── Form1.cs                  (Formulario principal y código de eventos)
    ├── Form1.Designer.cs         (Código autogenerado por el diseñador)
    ├── FormNuevo.cs              (Formularios secundarios)
    └── Models/                   (Carpeta creada para organizar clases de datos y base de datos)
        ├── Alumno.cs             (Clase de datos de alumno)
        ├── Pokemon.cs            (Clase de datos para DataGridView)
        ├── BD.cs                 (Conexión estática SqlConnection)
        └── CiclasBD.cs           (Métodos de persistencia ADO.NET)
```

### Nomenclatura y Convenciones de Estilo
De acuerdo con lo observado en el código desarrollado en las lecciones:

*   **Clases**: Se nombran en `PascalCase`, alternando castellano, catalán e inglés según el caso (ejemplos: `CicleController`, `Cicla`, `Alumno`, `BD`, `CiclasBD`, `FormCicla`, `Pokemon`).
*   **Métodos**: Se nombran en `PascalCase` (ejemplos: `Insert`, `CalculatedEdad`, `RefrescarGrid`, `VisErrors`, `Get`, `Post`, `Put`, `Delete`).
*   **Variables y Parámetros**: Se nombran en `camelCase` (ejemplos: `cicla`, `siglas`, `nom`, `descripcion`, `activo`, `filas`, `result`, `reader`, `conexion`).
*   **Nombres de Campos y Propiedades en JSON/Base de Datos**: Se observa una mezcla entre catalán, castellano e inglés tanto en variables como en mensajes devueltos por la API (ejemplos: `misatja`, `cicla eliminat correctament`, `cicla afegit correctamente`, `modificat`, `notat`).

---

## 4. API (ASP.NET Core)

### Creación de Controladores
Los controladores se agregan en la carpeta `Controllers/` utilizando la plantilla de controlador en blanco o controlador con acciones de lectura y escritura. Heredan de la clase `Controller` o `ControllerBase` (Vídeos: *0486 03 01 API introducció*, *0486 02 02 Insert, delete i update a ADONET*).

Atributos de Clase Obligatorios:
*   `[ApiController]`: Declara que la clase es un controlador de API Web y habilita comportamientos automáticos como la validación de modelos.
*   `[Route("api/[controller]")]` o `[Route("api/ciclelist")]`: Define la ruta base HTTP. La notación `[controller]` toma el nombre de la clase omitiendo el sufijo `Controller`.

Atributos de Acción (Métodos HTTP):
*   `[HttpGet]`: Mapea peticiones HTTP GET para obtener todos los registros.
*   `[HttpGet("{index}")]` / `[HttpGet("{id}")]`: Mapea peticiones GET que reciben un parámetro en la URL.
*   `[HttpPost]`: Mapea peticiones HTTP POST para inserciones de datos.
*   `[HttpPut("{id}")]`: Mapea peticiones HTTP PUT para modificaciones.
*   `[HttpDelete("{id}")]`: Mapea peticiones HTTP DELETE para borrados.

### Tipos de Retorno y Respuestas HTTP
En los controladores se utiliza el tipo de retorno `ActionResult<T>` o `ActionResult` (Vídeos: *0486 03 01 API introducció*, *0486 02 02*). Las respuestas se devuelven mediante métodos auxiliares del framework que generan los códigos de estado HTTP correspondientes:

| Método Auxiliar | Código HTTP | Descripción y Uso en Vídeos |
| :--- | :--- | :--- |
| `Ok(objeto)` | **200 OK** | Operación exitosa. Devuelve el objeto o un tipo anónimo JSON con mensajes (ej. `Ok(new { misatja = "cicla eliminat correctament" })`). |
| `CreatedAtAction(...)` / `Created(...)` | **201 Created** | Inserción exitosa devuelta en peticiones POST indicando el recurso creado. |
| `BadRequest(objeto)` | **400 Bad Request** | Error de cliente o excepción SQL capturada (ej. en fallos de clave ajena o errores de BD). |
| `NotFound(objeto)` | **404 Not Found** | Recurso no encontrado (ej. si el ID buscado o borrado no existe en la base de datos o lista). |

### Definición de Modelos
Los modelos son clases C# tradicionales ubicadas en la carpeta `Models/` con auto-propiedades que incluyen `get` y `set` públicos (Vídeo: *0486 03 01 API introducció*):

```csharp
namespace webapp.Models
{
    public class Cicla
    {
        public int Id { get; set; }
        public string Siglas { get; set; }
        public string Nom { get; set; }
        public string Descripcion { get; set; }
        public bool Active { get; set; }
    }
}
```

### Configuración en `Program.cs` y Scalar
Para habilitar la documentación e interfaz interactiva de la API con Scalar, se configura `Program.cs` e introducen ajustes en `launchSettings.json` (Vídeo: *0486 02 02 Insert, delete i update a ADONET*):

En `Program.cs`:
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(); // Registra el endpoint de Scalar
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

En `Properties/launchSettings.json`:
```json
"launchBrowser": true,
"launchUrl": "scalar/v1"
```

> **Nota sobre CORS**: En los vídeos de las fuentes no se aborda la configuración de CORS en `Program.cs`. Por lo tanto: **No aparece en las fuentes**.

---

## 5. Acceso a Datos con ADO.NET

### Patrón General de Operaciones
El acceso a datos relacionales con SQL Server mediante ADO.NET en C# sigue de forma estricta las siguientes clases y patrones (Vídeos: *M06 P4 02 Conexión a ADO NET*, *0486 02 02*, *0486 02 03*):

1.  **Conexión (`SqlConnection`)**: Se crea la conexión a SQL Server pasando la cadena de conexión estándar (`Server=...;Database=...;User Id=...;Password=...;`).
2.  **Comando (`SqlCommand`)**: Se crea un objeto `SqlCommand` al que se le asigna el texto SQL y la propiedad `Connection`.
3.  **Parámetros SQL (`AddWithValue`)**: Para evitar inyecciones SQL y pasar parámetros de forma segura, se limpian primero los parámetros con `cmd.Parameters.Clear()` y se agregan con `cmd.Parameters.AddWithValue("@nombreParametro", valor)`. Los parámetros en SQL Server llevan el prefijo `@`.
4.  **Apertura y Cierre Manual de Conexión**: Se ejecuta `conexion.Open()` antes de la instrucción SQL y se cierra explícitamente en un bloque `finally` verificando si el estado de la conexión es abierto (`if (conexion.State == ConnectionState.Open) conexion.Close();`).
5.  **Ejecución de Sentencias de Modificación (INSERT, UPDATE, DELETE)**: Se ejecutan con el método `cmd.ExecuteNonQuery()`, el cual devuelve un entero (`int`) con el número de filas afectadas por la operación.
6.  **Ejecución de Consultas (SELECT)**: Se ejecutan con el método `cmd.ExecuteReader()`, devolviendo un objeto `SqlDataReader`. Se recorre mediante un bucle `while (reader.Read())` o una lectura individual `if (reader.Read())`.

> **Nota sobre `ExecuteScalar` y bloques `using` de conexión**:
> *   `ExecuteScalar`: No se enseña código de `ExecuteScalar` en los ejemplos de las fuentes (se utiliza `ExecuteNonQuery` para escrituras y `ExecuteReader` para lecturas). Por tanto, si no está en las fuentes: **No aparece en las fuentes**.
> *   Bloques `using (SqlConnection conn = ...)`: En las fuentes no se usa la sintaxis `using` para autodestruir conexiones, sino la apertura y cierre manual explícito en el bloque `finally`.

### Fragmentos de Código de Ejemplo por Operación (Extraídos de las Fuentes)

#### 1. Inserción de Datos (INSERT)
*(Fuente: Vídeos "M06 P4 02 Conexión a ADO NET" y "0486 02 02 Insert, delete i update a ADONET")*

```csharp
// Ejemplo de método de inserción con ADO.NET y SQL Server
public static void InsertCicla(string siglas, string nom, string descripcion, bool activo)
{
    // Creación y configuración de la conexión
    SqlConnection conexion = new SqlConnection("Server=192.168.56.10;Database=ABP;User Id=sa;Password=Informatica_2020;");
    
    // Creación del comando SQL con parámetros @
    SqlCommand cmd = new SqlCommand();
    cmd.Connection = conexion;
    cmd.CommandText = "INSERT INTO ciclas (siglas, nom, descripcion, active) VALUES (@siglas, @nom, @descripcion, @activo)";

    // Asignación de parámetros
    cmd.Parameters.Clear();
    cmd.Parameters.AddWithValue("@siglas", siglas);
    cmd.Parameters.AddWithValue("@nom", nom);
    cmd.Parameters.AddWithValue("@descripcion", descripcion);
    cmd.Parameters.AddWithValue("@activo", activo);

    try
    {
        conexion.Open();
        cmd.ExecuteNonQuery(); // Ejecuta sentencia sin retorno de filas
    }
    finally
    {
        if (conexion.State == ConnectionState.Open)
        {
            conexion.Close();
        }
    }
}
```

#### 2. Lectura de Datos (SELECT de Lista y Registro Único)
*(Fuente: Vídeo "0486 02 03 Selects ADONET")*

```csharp
// Obtener todos los registros en una lista de objetos mediante SqlDataReader
[HttpGet]
public ActionResult<List<Cicla>> GetCiclas()
{
    List<Cicla> lista = new List<Cicla>();
    SqlCommand cmd = new SqlCommand("SELECT id, siglas, nom, descripcion, active FROM ciclas", BD.conexion);

    try
    {
        BD.conexion.Open();
        SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Cicla c = new Cicla();
            c.Id = Convert.ToInt32(reader["id"]);
            c.Siglas = reader["siglas"].ToString();
            c.Nom = reader["nom"].ToString();
            c.Descripcion = reader["descripcion"].ToString();
            c.Active = Convert.ToBoolean(reader["active"]);

            lista.Add(c);
        }
        reader.Close();
        return Ok(lista);
    }
    finally
    {
        if (BD.conexion.State == ConnectionState.Open)
        {
            BD.conexion.Close();
        }
    }
}

// Obtener un único registro por ID
[HttpGet("{id}")]
public ActionResult<Cicla> GetCiclaById(int id)
{
    Cicla c = null;
    SqlCommand cmd = new SqlCommand("SELECT id, siglas, nom, descripcion, active FROM ciclas WHERE id = @id", BD.conexion);
    cmd.Parameters.Clear();
    cmd.Parameters.AddWithValue("@id", id);

    try
    {
        BD.conexion.Open();
        SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            c = new Cicla();
            c.Id = Convert.ToInt32(reader["id"]);
            c.Siglas = reader["siglas"].ToString();
            c.Nom = reader["nom"].ToString();
            c.Descripcion = reader["descripcion"].ToString();
            c.Active = Convert.ToBoolean(reader["active"]);
        }
        reader.Close();

        if (c == null)
        {
            return NotFound(new { misatja = "Cicla no trobat" });
        }

        return Ok(c);
    }
    finally
    {
        if (BD.conexion.State == ConnectionState.Open)
        {
            BD.conexion.Close();
        }
    }
}
```

#### 3. Modificación de Datos (UPDATE)
*(Fuente: Vídeo "0486 02 02 Insert, delete i update a ADONET")*

```csharp
[HttpPut("{id}")]
public ActionResult PutCicla(int id, [FromBody] Cicla cicla)
{
    SqlCommand cmd = new SqlCommand();
    cmd.Connection = BD.conexion;
    cmd.CommandText = "UPDATE ciclas SET siglas = @siglas, nom = @nom, descripcion = @descripcion, active = @active WHERE id = @id";

    cmd.Parameters.Clear();
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@siglas", cicla.Siglas);
    cmd.Parameters.AddWithValue("@nom", cicla.Nom);
    cmd.Parameters.AddWithValue("@descripcion", cicla.Descripcion);
    cmd.Parameters.AddWithValue("@active", cicla.Active);

    try
    {
        BD.conexion.Open();
        int filas = cmd.ExecuteNonQuery();

        if (filas == 0)
        {
            return NotFound(new { misatja = "No s'ha trobat el registre a modificar" });
        }

        return Ok(new { misatja = "modificat correctament" });
    }
    finally
    {
        if (BD.conexion.State == ConnectionState.Open)
        {
            BD.conexion.Close();
        }
    }
}
```

#### 4. Borrado de Datos (DELETE)
*(Fuente: Vídeo "0486 02 02 Insert, delete i update a ADONET")*

```csharp
[HttpDelete("{id}")]
public ActionResult DeleteCicla(int id)
{
    SqlCommand cmd = new SqlCommand("DELETE FROM ciclas WHERE id = @id", BD.conexion);
    cmd.Parameters.Clear();
    cmd.Parameters.AddWithValue("@id", id);

    try
    {
        BD.conexion.Open();
        int filas = cmd.ExecuteNonQuery();

        if (filas == 0)
        {
            return NotFound(new { misatja = "Cicla no trobat para esborrar" });
        }

        return Ok(new { misatja = "cicla eliminat correctament" });
    }
    finally
    {
        if (BD.conexion.State == ConnectionState.Open)
        {
            BD.conexion.Close();
        }
    }
}
```

---

## 6. Control de Errores

### Gestión Centralizada de Excepciones SQL
Para gestionar los errores de base de datos de manera uniforme en la API, se crea un controlador o clase estática de utilidades con un método especializado que evalúa el número de error de la excepción `SqlException` (Vídeo: *0486 02 04 Control de errores a ADONET*):

```csharp
using System.Data.SqlClient;

public static class BDController
{
    // Método que recibe la SqlException y devuelve un mensaje personalizado según ex.Number
    public static string VisErrors(SqlException ex)
    {
        string mensaje = "";
        switch (ex.Number)
        {
            case 2:
                mensaje = "No se puede conectar a la base de datos";
                break;
            case 547:
                mensaje = "El registro ya tiene datos relacionados";
                break;
            case 2627:
                mensaje = "Registro duplicado";
                break;
            default:
                mensaje = "Error de SQL Server número " + ex.Number + ": " + ex.Message;
                break;
        }
        return mensaje;
    }
}
```

### Aplicación del Control de Errores en Métodos del Controlador
En los métodos del controlador de la API se capturan las excepciones mediante `catch (SqlException ex)` y se retorna una respuesta `BadRequest` (HTTP 400) con el mensaje extraído (Vídeo: *0486 02 04 Control de errores a ADONET*):

```csharp
[HttpDelete("{id}")]
public ActionResult DeleteWithControl(int id)
{
    SqlCommand cmd = new SqlCommand("DELETE FROM ciclas WHERE id = @id", BD.conexion);
    cmd.Parameters.Clear();
    cmd.Parameters.AddWithValue("@id", id);

    try
    {
        BD.conexion.Open();
        int filas = cmd.ExecuteNonQuery();

        if (filas == 0)
        {
            return NotFound(new { misatja = "No se ha encontrado el registro" });
        }

        return Ok(new { misatja = "Eliminado correctamente" });
    }
    catch (SqlException ex)
    {
        // Se llama a la función de evaluación de errores SQL y se devuelve un Bad Request 400
        string errorMsg = BDController.VisErrors(ex);
        return BadRequest(new { misatja = errorMsg });
    }
    finally
    {
        // Cierre de seguridad obligado en el finally
        if (BD.conexion.State == System.Data.ConnectionState.Open)
        {
            BD.conexion.Close();
        }
    }
}
```

---

## 7. Windows Forms (C#)

En los módulos de Windows Forms se explican los componentes fundamentales de C# e interfaces gráficas:

### Conceptos Clave de C# en Windows Forms
1.  **Variables, Constantes y Conversiones**:
    *   Variables locales y globales a nivel de clase (Vídeo: *M06 P2 01 Variables, constantes y tipos*).
    *   Constantes declaradas con `const` y en mayúsculas (ej. `const int DIAS_SEMANA = 7;`).
    *   Conversiones implícitas y explícitas mediante Casting `(int)miFloat`, la clase `Convert` (`Convert.ToInt32()`), parsing `int.Parse()` y validación segura con `int.TryParse(string, out int resultado)`.
2.  **Arrays**:
    *   Unidimensionales: `int[] miArray = new int[4];` o inicialización directa con llaves `string[] datos = { "v1", "v2" };`.
    *   Multidimensionales: Uso de comas dentro de un único corchete `int[,] matriz = new int[5, 8];`. Acceso mediante `matriz[fila, columna]`. Indexación basada en 0 (Vídeo: *M06 P2 02 Arrays*).
3.  **Estructuras de Flujo**:
    *   Condicionales: `if`, `else if`, `else`, y `switch-case` con la instrucción `break` obligatoria en cada caso (Vídeo: *M06 P2 03 Instrucciones de flujo de programa*).
    *   Iterativas: Bucles `for`, `while` y `do-while`.
4.  **Programación de Eventos y MessageBox**:
    *   Generación automática de manejadores de eventos haciendo doble clic en controles del diseñador (ej. `btnAñadir_Click(object sender, EventArgs e)`).
    *   Diálogos de alerta con `MessageBox.Show("Mensaje", "Título", MessageBoxButtons.OK, MessageBoxIcon.Error)` (Vídeos: *M06 P2 04 Programación de eventos*, *M06 P2 06 Listas y enlace a controles*).
5.  **Clases, Propiedades y Métodos**:
    *   Propiedades auto-implementadas (`prop` -> `public int Id { get; set; }`) y propiedades completas con respaldos privados (`propfull`) (Vídeo: *M06 P2 05 Clases*).
    *   Sobrecarga de constructores y uso de `this` para referenciar la instancia actual.
6.  **Listas y Enlace de Datos a Controles (`BindingList<T>`)**:
    *   Para enlazar listas de objetos a un `ListBox` o `ComboBox`, se utiliza `BindingList<T>` de `System.ComponentModel` en lugar de una `List<T>` estándar, garantizando la actualización dinámica de la interfaz (Vídeo: *M06 P2 06 Listas y enlace a controles*).
    *   Configuración de enlace:
        *   `listBox.DataSource = listaBinding;`
        *   `listBox.DisplayMember = "Nombre";` (Nombre de la propiedad a mostrar en pantalla).
        *   `listBox.ValueMember = "Id";` (Nombre de la propiedad clave).
    *   Operaciones de lista: `.Add(objeto)`, `.Remove(objeto)`, `.Contains(objeto)`.
    *   Refresco modularizado mediante métodos auxiliares privados (ej. `RefrescarListBox()`).

#### Fragmento de Ejemplo: Enlace y Gestión de Lista de Objetos en WinForms
*(Fuente: Vídeo "M06 P2 06 Listas y enlace a controles")*

```csharp
using System;
using System.ComponentModel;
using System.Windows.Forms;

public partial class FormAlumnos : Form
{
    // Definición de lista enlazable dinámica
    private BindingList<Alumno> listaAlumnos = new BindingList<Alumno>();

    public FormAlumnos()
    {
        InitializeComponent();
    }

    private void btnAñadir_Click(object sender, EventArgs e)
    {
        int id;
        // Validar que el ID ingresado sea numérico
        if (!int.TryParse(txtId.Text, out id))
        {
            MessageBox.Show("Identificador incorrecto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Creación del objeto Alumno y asignación
        Alumno al = new Alumno();
        al.Id = id;
        al.Nombre = txtNombre.Text;
        al.FechaNacimiento = dtpFecha.Value;

        // Añadir a la lista enlazada
        listaAlumnos.Add(al);

        // Refrescar el control ListBox
        RefrescarGrid();
    }

    private void RefrescarGrid()
    {
        listBoxAlumnos.DataSource = null;
        listBoxAlumnos.DataSource = listaAlumnos;
        listBoxAlumnos.DisplayMember = "Nombre";
        listBoxAlumnos.ValueMember = "Id";
    }

    private void btnBorrar_Click(object sender, EventArgs e)
    {
        if (listBoxAlumnos.SelectedItem != null)
        {
            // Castear el objeto seleccionado a la clase Alumno
            Alumno al = (Alumno)listBoxAlumnos.SelectedItem;
            listaAlumnos.Remove(al);
            RefrescarGrid();
        }
    }
}
```

### DataGridView
El control `DataGridView` se utiliza para mostrar tablas de objetos completas (Vídeo: *M06 P2 07 DataGridView*):

*   **Enlace de datos**: `dataGridView1.DataSource = pokedex;`
*   **Desactivar autogeneración de columnas**: `dataGridView1.AutoGenerateColumns = false;`
*   **Mapeo manual de columnas**: Asignación del nombre de la propiedad del objeto a la propiedad `DataPropertyName` de cada columna.
*   **Modo de ajuste visual**: `column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;`
*   **Permisos de la cuadrícula**: Desactivar adición, edición y borrado directo visual desmarcando las casillas del diseñador.
*   **Obtención del objeto seleccionado**:
    ```csharp
    // Obtener la entidad vinculada a la fila seleccionada actualmente
    Pokemon seleccionado = (Pokemon)dataGridView1.SelectedRows[0].DataBoundItem;
    // O mediante CurrentRow:
    Pokemon actual = (Pokemon)dataGridView1.CurrentRow.DataBoundItem;
    ```

### Menús (`MenuStrip` y `ToolStrip`)
*(Fuente: Vídeo "M06 P1 04 Menús")*
*   `MenuStrip`: Permite desplegar opciones (`Archivo`, `Nuevo`, `Salir`), incluir iconos, separadores (tecla `-`) y atajos de teclado (`ShortcutKeys` como `Alt+F4`).
*   `ToolStrip`: Barra de herramientas con botones de iconos, separadores e información flotante (`Text` / ToolTip).
*   Cierre de ventana programado: `this.Close();`

### Comunicación entre Formularios
*(Fuente: Vídeo "M06 P1 05 Comunicar formularios")*
*   **Formulario No Modal** (permite interactuar con la ventana padre simultáneamente):
    ```csharp
    FormNuevo f = new FormNuevo();
    f.Show();
    ```
*   **Formulario Modal** (bloquea la ventana padre hasta cerrar la activa):
    ```csharp
    FormNuevo f = new FormNuevo();
    f.ShowDialog();
    ```
*   **Paso de datos entre formularios**: Se realiza mediante la declaración de constructores personalizados con parámetros en el formulario secundario:
    ```csharp
    // En el Formulario Secundario (FormNuevo.cs)
    private string datoRecibido;
    public FormNuevo(string dato)
    {
        InitializeComponent();
        this.datoRecibido = dato;
    }
    ```

### Consumo de API desde Formulario Windows Forms
En la fuente de texto *"Vídeo. GET DES D'UN FORMULARI"* se indica conceptualmente la realización de llamadas desde formularios a endpoints HTTP GET, POST y DELETE. Sin embargo, los fragmentos exactos de código C# (tales como el uso de `HttpClient` o librerías específicas de deserialización de JSON) no están desarrollados explícitamente en los textos del temario: **No aparece en las fuentes**.

---

## 8. Estilo de Código

De acuerdo con el código fuente mostrado a lo largo de las lecciones, las convenciones de estilo son:

*   **Idioma de Nombres**: Se acepta la combinación de términos en castellano, catalán e inglés en variables, métodos y mensajes al usuario (ejemplos en las fuentes: `cicla`, `nom`, `misatja`, `afegit`, `eliminat`, `modificat`, `cicle`, `insert`, `update`, `delete`, `alumno`, `pokédex`).
*   **Comentarios**: Uso de comentarios de una sola línea `//` y comentarios de bloque `/* ... */`.
*   **Indentación y Formato**: Formateo automático predeterminado de C# en Visual Studio.
*   **Uso de `async / await`**: **NO se utiliza en ningún vídeo de las fuentes**. Todos los métodos de controladores Web API y métodos de acceso a datos ADO.NET son estrictamente síncronos (ejemplo: `public ActionResult Get()`, `public static void Insert()`). Queda prohibido el uso de programación asíncrona sin comentar adecuadamente.

---

## 9. Lo Que NO Se Enseña (Lista de Cosas a Evitar)

Las siguientes tecnologías, bibliotecas, patrones y sintaxis son habituales en el desarrollo profesional con C# y .NET, pero **NO aparecen en las fuentes** de este notebook. Debe evitarse su inclusión excepto cuando sea estrictamente necesario, en cuyo caso se deberá aplicar la norma del apartado 10:

*   ❌ **Entity Framework / EF Core**: No aparece en las fuentes. Todo el acceso a datos debe realizarse exclusivamente con **ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)**.
*   ❌ **Dapper**: No aparece en las fuentes.
*   ❌ **Newtonsoft.Json (Json.NET)**: No aparece en las fuentes. La API devuelve objetos directos o tipos anónimos serializados automáticamente por el framework ASP.NET Core.
*   ❌ **Inyección de Dependencias Avanzada**: No aparece en las fuentes. El acceso a datos se realiza invocando métodos estáticos de clases como `BD` o `CiclasBD`.
*   ❌ **LINQ (`System.Linq`)**: No aparece en los vídeos de las fuentes. Las búsquedas y filtrados se programan con bucles tradicionales (`for`, `while`, `if`).
*   ❌ **`ExecuteScalar`**: No aparece en el código mostrado en los vídeos (se usan `ExecuteNonQuery` y `ExecuteReader`).
*   ❌ **Almacenamiento de Cadenas de Conexión en `appsettings.json`**: No aparece en las fuentes (se declaran en cadenas C# dentro de clases estáticas).
*   ❌ **Patrón `using (SqlConnection conn = ...)`**: No aparece en las fuentes (se emplea apertura y cierre explícito manual `.Open()` y `.Close()` en bloques `finally`).
*   ❌ **Programación Asíncrona (`async / await / Task`)**: No aparece en las fuentes.

---

## 10. Regla Obligatoria para el Proyecto

Cualquier código, biblioteca o técnica que NO aparezca en los vídeos debe llevar encima este comentario:
// Esta parte es de información externa que no sale en los vídeos
para distinguir lo que sigue el temario de lo que no.

---

## 11. Ampliaciones comprobadas en los vídeos originales (12/11/2026)

Revisando los vídeos de las webs de los módulos se han encontrado cosas que este resumen no recogía. Mandan sobre los apartados anteriores.

- 0486_00 · Introducció front-end (Windows Forms): https://sites.google.com/politecnics.barcelona/048600-introduccifront-endille/materials
- 0486_02 · Aplicacions Bases de dades relacionals (ADO.NET y acceso a la API desde Forms): https://sites.google.com/politecnics.barcelona/048602-aplicacions-bases-de-da/materials

### 11.1 Llamar a la API desde Windows Forms (0486_02 · «Accés a API des d'un client Forms»)

En el cliente de escritorio **sí se enseña `async` / `await`**: el apartado 8 vale para ADO.NET y la API, no para el cliente. El patrón del profesor:

- Una clase por recurso (`HttpClientCicle`) con `static HttpClient client = new HttpClient();` y un constructor estático que pone `BaseAddress` y la cabecera `Accept: application/json`.
- Métodos `public static async Task<T>`:
  - Lectura: `HttpResponseMessage response = await client.GetAsync(path);` y, si `response.IsSuccessStatusCode`, `response.Content.ReadFromJsonAsync<T>()` (`System.Net.Http.Json`).
  - Escritura: `PostAsJsonAsync`, `PutAsJsonAsync` y `DeleteAsync`, devolviendo el `HttpStatusCode`.
- En el formulario, manejadores `private async void boton_Click` con `try` / `catch (Exception ex)`:
  - Se compara el `HttpStatusCode` (`Created`, `OK`, `NoContent`, `NotFound`) y se avisa con `MessageBox.Show`.
  - En el `catch`: `MessageBox.Show("Error inesperat: " + ex.Message)`.
- Métodos auxiliares `CicleToForm(cicle)` y `FormToCicle()` para pasar datos entre el formulario y el objeto. Comentarios `/// <summary>` en los métodos.

### 11.2 Listas y DataGridView (0486_00 · M06 P2 06 y P2 07)

- `ListBox`: `lista.Add(obj)`, luego `DataSource`, `DisplayMember` y `ValueMember`. Para borrar, `(Alumno)listBox.SelectedItem` + `Remove` y un método `refrescarList()` que vuelve a enlazar.
- `DataGridView`:
  - Las columnas se crean **en el diseñador** («Editar columnas», con `DataPropertyName` y `(Name)`), con `AllowUserToAddRows` / `AllowUserToDeleteRows` = False.
  - En `Form_Load`: `AutoGenerateColumns = false;` y `DataSource = lista;`.
  - El objeto se recupera con `(T)dgv.CurrentRow.DataBoundItem`.

### 11.3 Bucles

- **`foreach` no sale en los vídeos.** En «M06 P2 03 Instrucciones de flujo» solo salen `switch`, `for`, `while` y `do-while`. Se usa `for (int i = 0; i < lista.Count; i++)`.
- **Nunca se sale de un bucle forzándolo** con `break`, `continue` o un `return` dentro del bucle: los profesores lo consideran mala práctica.
  - El bucle termina por su condición. Si hay que parar antes, se usa una variable de control: `bool encontrado = false; int i = 0; while (i < lista.Count && !encontrado) { ... i++; }`.
  - El `break` de cada `case` de un `switch` sí es obligatorio y no cuenta como salida de bucle.
