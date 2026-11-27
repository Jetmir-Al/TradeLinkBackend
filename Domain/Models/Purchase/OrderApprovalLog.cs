using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Domain.Models.Purchase;

public class OrderApprovalLog
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public Guid ActionByUserId { get; set; }
    public User ActionByUser { get; set; } = null!;

    public ApprovalAction Action { get; set; }
    public string? Comment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
