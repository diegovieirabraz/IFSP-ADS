namespace Prova2.Api.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double Preco { get; set; }
    public bool Status { get; set; } = true;
    public int IdUsuarioCadastro { get; set; }
    public int IdUsuarioUpdate { get; set; }
    public Usuario UsuarioCadastro { get; set; } = null!;
    public Usuario UsuarioUpdate { get; set; } = null!;
}
