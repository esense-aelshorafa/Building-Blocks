using eSense.PlatformX.BuildingBlocks.Common.Guards;

namespace eSense.PlatformX.BuildingBlocks.Security.Hashing;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        Guard.Against.NullOrWhiteSpace(password, nameof(password));
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string hash)
    {
        Guard.Against.NullOrWhiteSpace(password, nameof(password));
        Guard.Against.NullOrWhiteSpace(hash, nameof(hash));

        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
