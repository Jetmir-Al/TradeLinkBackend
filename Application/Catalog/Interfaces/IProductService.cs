using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Application.Catalog.Interfaces;

public interface IProductService
{
    /// <summary>
    /// Get paginated catalog of products async
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<ProductDto>> GetPagedCatalogAsync(CatalogFilterParams filter, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get product by id with tiers
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ProductDetailDto?> GetByIdWithTiersAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get by sku sku async
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="sku"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ProductDto?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get by skus skus batch async
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="skus"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<ProductDto>> GetBySkusBatchAsync(Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get low stock products async
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken cancellationToken = default);
    /// <summary>
    /// Add product async
    /// </summary>
    /// <param name="requestDto"></param>
    /// <param name="cancellationToken"></param>
    Task AddAsync(AddProductWithTiersRequestDto requestDto, CancellationToken cancellationToken = default);
    /// <summary>
    /// Update product async 
    /// </summary>
    /// <param name="product"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default);
    /// <summary>
    /// Remove a product async
    /// </summary>
    /// <param name="productId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default);
}



