using Command.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command.Testes
{
    public class BookTeste
    {
        public static void Executar()
        {
            Console.WriteLine("===== TESTE DA CLASSE BOOK =====\n");

            var autor1 = new Author("Robert C. Martin", "robert@example.com", 'M');
            var autor2 = new Author("Martin Fowler", "fowler@example.com", 'M');

            var livro = new Book("Clean Code", new Author[] { autor1, autor2 }, 89.90, 10);

            Console.WriteLine("GetName(): " + livro.GetName());
            Console.WriteLine("GetPrice(): " + livro.GetPrice());
            Console.WriteLine("GetQty(): " + livro.GetQty());

            livro.SetPrice(79.90);
            Console.WriteLine("SetPrice(79.90) -> " + livro.GetPrice());

            livro.SetQty(15);
            Console.WriteLine("SetQty(15) -> " + livro.GetQty());

            foreach (var autor in livro.GetAuthors())
                Console.WriteLine("Autor: " + autor.ToString());

            Console.WriteLine("GetAuthorNames(): " + livro.GetAuthorNames());
            Console.WriteLine("ToString(): " + livro.ToString());
        }
    }
}
