using System.ComponentModel.DataAnnotations;

namespace Prova2.Shared;

public class LoginRequest
{
    [Required(ErrorMessage = "Informe o usuário.")]
    [Display(Name = "Usuário")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class UsuarioDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Status { get; set; }
}

public class UsuarioCreateRequest
{
    [Required(ErrorMessage = "Informe o nome do usuário.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "A senha deve ter de 4 a 100 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    public bool Status { get; set; } = true;
}

public class UsuarioUpdateRequest
{
    [Required(ErrorMessage = "Informe o nome do usuário.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 4, ErrorMessage = "A senha deve ter de 4 a 100 caracteres.")]
    public string? Senha { get; set; }

    public bool Status { get; set; }
}

public class ProdutoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double Preco { get; set; }
    public bool Status { get; set; }

    public int IdUsuarioCadastro { get; set; }
    public string NomeUsuarioCadastro { get; set; } = string.Empty;

    public int IdUsuarioUpdate { get; set; }
    public string NomeUsuarioUpdate { get; set; } = string.Empty;
}

public class ProdutoRequest
{
    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Range(0.0, 1000000000.0, ErrorMessage = "Informe um preço válido (maior ou igual a zero).")]
    [Display(Name = "Preço")]
    public double Preco { get; set; }

    [Display(Name = "Ativo")]
    public bool Status { get; set; } = true;
}
