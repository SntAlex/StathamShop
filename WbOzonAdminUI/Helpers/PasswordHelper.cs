using System.Security.Cryptography;

namespace WbOzonAdminUI.Helpers;

public static class PasswordHelper
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public static (string hashBase64, string saltBase64) HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        byte[] salt = new byte[SaltSize];
        rng.GetBytes(salt);

        using var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var key = derive.GetBytes(KeySize);

        return (Convert.ToBase64String(key), Convert.ToBase64String(salt));
    }

    public static bool VerifyPassword(string password, string storedHashBase64, string storedSaltBase64)
    {
        var salt = Convert.FromBase64String(storedSaltBase64);
        using var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var key = derive.GetBytes(KeySize);
        var hash = Convert.ToBase64String(key);
        return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(hash), Convert.FromBase64String(storedHashBase64));
    }
}