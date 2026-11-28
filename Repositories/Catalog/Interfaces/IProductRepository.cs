using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Repositories.Catalog.Interfaces;

public interface IProductRepository
{
    /// <summary>
    /// Powers /catalog with PriceTiers & Category included, server-side pagination.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<Product>> GetPagedCatalogAsync(CatalogFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens the Product Detail / Technical Specs modal (TechnicalSpecsJson + full PriceTiers break table) or loads a product for editing.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Product?> GetByIdWithTiersAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Instant single-row lookup when a buyer types a SKU into the Quick Order Matrix (includes PriceTiers to auto-calculate volume price).
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="sku"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Product?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken);
    /// <summary>
    /// Bulk lookup when a buyer pastes/uploads 20+ SKUs into the Quick Order Matrix or loads a Saved Order Template in one query.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="skus"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Product>> GetBySkusBatchAsync(Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken);
    /// <summary>
    /// Enforce unique SKU per supplier (SupplierTenantId + Sku) when creating a product.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="sku"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken);
    /// <summary>
    /// Powers the Dashboard Low-Stock Alerts card where StockQuantity <= LowStockThreshold.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Product>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Resolves the matching ProductPriceTier (MinQuantity <= qty and MaxQuantity == null || qty <= MaxQuantity), falling back to BaseUnitPrice.
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="quantity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<decimal> GetApplicableUnitPriceAsync(Guid productId, int quantity, CancellationToken cancellationToken);
    /// <summary>
    /// Supplier adds a new product along with its initial PriceTiers.
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Product product, CancellationToken cancellationToken);
    /// <summary>
    /// Update product specs, pricing, StockQuantity (on order/receiving), or replace PriceTiers.
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateProductAsync(Product product, CancellationToken cancellationToken);
    /// <summary>
    /// Delete an unreferenced product (note: PurchaseOrderItem uses DeleteBehavior.Restrict, so ordered products should be archived/zero-stocked rather than hard-deleted).
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveProductAsync(Product product, CancellationToken cancellationToken);

}
