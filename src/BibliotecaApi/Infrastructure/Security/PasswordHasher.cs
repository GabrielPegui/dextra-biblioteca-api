using System.Security.Cryptography;
using System.Text;

namespace BibliotecaApi.Infrastructure.Security;

public static class PasswordHasher
{
    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("DextraBibliotecaSalt2026");

    public static string Hash(string password) => Convert.ToBase64String(
        Rfc2898DeriveBytes.Pbkdf2(password, Salt, 100_000, HashAlgorithmName.SHA256, 32));

    public static bool Verify(string password, string hash) =>
        CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(Hash(password)),
            Convert.FromBase64String(hash));
}
