using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Prova2.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Proteção contra CSRF em todos os POSTs.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Mensagens de validação em português.
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Campo obrigatório.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
});

// ---------------------------------------------------------------- Comunicação com a API
builder.Services.AddHttpContextAccessor();

var apiBaseUrl = (builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5100/").TrimEnd('/') + "/";
builder.Services.AddHttpClient<WebApiClient>(cliente =>
{
    cliente.BaseAddress = new Uri(apiBaseUrl);
    cliente.Timeout = TimeSpan.FromSeconds(15);
});

// ---------------------------------------------------------------- Login por cookie
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Conta/Login";
        options.AccessDeniedPath = "/Conta/Login";
        options.Cookie.Name = "Prova2.Auth";
        options.Cookie.HttpOnly = true;
    });

// Política padrão: TODAS as páginas exigem usuário logado.
// Só o que tiver [AllowAnonymous] (a tela de login) fica liberado.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

// Cultura fixa en-US: o campo <input type="number"> sempre envia/recebe o decimal com PONTO
// (12.50). Na tela, os preços são formatados em pt-BR (R$ 12,50) de forma explícita.
var cultura = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new List<CultureInfo> { cultura },
    SupportedUICultures = new List<CultureInfo> { cultura }
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Produtos}/{action=Index}/{id?}");

app.Run();
