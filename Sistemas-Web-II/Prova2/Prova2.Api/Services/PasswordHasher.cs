using System.Security.Cryptography;

namespace Prova2.Api.Services;

/// <summary>
/// Gera e confere hash de senha com PBKDF2 (formato: iteracoes.salt.hash, em Base64).
/// Assim a coluna Senha nunca guarda a senha em texto puro.
/// </summary>
public static class PasswordHasher
{
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;
    private const int Iteracoes = 100_000;

    public static string Hash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, Iteracoes, HashAlgorithmName.SHA256, TamanhoHash);
        return $"{Iteracoes}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string senha, string hashGuardado)
    {
        try
        {
            var partes = hashGuardado.Split('.');
            if (partes.Length != 3 || !int.TryParse(partes[0], out var iteracoes))
                return false;

            var salt = Convert.FromBase64String(partes[1]);
            var esperado = Convert.FromBase64String(partes[2]);
            var atual = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, esperado.Length);

            return CryptographicOperations.FixedTimeEquals(atual, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
