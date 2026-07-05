using System.Security.Cryptography;
using System.Text;
using eSense.PlatformX.BuildingBlocks.Common.Guards;
using Microsoft.Extensions.Options;

namespace eSense.PlatformX.BuildingBlocks.Security.Encryption;

public sealed class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public AesEncryptionService(IOptions<EncryptionOptions> options)
    {
        var keyBytes = Encoding.UTF8.GetBytes(options.Value.Key);

        if (keyBytes.Length != 32)
            throw new InvalidOperationException(
                "Encryption key must be exactly 32 bytes (256 bits) when UTF-8 encoded.");

        _key = keyBytes;
    }

    /// <summary>
    /// Encrypts <paramref name="plainText"/> using AES-256-CBC.
    /// The returned Base64 string contains the 16-byte IV prepended to the ciphertext.
    /// </summary>
    public string Encrypt(string plainText)
    {
        Guard.Against.NullOrWhiteSpace(plainText, nameof(plainText));

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        // Prepend the 16-byte IV so it can be recovered during decryption.
        var result = new byte[aes.IV.Length + cipherBytes.Length];
        aes.IV.CopyTo(result, 0);
        cipherBytes.CopyTo(result, aes.IV.Length);

        return Convert.ToBase64String(result);
    }

    /// <summary>
    /// Decrypts a Base64-encoded ciphertext that was produced by <see cref="Encrypt"/>.
    /// </summary>
    public string Decrypt(string cipherText)
    {
        Guard.Against.NullOrWhiteSpace(cipherText, nameof(cipherText));

        var fullBytes = Convert.FromBase64String(cipherText);

        if (fullBytes.Length < 16)
            throw new ArgumentException("Cipher text is too short to contain a valid IV.", nameof(cipherText));

        var iv = fullBytes[..16];
        var cipherBytes = fullBytes[16..];

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

        return Encoding.UTF8.GetString(plainBytes);
    }
}
