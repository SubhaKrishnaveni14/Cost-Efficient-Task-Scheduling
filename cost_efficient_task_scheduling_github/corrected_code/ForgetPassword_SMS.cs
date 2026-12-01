// SECURITY-SAFE password recovery placeholder.
// Do not send a user's password by SMS. Send a time-limited OTP/reset link instead.
// SMS provider credentials must be stored in secure configuration, never in source.
using System;
using System.Security.Cryptography;

public static class PasswordRecovery
{
    public static string GenerateOtp()
    {
        // 6-digit OTP; store only a hash and expiration time in the database.
        byte[] bytes = new byte[4];
        using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(bytes);
        int value = BitConverter.ToInt32(bytes, 0) & 0x7fffffff;
        return (100000 + (value % 900000)).ToString();
    }

    // TODO: persist OTP hash + expiry; send OTP through configured SMS provider;
    // rate-limit requests and verify OTP with constant-time comparison.
}
