using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Domain.Models.Notifications;

public class Notification
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    public Guid? UserId { get; set; }
    public User? User { get; set; }

    public NotificationCategory Category { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public bool? IsDeleted { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
