using System.Net;
using Microsoft.AspNetCore.Mvc;
using Prova2.Shared;
using Prova2.Web.Services;

namespace Prova2.Web.Controllers;

// Sem [AllowAnonymous]: a política padrão (Program.cs) já exige usuário logado.
[TypeFilter(typeof(ApiExceptionFilter))]
public class ProdutosController : Controller
{
    private readonly WebApiClient _api;

    public ProdutosController(WebApiClient api)
    {
        _api = api;
    }

    // GET /Produtos
    public async Task<IActionResult> Index()
    {
        try
        {
            var produtos = await _api.ListarProdutosAsync();
            return View(produtos);
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                                   (ex is ApiException api && api.StatusCode != HttpStatusCode.Unauthorized))
        {
            // Mostra o erro na própria lista (evita loop de redirecionamento).
            ViewBag.Erro = ex is ApiException
                ? ex.Message
                : "Não foi possível conectar à API. Verifique se ela está em execução.";
            return View(new List<ProdutoDto>());
        }
    }

    // GET /Produtos/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProdutoRequest());
    }

    // POST /Produtos/Create
    [HttpPost]
    public async Task<IActionResult> Create(ProdutoRequest model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _api.CriarProdutoAsync(model);
            TempData["Sucesso"] = "Produto cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex) when (ex.StatusCode != HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET /Produtos/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var produto = await _api.ObterProdutoAsync(id);

        ViewData["Id"] = id;
        return View(new ProdutoRequest
        {
            Nome = produto.Nome,
            Preco = produto.Preco,
            Status = produto.Status
        });
    }

    // POST /Produtos/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProdutoRequest model)
    {
        ViewData["Id"] = id;

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _api.AtualizarProdutoAsync(id, model);
            TempData["Sucesso"] = "Produto atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex) when (ex.StatusCode != HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // POST /Produtos/AlterarStatus/5  (botão Ativar / Inativar da lista)
    [HttpPost]
    public async Task<IActionResult> AlterarStatus(int id)
    {
        var produto = await _api.ObterProdutoAsync(id);

        await _api.AtualizarProdutoAsync(id, new ProdutoRequest
        {
            Nome = produto.Nome,
            Preco = produto.Preco,
            Status = !produto.Status
        });

        TempData["Sucesso"] = produto.Status
            ? $"Produto \"{produto.Nome}\" inativado."
            : $"Produto \"{produto.Nome}\" ativado.";

        return RedirectToAction(nameof(Index));
    }

    // GET /Produtos/Delete/5  (tela de confirmação)
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var produto = await _api.ObterProdutoAsync(id);
        return View(produto);
    }

    // POST /Produtos/Delete/5
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _api.ExcluirProdutoAsync(id);

        TempData["Sucesso"] = "Produto excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
