using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP3Produtos.Data;
using TP3Produtos.Models;

namespace TP3Produtos.Controllers;

public class ProdutosController : Controller
{
    private readonly ContextoLoja _contexto;

    public ProdutosController(ContextoLoja contexto)
    {
        _contexto = contexto;
    }

    public async Task<IActionResult> Index()
    {
        var produtos = await _contexto.Produtos.OrderBy(p => p.Nome).ToListAsync();
        return View(produtos);
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        var produto = await _contexto.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        return View(produto);
    }

    public IActionResult Criar()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Produto produto)
    {
        if (!ModelState.IsValid) return View(produto);

        _contexto.Produtos.Add(produto);
        await _contexto.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var produto = await _contexto.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        return View(produto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Produto produto)
    {
        if (id != produto.Id) return NotFound();
        if (!ModelState.IsValid) return View(produto);

        _contexto.Produtos.Update(produto);
        await _contexto.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Excluir(int id)
    {
        var produto = await _contexto.Produtos.FindAsync(id);
        if (produto == null) return NotFound();
        return View(produto);
    }

    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        var produto = await _contexto.Produtos.FindAsync(id);
        if (produto != null)
        {
            _contexto.Produtos.Remove(produto);
            await _contexto.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Erro()
    {
        return Content("Ocorreu um erro ao processar a requisição.");
    }
}
