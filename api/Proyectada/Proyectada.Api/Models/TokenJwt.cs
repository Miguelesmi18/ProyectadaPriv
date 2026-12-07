using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// Crea y comprueba el token JWT del login (módulo 0490).
// El token lleva el id, el nombre de usuario, el rol y el cliente (ESCRITORIO/MOVIL).
// Por qué: el enunciado 0490 pide roles con permisos distintos; el token lleva el rol y la API lo comprueba en cada petición.
public static class TokenJwt
{
    // Se rellenan en Program.cs con los datos de appsettings.json
    public static string Clave;
    public static string Emisor;
    public static int HorasValidez = 8;

    public static string Crear(int idUsuario, string nombreUsuario, string rol, string cliente, DateTime expira)
    {
        SymmetricSecurityKey llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Clave));
        SigningCredentials firma = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

        List<Claim> datos = new List<Claim>();
        datos.Add(new Claim(ClaimTypes.NameIdentifier, idUsuario.ToString()));
        datos.Add(new Claim(ClaimTypes.Name, nombreUsuario));
        datos.Add(new Claim(ClaimTypes.Role, rol));
        datos.Add(new Claim("cliente", cliente));

        JwtSecurityToken token = new JwtSecurityToken(Emisor, Emisor, datos, null, expira, firma);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // Reglas para aceptar un token: emisor correcto, no caducado y firmado con nuestra clave
    public static TokenValidationParameters ParametrosValidacion()
    {
        TokenValidationParameters p = new TokenValidationParameters();
        p.ValidateIssuer = true;
        p.ValidateAudience = true;
        p.ValidateLifetime = true;
        p.ValidateIssuerSigningKey = true;
        p.ValidIssuer = Emisor;
        p.ValidAudience = Emisor;
        p.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Clave));
        p.ClockSkew = TimeSpan.FromMinutes(1);
        return p;
    }
}
