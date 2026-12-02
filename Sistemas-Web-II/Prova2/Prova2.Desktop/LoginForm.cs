using Prova2.Shared;

namespace Prova2.Desktop;

public class LoginForm : Form
{
    private readonly TextBox _txtUrl = new() { Text = "http://localhost:5100/", Dock = DockStyle.Fill };
    private readonly TextBox _txtNome = new() { Dock = DockStyle.Fill };
    private readonly TextBox _txtSenha = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
    private readonly Button _btnEntrar = new() { Text = "Entrar", Dock = DockStyle.Fill };
    private readonly Label _lblErro = new() { ForeColor = Color.Firebrick, Dock = DockStyle.Fill, AutoSize = false };

    public Prova2ApiClient? Api { get; private set; }

    public string NomeLogado { get; private set; } = string.Empty;

    public LoginForm()
    {
        Text = "Prova 2 - Gestão de Usuários";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(400, 220);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 5; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        layout.Controls.Add(CriarRotulo("API:"), 0, 0);
        layout.Controls.Add(_txtUrl, 1, 0);
        layout.Controls.Add(CriarRotulo("Usuário:"), 0, 1);
        layout.Controls.Add(_txtNome, 1, 1);
        layout.Controls.Add(CriarRotulo("Senha:"), 0, 2);
        layout.Controls.Add(_txtSenha, 1, 2);
        layout.Controls.Add(_btnEntrar, 1, 3);
        layout.Controls.Add(_lblErro, 1, 4);

        Controls.Add(layout);

        AcceptButton = _btnEntrar;
        _btnEntrar.Click += Entrar;
    }

    private static Label CriarRotulo(string texto) => new()
    {
        Text = texto,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private async void Entrar(object? sender, EventArgs e)
    {
        _lblErro.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(_txtNome.Text) || string.IsNullOrEmpty(_txtSenha.Text))
        {
            _lblErro.Text = "Informe usuário e senha.";
            return;
        }

        _btnEntrar.Enabled = false;
        try
        {
            var url = _txtUrl.Text.Trim();
            if (!url.EndsWith('/')) url += "/";

            var http = new HttpClient { BaseAddress = new Uri(url), Timeout = TimeSpan.FromSeconds(15) };
            var api = new Prova2ApiClient(http);

            var resposta = await api.LoginAsync(new LoginRequest
            {
                Nome = _txtNome.Text.Trim(),
                Senha = _txtSenha.Text
            });

            api.Token = resposta.Token;
            Api = api;
            NomeLogado = resposta.Nome;

            DialogResult = DialogResult.OK; // fecha a tela de login
        }
        catch (ApiException ex)
        {
            _lblErro.Text = ex.Message; // ex.: "Usuário ou senha inválidos." / "Usuário inativo..."
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is UriFormatException)
        {
            _lblErro.Text = "Não foi possível conectar à API. Verifique o endereço e se ela está em execução.";
        }
        finally
        {
            _btnEntrar.Enabled = true;
        }
    }
}
