using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command.Negocio
{
    public class Book
    {
        public string Name { get; set; }
        public Author[] Authors { get; set; }
        public double Price { get; set; }
        public int Qty { get; set; } = 0;
        public Book(string name, Author[] author, double price)
        {
            Name = name;
            Authors = author;
            Price = price;
        }

        public Book(string name, Author[] authors, double price, int qty)
            : this(name, authors, price)
        {
            Qty = qty;
        }
        public string GetName() => Name;
        public Author[] GetAuthors() => Authors;
        public double GetPrice() => Price;
        public void SetPrice(double price) => Price = price;
        public int GetQty() => Qty;
        public void SetQty(int qty) => Qty = qty;

        public string GetAuthorNames()
        {
            return string.Join(",", Authors.Select(a => a.GetName()));
        }

        public override string ToString()
        {
            var authorsStr = string.Join(",", Authors.Select(a => a.ToString()));
            return $"Book[name={Name},authors={{{authorsStr}}},price={Price},qty={Qty}]";
        }
    }
}
