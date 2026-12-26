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
    Task<PagedResult<ProductDto>> GetPagedCatalogAsync(CatalogFilterParams filter, CancellationToken cancellationToken = default);
    /// <summary>
    /// Opens the Product Detail / Technical Specs modal (TechnicalSpecsJson + full PriceTiers break table) or loads a product for editing.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ProductDetailDto?> GetByIdWithTiersAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Instant single-row lookup when a buyer types a SKU into the Quick Order Matrix (includes PriceTiers to auto-calculate volume price).
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="sku"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ProductDto?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken = default);
    /// <summary>
    /// Bulk lookup when a buyer pastes/uploads 20+ SKUs into the Quick Order Matrix or loads a Saved Order Template in one query.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="skus"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<ProductDto>> GetBySkusBatchAsync(Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken = default);
    /// <summary>
    /// Enforce unique SKU per supplier (SupplierTenantId + Sku) when creating a product.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="sku"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken = default);
    /// <summary>
    /// Powers the Dashboard Low-Stock Alerts card where StockQuantity <= LowStockThreshold.
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get for update async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Product?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Supplier adds a new product along with its initial PriceTiers.
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    /// <summary>
    /// Update product specs, pricing, StockQuantity (on order/receiving), or replace PriceTiers.
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default);
    /// <summary>
    /// Delete an unreferenced product (note: PurchaseOrderItem uses DeleteBehavior.Restrict, so ordered products should be archived/zero-stocked rather than hard-deleted).
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>

    Task<bool> RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default);
}
