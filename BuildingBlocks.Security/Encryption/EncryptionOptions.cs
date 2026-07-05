namespace eSense.PlatformX.BuildingBlocks.Security.Encryption;

public sealed class EncryptionOptions
{
    public const string SectionName = "Encryption";

    /// <summary>
    /// AES-256 key. Must be exactly 32 bytes (256 bits) when UTF-8 encoded.
    /// </summary>
    public string Key { get; init; } = string.Empty;
}
