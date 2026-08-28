using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Command.Repositorio;
using Command.Negocio;
using System.Threading.Tasks;
using System.Linq;

namespace Command
{
    public class Startup
    {
        private static Book _livro = new Book(
            "Clean Code",
            new[]
            {
                new Author("Robert C. Martin", "robert@example.com", 'M'),
                new Author("Martin Fowler", "fowler@example.com", 'M')
            },
            79.90, 15);

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRouting();
        }

        public void Configure(IApplicationBuilder app)
        {
            var builder = new RouteBuilder(app);

            builder.MapRoute("livro/nome", LivroNome);

            builder.MapRoute("livro/tostring", LivroToString);

            builder.MapRoute("livro/autores", LivroAutores);

            builder.MapRoute("livro/ApresentarLivro", ApresentarLivro);

            var rotas = builder.Build();
            app.UseRouter(rotas);
        }

        public Task LivroNome(HttpContext context)
        {
            return context.Response.WriteAsync(_livro.GetName());
        }

        public Task LivroToString(HttpContext context)
        {
            return context.Response.WriteAsync(_livro.ToString());
        }

        public Task LivroAutores(HttpContext context)
        {
            return context.Response.WriteAsync(_livro.GetAuthorNames());
        }

        public Task ApresentarLivro(HttpContext context)
        {
            var itens = string.Join("", _livro.GetAuthors().Select(a => $"<li>{a.GetName()}</li>"));

            string html = $@"
<!DOCTYPE html>
<html lang=""pt-br"">
<head><meta charset=""UTF-8""><title>Apresentar Livro</title></head>
<body>
    <h1>{_livro.GetName()}</h1>
    <h3>Autores:</h3>
    <ul>{itens}</ul>
</body>
</html>";

            context.Response.ContentType = "text/html; charset=utf-8";
            return context.Response.WriteAsync(html);
        }
    }
}