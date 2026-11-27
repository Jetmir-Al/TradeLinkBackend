using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Domain.Models.Purchase;

public class PurchaseOrder
{
    public Guid Id { get; set; }
    public string PoNumber { get; set; } = string.Empty; 

    public Guid BuyerTenantId { get; set; }
    public Tenant BuyerTenant { get; set; } = null!;

    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public string? PoReference { get; set; } 
    public string ShippingAddressSnapshot { get; set; } = string.Empty;
    public PaymentTerms PaymentTerms { get; set; } = PaymentTerms.Net30;

    public decimal SubtotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FreightAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public Guid? SourceRfqRequestId { get; set; }
    public RfqRequest? SourceRfqRequest { get; set; }

    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
    public DateTimeOffset? ExpectedDeliveryDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<OrderApprovalLog> ApprovalLogs { get; set; } = new List<OrderApprovalLog>();
}
