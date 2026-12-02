using Prova2.Shared;

namespace Prova2.Desktop;

/// <summary>Janela para cadastrar um novo usuário ou editar um existente.</summary>
public class UsuarioEditForm : Form
{
    private readonly bool _novo;
    private readonly TextBox _txtNome = new() { Dock = DockStyle.Fill, MaxLength = 100 };
    private readonly TextBox _txtSenha = new() { Dock = DockStyle.Fill, MaxLength = 100, UseSystemPasswordChar = true };
    private readonly CheckBox _chkAtivo = new() { Text = "Ativo", Checked = true, Dock = DockStyle.Fill };
    private readonly Button _btnSalvar = new() { Text = "Salvar", Width = 90 };
    private readonly Button _btnCancelar = new() { Text = "Cancelar", Width = 90, DialogResult = DialogResult.Cancel };

    public string Nome => _txtNome.Text.Trim();

    /// <summary>Vazia na edição = manter a senha atual.</summary>
    public string Senha => _txtSenha.Text;

    public bool Ativo => _chkAtivo.Checked;

    /// <param name="usuario">null = novo usuário; senão, edita o usuário informado.</param>
    public UsuarioEditForm(UsuarioDto? usuario)
    {
        _novo = usuario is null;

        Text = _novo ? "Novo usuário" : "Editar usuário";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(380, 190);

        if (usuario is not null)
        {
            _txtNome.Text = usuario.Nome;
            _chkAtivo.Checked = usuario.Status;
        }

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

        layout.Controls.Add(CriarRotulo("Nome:"), 0, 0);
        layout.Controls.Add(_txtNome, 1, 0);
        layout.Controls.Add(CriarRotulo(_novo ? "Senha:" : "Nova senha:"), 0, 1);
        layout.Controls.Add(_txtSenha, 1, 1);
        layout.Controls.Add(_chkAtivo, 1, 2);

        var botoes = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        botoes.Controls.Add(_btnSalvar);
        botoes.Controls.Add(_btnCancelar);
        layout.Controls.Add(botoes, 1, 3);

        if (!_novo)
        {
            layout.Controls.Add(new Label
            {
                Text = "Deixe a senha em branco para mantê-la.",
                ForeColor = Color.DimGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 1, 4);
        }

        Controls.Add(layout);

        AcceptButton = _btnSalvar;
        CancelButton = _btnCancelar;
        _btnSalvar.Click += Salvar;
    }

    private static Label CriarRotulo(string texto) => new()
    {
        Text = texto,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private void Salvar(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Nome))
        {
            MessageBox.Show(this, "Informe o nome do usuário.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtNome.Focus();
            return;
        }

        var senhaInformada = !string.IsNullOrEmpty(Senha);

        if ((_novo || senhaInformada) && (Senha.Length < 4 || Senha.Length > 100))
        {
            MessageBox.Show(this, "A senha deve ter de 4 a 100 caracteres.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtSenha.Focus();
            return;
        }

        DialogResult = DialogResult.OK; // fecha a janela devolvendo OK
    }
}
