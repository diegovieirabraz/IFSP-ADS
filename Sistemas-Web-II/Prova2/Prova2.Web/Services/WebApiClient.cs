using Prova2.Shared;

namespace Prova2.Web.Services;

/// <summary>
/// Cliente da API para o Site: o token JWT fica guardado no cookie de login
/// (claim "access_token") e é enviado automaticamente em cada chamada.
/// </summary>
public class WebApiClient : Prova2ApiClient
{
    private readonly IHttpContextAccessor _accessor;

    public WebApiClient(HttpClient http, IHttpContextAccessor accessor) : base(http)
    {
        _accessor = accessor;
    }

    protected override string? ObterToken() =>
        _accessor.HttpContext?.User.FindFirst("access_token")?.Value;
}
