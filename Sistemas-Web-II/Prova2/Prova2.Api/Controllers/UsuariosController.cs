using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prova2.Api.Data;
using Prova2.Api.Models;
using Prova2.Api.Services;
using Prova2.Shared;

namespace Prova2.Api.Controllers;

/// <summary>CRUD de usuários (usado pela aplicação Desktop).</summary>
[ApiController]
[Authorize]
[Route("api/v1/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsuariosController(AppDbContext db)
    {
        _db = db;
    }

    private static UsuarioDto ParaDto(Usuario u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Status = u.Status
    };

    // GET api/v1/usuarios
    [HttpGet]
    public async Task<ActionResult<List<UsuarioDto>>> Listar()
    {
        var usuarios = await _db.Usuarios.AsNoTracking().OrderBy(u => u.Nome).ToListAsync();
        return usuarios.Select(ParaDto).ToList();
    }

    // GET api/v1/usuarios/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDto>> Obter(int id)
    {
        var usuario = await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (usuario is null) return NotFound();

        return ParaDto(usuario);
    }

    // POST api/v1/usuarios
    [HttpPost]
    public async Task<ActionResult<UsuarioDto>> Criar([FromBody] UsuarioCreateRequest request)
    {
        var nome = request.Nome.Trim();

        if (await _db.Usuarios.AnyAsync(u => u.Nome == nome))
        {
            return Problem(
                title: "Nome já cadastrado",
                detail: "Já existe um usuário com esse nome.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var usuario = new Usuario
        {
            Nome = nome,
            Senha = PasswordHasher.Hash(request.Senha),
            Status = request.Status
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obter), new { id = usuario.Id }, ParaDto(usuario));
    }

    // PUT api/v1/usuarios/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] UsuarioUpdateRequest request)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        if (usuario is null) return NotFound();

        var nome = request.Nome.Trim();

        if (await _db.Usuarios.AnyAsync(u => u.Nome == nome && u.Id != id))
        {
            return Problem(
                title: "Nome já cadastrado",
                detail: "Já existe outro usuário com esse nome.",
                statusCode: StatusCodes.Status409Conflict);
        }

        if (id == User.GetUserId() && !request.Status)
        {
            return Problem(
                title: "Operação não permitida",
                detail: "Você não pode inativar o próprio usuário.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        usuario.Nome = nome;
        usuario.Status = request.Status;

        // Senha é opcional na edição: só troca se for informada.
        if (!string.IsNullOrWhiteSpace(request.Senha))
            usuario.Senha = PasswordHasher.Hash(request.Senha);

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/v1/usuarios/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        if (id == User.GetUserId())
        {
            return Problem(
                title: "Operação não permitida",
                detail: "Você não pode excluir o próprio usuário.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        if (usuario is null) return NotFound();

        // Quem já cadastrou/alterou produtos fica registrado neles; excluir quebraria o histórico.
        var temProdutos = await _db.Produtos.AnyAsync(p => p.IdUsuarioCadastro == id || p.IdUsuarioUpdate == id);
        if (temProdutos)
        {
            return Problem(
                title: "Usuário vinculado a produtos",
                detail: "Este usuário está vinculado a produtos e não pode ser excluído. Inative-o em vez de excluir.",
                statusCode: StatusCodes.Status409Conflict);
        }

        _db.Usuarios.Remove(usuario);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
