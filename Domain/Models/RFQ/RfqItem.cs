using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Domain.Models.RFQ;

public class RfqItem
{
    public Guid Id { get; set; }
    public Guid RfqRequestId { get; set; }
    public RfqRequest RfqRequest { get; set; } = null!;

    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }

    public string Sku { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }

    public decimal CatalogListPrice { get; set; }
    public decimal TargetUnitPrice { get; set; }
    public decimal? QuotedUnitPrice { get; set; }
}
