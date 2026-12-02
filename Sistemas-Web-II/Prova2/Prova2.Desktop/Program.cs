namespace Prova2.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK || login.Api is null)
            return;

        Application.Run(new UsuariosForm(login.Api, login.NomeLogado));
    }
}
