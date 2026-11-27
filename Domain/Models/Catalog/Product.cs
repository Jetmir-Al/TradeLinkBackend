using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Domain.Models.Catalog;

public class Product
{
    public Guid Id { get; set; }
    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public string Sku { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string PackSizeLabel { get; set; } = string.Empty; 

    public decimal BaseUnitPrice { get; set; }
    public int MinimumOrderQuantity { get; set; } = 1;
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 10;

    // Stored as JSONB in PostgreSQL / nvarchar(max) in SQL Server for flexible technical specs
    public string? TechnicalSpecsJson { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<ProductPriceTier> PriceTiers { get; set; } = new List<ProductPriceTier>();
}
