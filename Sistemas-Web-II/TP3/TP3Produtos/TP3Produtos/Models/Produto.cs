using System.ComponentModel.DataAnnotations;

namespace TP3Produtos.Models;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    [Display(Name = "Descrição")]
    [Required(ErrorMessage = "Informe a descrição do produto.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; } = "";

    [Display(Name = "Preço")]
    [Range(0.01, 1000000, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Display(Name = "Quantidade em estoque")]
    [Range(0, 1000000, ErrorMessage = "A quantidade deve ser zero ou mais.")]
    public int QuantidadeEstoque { get; set; }
}
