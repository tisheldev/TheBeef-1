using System.Security.Cryptography;
using System.Text;
using TheBeef.Interfaces;
namespace TheBeef.Utils;

public sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int SaltBytes = 16;     // 128-bit salt
    private const int KeyBytes  = 32;     // 256-bit key
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Alg = HashAlgorithmName.SHA256;

    // פורמט שמור: pbkdf2$iter=100000$alg=SHA256$<saltB64>$<hashB64>
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        Span<byte> salt = stackalloc byte[SaltBytes];
        RandomNumberGenerator.Fill(salt);

        var key = Rfc2898DeriveBytes.Pbkdf2(
            password, salt.ToArray(), Iterations, Alg, KeyBytes);

        return $"pbkdf2$iter={Iterations}$alg={Alg.Name}$" +
               $"{Convert.ToBase64String(salt)}$" +
               $"{Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string storedHash)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        ArgumentException.ThrowIfNullOrEmpty(storedHash);

        var parts = storedHash.Split('$');
        if (parts.Length != 5 || parts[0] != "pbkdf2") return false;

        var iterPart = parts[1].Split('=');
        var algPart  = parts[2].Split('=');
        if (iterPart.Length != 2 || algPart.Length != 2) return false;

        if (!int.TryParse(iterPart[1], out var iters)) return false;
        var algName = new HashAlgorithmName(algPart[1]);

        var salt = Convert.FromBase64String(parts[3]);
        var hash = Convert.FromBase64String(parts[4]);

        var computed = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, iters, algName, hash.Length);

        // השוואה בזמן קבוע
        return CryptographicOperations.FixedTimeEquals(computed, hash);
    }
}