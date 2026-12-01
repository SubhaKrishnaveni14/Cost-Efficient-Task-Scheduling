// Password hashing utility (modernized from the PDF's hashing helper).
// This is for passwords only; use ASP.NET Identity when available.
using System;
using System.Security.Cryptography;

public static class Helper
{
    public static string HashPassword(string password)
    {
        if (password == null) throw new ArgumentNullException(nameof(password));
        byte[] salt = new byte[16];
        using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(salt);
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000,
            HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(32);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }
    }

    public static bool VerifyPassword(string password, string storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue)) return false;
        string[] parts = storedValue.Split('.');
        if (parts.Length != 2) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000,
                HashAlgorithmName.SHA256))
            {
                byte[] actual = pbkdf2.GetBytes(expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
        }
        catch (FormatException) { return false; }
    }
}

// The complete ACO optimization logic was not recoverable from the supplied PDF.
// This file only reconstructs the password-hashing helper; it is not the ACO algorithm.
