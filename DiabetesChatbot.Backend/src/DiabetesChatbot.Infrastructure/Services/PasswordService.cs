using System.Security.Cryptography;
using DiabetesChatbot.Application.Common.Interfaces;

namespace DiabetesChatbot.Infrastructure.Services;

/// <summary>Hache les mots de passe avec PBKDF2. Format stocké : <c>PBKDF2$itérations$sel$hash</c>.</summary>
public class PasswordService : IPasswordService
{
    private const string Prefix = "PBKDF2";
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split('$');
        if (parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out var iterations))
            return false;

        var salt = Convert.FromBase64String(parts[2]);
        var expected = Convert.FromBase64String(parts[3]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        // Comparaison en temps constant, pour ne rien révéler par le temps de réponse.
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
