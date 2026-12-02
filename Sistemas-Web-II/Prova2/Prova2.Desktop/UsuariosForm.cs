using System.ComponentModel;
using System.Net;
using Prova2.Shared;

namespace Prova2.Desktop;

public class UsuariosForm : Form
{
    private readonly Prova2ApiClient _api;

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false,
        BackgroundColor = SystemColors.Window
    };

    private readonly Button _btnNovo = new() { Text = "Novo", Width = 90, Height = 30 };
    private readonly Button _btnEditar = new() { Text = "Editar", Width = 90, Height = 30 };
    private readonly Button _btnExcluir = new() { Text = "Excluir", Width = 90, Height = 30 };
    private readonly Button _btnAtualizar = new() { Text = "Atualizar", Width = 90, Height = 30 };

    public UsuariosForm(Prova2ApiClient api, string nomeLogado)
    {
        _api = api;

        Text = $"Gestão de Usuários - logado como {nomeLogado}";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 420);
        MinimumSize = new Size(560, 320);

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(8, 8, 0, 0)
        };
        botoes.Controls.Add(_btnNovo);
        botoes.Controls.Add(_btnEditar);
        botoes.Controls.Add(_btnExcluir);
        botoes.Controls.Add(_btnAtualizar);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(botoes, 0, 0);
        layout.Controls.Add(_grid, 0, 1);

        Controls.Add(layout);

        _btnNovo.Click += async (_, _) => await ExecutarAsync(NovoAsync);
        _btnEditar.Click += async (_, _) => await ExecutarAsync(EditarAsync);
        _btnExcluir.Click += async (_, _) => await ExecutarAsync(ExcluirAsync);
        _btnAtualizar.Click += async (_, _) => await ExecutarAsync(CarregarAsync);
        _grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await ExecutarAsync(EditarAsync);
        };

        Shown += async (_, _) => await ExecutarAsync(CarregarAsync);
    }

    private UsuarioDto? Selecionado() => _grid.CurrentRow?.DataBoundItem as UsuarioDto;

    private async Task CarregarAsync()
    {
        var usuarios = await _api.ListarUsuariosAsync();
        _grid.DataSource = new BindingList<UsuarioDto>(usuarios);

        var colunaStatus = _grid.Columns["Status"];
        if (colunaStatus != null) colunaStatus.HeaderText = "Ativo";
    }

    private async Task NovoAsync()
    {
        using var janela = new UsuarioEditForm(null);
        if (janela.ShowDialog(this) != DialogResult.OK) return;

        await _api.CriarUsuarioAsync(new UsuarioCreateRequest
        {
            Nome = janela.Nome,
            Senha = janela.Senha,
            Status = janela.Ativo
        });

        await CarregarAsync();
    }

    private async Task EditarAsync()
    {
        var usuario = Selecionado();
        if (usuario is null)
        {
            MessageBox.Show(this, "Selecione um usuário na lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var janela = new UsuarioEditForm(usuario);
        if (janela.ShowDialog(this) != DialogResult.OK) return;

        await _api.AtualizarUsuarioAsync(usuario.Id, new UsuarioUpdateRequest
        {
            Nome = janela.Nome,
            Senha = string.IsNullOrEmpty(janela.Senha) ? null : janela.Senha, // null = mantém a senha
            Status = janela.Ativo
        });

        await CarregarAsync();
    }

    private async Task ExcluirAsync()
    {
        var usuario = Selecionado();
        if (usuario is null)
        {
            MessageBox.Show(this, "Selecione um usuário na lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmar = MessageBox.Show(this,
            $"Excluir o usuário \"{usuario.Nome}\"?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes) return;

        await _api.ExcluirUsuarioAsync(usuario.Id);
        await CarregarAsync();
    }

    private async Task ExecutarAsync(Func<Task> acao)
    {
        try
        {
            await acao();
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            MessageBox.Show(this, "Sua sessão expirou ou o usuário foi inativado. Faça login novamente.",
                "Sessão encerrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
        }
        catch (ApiException ex)
        {
            MessageBox.Show(this, ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
        {
            MessageBox.Show(this, "Não foi possível comunicar com a API. Verifique se ela está em execução.",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
