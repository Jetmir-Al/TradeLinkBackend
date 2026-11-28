using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class ProductRepository : IProductRepository
{
    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetApplicableUnitPriceAsync(Guid productId, int quantity, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetByIdWithTiersAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> GetBySkusBatchAsync(Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Product>> GetPagedCatalogAsync(CatalogFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task RemoveProductAsync(Product product, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateProductAsync(Product product, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
