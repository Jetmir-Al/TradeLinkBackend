namespace TradeLinkBackend.Domain.Models.Auth;

public class PasswordResetToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public bool IsValid => UsedAt is null && ExpiresAt > DateTimeOffset.UtcNow;
}

