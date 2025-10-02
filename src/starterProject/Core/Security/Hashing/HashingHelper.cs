using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ArchForge.Core.Security.Hashing;
public static class HashingHelper
{
    private static readonly byte[] _key = Encoding.UTF8.GetBytes("merit_tt_1234567"); // 16 karakter (128 bit)

    /// <summary>
    /// Create a password hash and salt via HMACSHA512.
    /// </summary>
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using HMACSHA512 hmac = new();

        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    /// <summary>
    /// Verify a password hash and salt via HMACSHA512.
    /// </summary>
    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        using HMACSHA512 hmac = new(passwordSalt);

        byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(passwordHash);
    }

    /// <summary>
    /// Generate a random password containing upper/lowercase letters, numbers, and special characters.
    /// </summary>
    public static string GeneratePassword(int length = 8)
    {
        const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()-_=+[]{};:,.<>?";
        StringBuilder res = new();
        Random rnd = new();

        for (int i = 0; i < length; i++)
        {
            res.Append(validChars[rnd.Next(validChars.Length)]);
        }

        return res.ToString();
    }
    public static string Encrypt(string data)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = _key;
            aesAlg.GenerateIV();

            byte[] iv = aesAlg.IV;

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, aesAlg.CreateEncryptor(aesAlg.Key, iv), CryptoStreamMode.Write))
                using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(data);
                }

                byte[] cipherText = msEncrypt.ToArray();
                byte[] encryptedPayload = new byte[iv.Length + cipherText.Length];
                Buffer.BlockCopy(iv, 0, encryptedPayload, 0, iv.Length);
                Buffer.BlockCopy(cipherText, 0, encryptedPayload, iv.Length, cipherText.Length);

                string base64String = Convert.ToBase64String(encryptedPayload);
                return WebUtility.UrlEncode(base64String);
            }
        }
    }

    public static string Decrypt(string urlEncodedCipherText)
    {
        try
        {
            string base64CipherText = WebUtility.UrlDecode(urlEncodedCipherText);
            byte[] encryptedPayloadBytes = Convert.FromBase64String(base64CipherText);

            if (encryptedPayloadBytes.Length < 16)
            {
                throw new CryptographicException("Invalid encrypted data format.");
            }
            byte[] iv = new byte[16];
            byte[] cipherTextBytes = new byte[encryptedPayloadBytes.Length - 16];
            Buffer.BlockCopy(encryptedPayloadBytes, 0, iv, 0, 16);
            Buffer.BlockCopy(encryptedPayloadBytes, 16, cipherTextBytes, 0, cipherTextBytes.Length);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = _key;
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipherTextBytes))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}

