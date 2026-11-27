using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Domain.Models.RFQ;

public class RfqRequest
{
    public Guid Id { get; set; }
    public string RfqNumber { get; set; } = string.Empty; // Unique, e.g., "RFQ-2026-1048"
    public string Subject { get; set; } = string.Empty;

    public Guid BuyerTenantId { get; set; }
    public Tenant BuyerTenant { get; set; } = null!;

    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public PaymentTerms RequestedPaymentTerms { get; set; } = PaymentTerms.Net30;
    public DateTimeOffset? DesiredDeliveryDate { get; set; }
    public DateTimeOffset ValidUntil { get; set; }

    public decimal TargetTotalAmount { get; set; }
    public decimal? QuotedTotalAmount { get; set; }
    public decimal? QuotedFreightAmount { get; set; }

    public string? BuyerNotes { get; set; }
    public string? SupplierNotes { get; set; }

    public RfqStatus Status { get; set; } = RfqStatus.OpenAwaitingQuote;

    public Guid? ConvertedPurchaseOrderId { get; set; }
    public PurchaseOrder? ConvertedPurchaseOrder { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<RfqItem> Items { get; set; } = new List<RfqItem>();
}
