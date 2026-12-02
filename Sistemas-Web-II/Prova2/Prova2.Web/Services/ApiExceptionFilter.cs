using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Prova2.Shared;

namespace Prova2.Web.Services;

/// <summary>
/// Trata erros de chamadas à API em todas as telas de produto:
///  - 401 (token expirado/usuário inativado): encerra a sessão e volta para o login;
///  - demais erros: mostra a mensagem e volta para a lista.
/// </summary>
public class ApiExceptionFilter : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is ApiException api && api.StatusCode == HttpStatusCode.Unauthorized)
        {
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            context.Result = new RedirectToActionResult("Login", "Conta", null);
            context.ExceptionHandled = true;
            return;
        }

        string? mensagem = null;

        if (context.Exception is ApiException erroApi)
            mensagem = erroApi.Message;
        else if (context.Exception is HttpRequestException || context.Exception is TaskCanceledException)
            mensagem = "Não foi possível conectar à API. Verifique se ela está em execução.";

        if (mensagem is not null)
        {
            // Guarda a mensagem no TempData para a tela de lista exibir após o redirecionamento.
            var fabrica = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>();
            var tempData = fabrica.GetTempData(context.HttpContext);
            tempData["Erro"] = mensagem;
            tempData.Save();

            context.Result = new RedirectToActionResult("Index", "Produtos", null);
            context.ExceptionHandled = true;
        }
    }
}
