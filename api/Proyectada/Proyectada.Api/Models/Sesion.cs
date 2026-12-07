using System.Security.Claims;

namespace Proyectada.Api.Models;

// Esta parte es de información externa que no sale en los vídeos
// (ClaimsPrincipal: los datos del token JWT)
// Lee los datos que van dentro del token de quien hace la petición.
// En un controlador, "User" es el usuario del token.
// Por qué: el enunciado 0490 pide roles con permisos distintos; el token lleva el rol y la API lo comprueba en cada petición.
public static class Sesion
{
    public static int IdUsuario(ClaimsPrincipal user)
    {
        return Convert.ToInt32(user.FindFirst(ClaimTypes.NameIdentifier).Value);
    }

    public static string NombreUsuario(ClaimsPrincipal user)
    {
        return user.Identity.Name;
    }

    public static bool EsAdmin(ClaimsPrincipal user)
    {
        return user.IsInRole(Roles.ADMIN);
    }

    public static bool EsTecnico(ClaimsPrincipal user)
    {
        return user.IsInRole(Roles.TECNICO);
    }

    // ¿La petición viene de la aplicación de escritorio?
    public static bool DesdeEscritorio(ClaimsPrincipal user)
    {
        Claim cliente = user.FindFirst("cliente");
        return cliente != null && cliente.Value == Clientes.ESCRITORIO;
    }

    // El ADMIN puede ver a todos; el técnico solo a sí mismo
    public static bool PuedeVerUsuario(ClaimsPrincipal user, int idUsuario)
    {
        return EsAdmin(user) || idUsuario == IdUsuario(user);
    }
}
