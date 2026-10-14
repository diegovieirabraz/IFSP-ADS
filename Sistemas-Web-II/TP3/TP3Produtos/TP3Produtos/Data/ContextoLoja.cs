using Microsoft.EntityFrameworkCore;
using TP3Produtos.Models;

namespace TP3Produtos.Data;

public class ContextoLoja : DbContext
{
    public ContextoLoja(DbContextOptions<ContextoLoja> opcoes) : base(opcoes) { }

    public DbSet<Produto> Produtos { get; set; } = null!;
}
