using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyectada.Api.Models;

namespace Proyectada.Api.Controllers;

// GET /api/roles (desplegable del alta de usuarios, D04). Solo ADMIN.
// Esta parte es de información externa que no sale en los vídeos
// ([Authorize] con roles del token JWT y respuestas Unauthorized, Conflict, NoContent y StatusCode(403),
// que forman parte del contrato de la API además de Ok, CreatedAtAction, BadRequest y NotFound de clase)
// Por qué: el enunciado 0490 pide roles con permisos distintos (el token lleva el rol), y los códigos los fija docs/api-endpoints.md para que los clientes decidan qué mostrar.
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ADMIN")]
public class RolesController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<RolDto>> Listar()
    {
        ActionResult<List<RolDto>> result = null;
        List<RolDto> lista = new List<RolDto>();
        try
        {
            BD.Abrir();
            SqlCommand cmd = new SqlCommand("SELECT id_rol, codigo, nombre FROM rol ORDER BY id_rol", BD.conexion);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                RolDto r = new RolDto();
                r.IdRol = Convert.ToInt32(reader["id_rol"]);
                r.Codigo = reader["codigo"].ToString();
                r.Nombre = reader["nombre"].ToString();
                lista.Add(r);
            }
            reader.Close();
            result = Ok(lista);
        }
        catch (SqlException ex)
        {
            result = BadRequest(new { error = "ERROR_BBDD", mensaje = BDController.VisErrors(ex) });
        }
        finally
        {
            BD.Cerrar();
        }
        return result;
    }
}
