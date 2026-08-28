using Command.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command.Repositorio
{
    public interface IBookRepository
    {
        IEnumerable<Book> Todos { get; }
        void Incluir(Book book0);
    }
}
