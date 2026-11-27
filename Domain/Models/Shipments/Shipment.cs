using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Domain.Models.Shipments;

public class Shipment
{
    public Guid Id { get; set; }
    public string ShipmentNumber { get; set; } = string.Empty; 

    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public Guid BuyerTenantId { get; set; }
    public Tenant BuyerTenant { get; set; } = null!;

    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public string CarrierName { get; set; } = string.Empty; 
    public string TrackingNumber { get; set; } = string.Empty;
    public int PalletOrBoxCount { get; set; }
    public decimal TotalWeightKg { get; set; }
    public bool IsPartialShipment { get; set; }

    public ShipmentStatus Status { get; set; } = ShipmentStatus.Preparing;
    public DateTimeOffset? DispatchedAt { get; set; }
    public DateTimeOffset? EstimatedArrivalDate { get; set; }

    public DateTimeOffset? DeliveredAt { get; set; }
    public Guid? ReceivedByUserId { get; set; }
    public User? ReceivedByUser { get; set; }
    public string? ReceiverNameSnapshot { get; set; }
    public ReceivingCondition ReceivingCondition { get; set; } = ReceivingCondition.Pending;
    public string? ReceivingNotes { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<ShipmentItem> Items { get; set; } = new List<ShipmentItem>();
}
