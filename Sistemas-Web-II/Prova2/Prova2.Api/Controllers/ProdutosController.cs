using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prova2.Api.Data;
using Prova2.Api.Models;
using Prova2.Api.Services;
using Prova2.Shared;

namespace Prova2.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProdutosController(AppDbContext db)
    {
        _db = db;
    }

    private static readonly Expression<Func<Produto, ProdutoDto>> Projecao = p => new ProdutoDto
    {
        Id = p.Id,
        Nome = p.Nome,
        Preco = p.Preco,
        Status = p.Status,
        IdUsuarioCadastro = p.IdUsuarioCadastro,
        NomeUsuarioCadastro = p.UsuarioCadastro.Nome,
        IdUsuarioUpdate = p.IdUsuarioUpdate,
        NomeUsuarioUpdate = p.UsuarioUpdate.Nome
    };

    [HttpGet]
    public async Task<ActionResult<List<ProdutoDto>>> Listar([FromQuery] bool? ativo = null)
    {
        var consulta = _db.Produtos.AsNoTracking();

        if (ativo.HasValue)
            consulta = consulta.Where(p => p.Status == ativo.Value);

        return await consulta.OrderBy(p => p.Id).Select(Projecao).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoDto>> Obter(int id)
    {
        var produto = await _db.Produtos.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(Projecao)
            .FirstOrDefaultAsync();

        if (produto is null) return NotFound();

        return produto;
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> Criar([FromBody] ProdutoRequest request)
    {
        var idUsuario = User.GetUserId();

        var produto = new Produto
        {
            Nome = request.Nome.Trim(),
            Preco = request.Preco,
            Status = request.Status,
            IdUsuarioCadastro = idUsuario,   
            IdUsuarioUpdate = idUsuario      
        };

        _db.Produtos.Add(produto);
        await _db.SaveChangesAsync();

        var dto = await _db.Produtos.AsNoTracking()
            .Where(p => p.Id == produto.Id)
            .Select(Projecao)
            .FirstAsync();

        return CreatedAtAction(nameof(Obter), new { id = produto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoRequest request)
    {
        var produto = await _db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return NotFound();

        produto.Nome = request.Nome.Trim();
        produto.Preco = request.Preco;
        produto.Status = request.Status;          
        produto.IdUsuarioUpdate = User.GetUserId(); 

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var produto = await _db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null) return NotFound();

        _db.Produtos.Remove(produto);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
