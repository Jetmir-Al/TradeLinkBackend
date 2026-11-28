using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Domain.Models.Billing;

public class Invoice
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public Guid BuyerTenantId { get; set; }
    public Tenant BuyerTenant { get; set; } = null!;

    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public DateTimeOffset IssueDate { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset DueDate { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Open;

    public string? WireReferenceNumber { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
}
