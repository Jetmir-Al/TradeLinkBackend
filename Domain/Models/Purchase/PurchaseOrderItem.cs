using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Domain.Models.Purchase;

public class PurchaseOrderItem
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string SkuSnapshot { get; set; } = string.Empty;
    public string ProductNameSnapshot { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal AppliedUnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
}
