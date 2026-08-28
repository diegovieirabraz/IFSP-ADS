using Microsoft.AspNetCore.Hosting;
using Command;
using Command.Testes;
using Command.Repositorio;
using Command.Negocio;

// Bianca Fonseca Dantas Ribeiro CB3025683 
// Diego Vieira Braz CB3029719
BookTeste.Executar();

IBookRepository repo = new BookRepositorioCSV();
var autor1 = new Author("Robert C. Martin", "robert@example.com", 'M');
var autor2 = new Author("Martin Fowler", "fowler@example.com", 'M');
var livro = new Book("Clean Code", new Author[] { autor1, autor2 }, 79.90, 15);
repo.Incluir(livro);
Console.WriteLine("\nLivro gravado no arquivo CSV.\n");


IWebHost host = new WebHostBuilder()
    .UseKestrel()
    .UseStartup<Startup>()
    .Build();

host.Run();