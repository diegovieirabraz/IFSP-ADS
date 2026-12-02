using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Prova2.Shared;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(HttpStatusCode statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class Prova2ApiClient
{
    private readonly HttpClient _http;

    public Prova2ApiClient(HttpClient http)
    {
        _http = http;
    }

    public string? Token { get; set; }

    protected virtual string? ObterToken() => Token;


    public Task<LoginResponse> LoginAsync(LoginRequest request) =>
        ObterAsync<LoginResponse>(HttpMethod.Post, "api/v1/auth/login", request);


    public Task<List<UsuarioDto>> ListarUsuariosAsync() =>
        ObterAsync<List<UsuarioDto>>(HttpMethod.Get, "api/v1/usuarios");

    public Task<UsuarioDto> CriarUsuarioAsync(UsuarioCreateRequest request) =>
        ObterAsync<UsuarioDto>(HttpMethod.Post, "api/v1/usuarios", request);

    public async Task AtualizarUsuarioAsync(int id, UsuarioUpdateRequest request)
    {
        using var resposta = await EnviarAsync(HttpMethod.Put, $"api/v1/usuarios/{id}", request);
    }

    public async Task ExcluirUsuarioAsync(int id)
    {
        using var resposta = await EnviarAsync(HttpMethod.Delete, $"api/v1/usuarios/{id}");
    }


    public Task<List<ProdutoDto>> ListarProdutosAsync() =>
        ObterAsync<List<ProdutoDto>>(HttpMethod.Get, "api/v1/produtos");

    public Task<ProdutoDto> ObterProdutoAsync(int id) =>
        ObterAsync<ProdutoDto>(HttpMethod.Get, $"api/v1/produtos/{id}");

    public Task<ProdutoDto> CriarProdutoAsync(ProdutoRequest request) =>
        ObterAsync<ProdutoDto>(HttpMethod.Post, "api/v1/produtos", request);

    public async Task AtualizarProdutoAsync(int id, ProdutoRequest request)
    {
        using var resposta = await EnviarAsync(HttpMethod.Put, $"api/v1/produtos/{id}", request);
    }

    public async Task ExcluirProdutoAsync(int id)
    {
        using var resposta = await EnviarAsync(HttpMethod.Delete, $"api/v1/produtos/{id}");
    }

    private async Task<T> ObterAsync<T>(HttpMethod metodo, string url, object? corpo = null)
    {
        using var resposta = await EnviarAsync(metodo, url, corpo);
        var valor = await resposta.Content.ReadFromJsonAsync<T>();
        return valor ?? throw new ApiException(HttpStatusCode.InternalServerError, "A API devolveu uma resposta vazia.");
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string url, object? corpo = null)
    {
        using var requisicao = new HttpRequestMessage(metodo, url);

        var token = ObterToken();
        if (!string.IsNullOrEmpty(token))
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (corpo is not null)
            requisicao.Content = JsonContent.Create(corpo, corpo.GetType());

        var resposta = await _http.SendAsync(requisicao);

        if (!resposta.IsSuccessStatusCode)
        {
            var status = resposta.StatusCode;
            var mensagem = await LerMensagemDeErroAsync(resposta);
            resposta.Dispose();
            throw new ApiException(status, mensagem);
        }

        return resposta;
    }

    private static async Task<string> LerMensagemDeErroAsync(HttpResponseMessage resposta)
    {
        try
        {
            var texto = await resposta.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(texto))
            {
                using var doc = JsonDocument.Parse(texto);
                var raiz = doc.RootElement;

                if (raiz.ValueKind == JsonValueKind.Object)
                {
                    if (raiz.TryGetProperty("errors", out var erros) && erros.ValueKind == JsonValueKind.Object)
                    {
                        var mensagens = new List<string>();
                        foreach (var campo in erros.EnumerateObject())
                        {
                            if (campo.Value.ValueKind != JsonValueKind.Array) continue;
                            foreach (var item in campo.Value.EnumerateArray())
                            {
                                var m = item.GetString();
                                if (!string.IsNullOrEmpty(m)) mensagens.Add(m);
                            }
                        }
                        if (mensagens.Count > 0) return string.Join(" ", mensagens);
                    }

                    if (raiz.TryGetProperty("detail", out var detalhe) && detalhe.ValueKind == JsonValueKind.String)
                        return detalhe.GetString() ?? string.Empty;

                    if (raiz.TryGetProperty("title", out var titulo) && titulo.ValueKind == JsonValueKind.String)
                        return titulo.GetString() ?? string.Empty;
                }
            }
        }
        catch (JsonException)
        {

        }

        return resposta.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Sessão expirada ou credenciais inválidas.",
            HttpStatusCode.NotFound => "Registro não encontrado.",
            _ => $"A API respondeu com erro {(int)resposta.StatusCode}."
        };
    }
}
