using System.Security.Claims;

namespace Prova2.Api.Services;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id do usuário logado, lido do token JWT (claim "sub").</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var valor = user.FindFirst("sub")?.Value;
        return int.TryParse(valor, out var id) ? id : 0;
    }
}
