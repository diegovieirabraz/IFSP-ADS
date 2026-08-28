using Command.Negocio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command.Repositorio
{
    public class BookRepositorioCSV : IBookRepository
    {
        private static readonly string filePath = "C:\\repos\\Command\\livros.csv";

        private List<Book> _todos;

        public BookRepositorioCSV()
        {
            _todos = new List<Book>();

            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            using (var file = File.OpenText(filePath))
            {
                while (!file.EndOfStream)
                {
                    var linha = file.ReadLine();
                    if (string.IsNullOrEmpty(linha)) continue;

                    // formato: nome;preco;qty;nome1|email1|genero1,nome2|email2|genero2
                    var campos = linha.Split(';');

                    var nome = campos[0];
                    var preco = Convert.ToDouble(campos[1], CultureInfo.InvariantCulture);
                    var qty = Convert.ToInt32(campos[2]);

                    var autoresBrutos = campos[3].Split(',');
                    var autores = autoresBrutos.Select(a =>
                    {
                        var dados = a.Split('|');
                        return new Author(dados[0], dados[1], dados[2][0]);
                    }).ToArray();

                    _todos.Add(new Book(nome, autores, preco, qty));
                }
            }
        }
        public IEnumerable<Book> Todos => _todos;
        public void Incluir(Book book)
        {
            _todos.Add(book);

            var autoresStr = string.Join(",", book.GetAuthors()
                .Select(a => $"{a.GetName()}|{a.GetEmail()}|{a.GetGender()}"));

            using (var file = File.AppendText(filePath))
            {
                file.WriteLine($"{book.GetName()};{book.GetPrice().ToString(CultureInfo.InvariantCulture)};{book.GetQty()};{autoresStr}");
            }
        }
    }
}
