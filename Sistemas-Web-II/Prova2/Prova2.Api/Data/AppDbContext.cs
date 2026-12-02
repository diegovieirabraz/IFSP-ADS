using Microsoft.EntityFrameworkCore;
using Prova2.Api.Models;

namespace Prova2.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            e.Property(x => x.Senha).IsRequired().HasMaxLength(200);
            e.Property(x => x.Status).IsRequired();
            e.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<Produto>(e =>
        {
            e.ToTable("Produtos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Preco).IsRequired();   
            e.Property(x => x.Status).IsRequired();

            e.HasOne(x => x.UsuarioCadastro)
                .WithMany()
                .HasForeignKey(x => x.IdUsuarioCadastro)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.UsuarioUpdate)
                .WithMany()
                .HasForeignKey(x => x.IdUsuarioUpdate)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
