using Microsoft.EntityFrameworkCore;
using TP3Produtos.Data;

//Dupla: Bianca Fonseca Dantas Ribeiro - CB3025683
//Diego Vieira Braz - CB3029719
var construtor = WebApplication.CreateBuilder(args);

construtor.Services.AddControllersWithViews(opcoes =>
{
    var mensagens = opcoes.ModelBindingMessageProvider;

    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) =>
        $"O valor '{valor}' não é válido para {campo}. Digite apenas números.");
    mensagens.SetValueMustBeANumberAccessor(campo =>
        $"O campo {campo} deve ser um número.");
    mensagens.SetValueIsInvalidAccessor(valor =>
        $"O valor '{valor}' não é válido.");
    mensagens.SetMissingBindRequiredValueAccessor(campo =>
        $"Informe o campo {campo}.");
    mensagens.SetValueMustNotBeNullAccessor(valor =>
        "Preencha este campo.");
});
construtor.Services.AddDbContext<ContextoLoja>(opcoes =>
    opcoes.UseSqlite(construtor.Configuration.GetConnectionString("Padrao")));

var aplicacao = construtor.Build();

using (var escopo = aplicacao.Services.CreateScope())
{
    escopo.ServiceProvider.GetRequiredService<ContextoLoja>().Database.EnsureCreated();
}

if (!aplicacao.Environment.IsDevelopment())
{
    aplicacao.UseExceptionHandler("/Produtos/Erro");
}

aplicacao.UseStaticFiles();
aplicacao.UseRouting();

aplicacao.MapControllerRoute(
    name: "padrao",
    pattern: "{controller=Produtos}/{action=Index}/{id?}");

aplicacao.Run();
