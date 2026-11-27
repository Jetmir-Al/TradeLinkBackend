namespace TradeLinkBackend.Domain.Models.Catalog;

public class ProductPriceTier
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int MinQuantity { get; set; }
    public int? MaxQuantity { get; set; } 
    public decimal UnitPrice { get; set; }
}
