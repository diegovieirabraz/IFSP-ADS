using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prova2.Api.Data;
using Prova2.Api.Services;
using Prova2.Shared;

namespace Prova2.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var nome = request.Nome.Trim();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Nome == nome);

        if (usuario is null || !PasswordHasher.Verify(request.Senha, usuario.Senha))
        {
            return Problem(
                title: "Credenciais inválidas",
                detail: "Usuário ou senha inválidos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        if (!usuario.Status)
        {
            return Problem(
                title: "Usuário inativo",
                detail: "Este usuário está inativo e não tem acesso à aplicação.",
                statusCode: StatusCodes.Status403Forbidden);
        }

        var (token, expiraEm) = _tokens.Gerar(usuario);

        return new LoginResponse
        {
            Token = token,
            ExpiraEm = expiraEm,
            IdUsuario = usuario.Id,
            Nome = usuario.Nome
        };
    }
}
