using TradeLinkBackend.Application.Catalog.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Application.Catalog.Services;

public class ProductService(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetPagedCatalogAsync(
        CatalogFilterParams filter, CancellationToken cancellationToken = default) =>
        await productRepository.GetPagedCatalogAsync(filter, cancellationToken);

    public async Task<ProductDetailDto?> GetByIdWithTiersAsync(Guid id, CancellationToken cancellationToken = default) =>
        await productRepository.GetByIdWithTiersAsync(id, cancellationToken);

    public async Task<ProductDto?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken cancellationToken = default) =>
        await productRepository.GetBySkuAsync(supplierTenantId, sku, cancellationToken);

    public async Task<IReadOnlyList<ProductDto>> GetBySkusBatchAsync(Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken = default) =>
        await productRepository.GetBySkusBatchAsync(supplierTenantId, skus, cancellationToken);

    public async Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken cancellationToken = default) =>
        await productRepository.GetLowStockProductsAsync(supplierTenantId, cancellationToken);

    public async Task AddAsync(AddProductWithTiersRequestDto requestDto, CancellationToken cancellationToken = default)
    {
        var skuExists = await productRepository.ExistsBySkuAsync(
            requestDto.SupplierTenantId, requestDto.Sku, cancellationToken);

        if (skuExists)
            throw new InvalidOperationException(
                $"SKU '{requestDto.Sku}' already exists for this supplier.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            SupplierTenantId = requestDto.SupplierTenantId,
            CategoryId = requestDto.CategoryId,
            Sku = requestDto.Sku.Trim(),
            Name = requestDto.Name.Trim(),
            Manufacturer = requestDto.Manufacturer.Trim(),
            PackSizeLabel = requestDto.PackSizeLabel.Trim(),
            BaseUnitPrice = requestDto.BaseUnitPrice,
            MinimumOrderQuantity = requestDto.MinimumOrderQuantity,
            StockQuantity = requestDto.StockQuantity,
            LowStockThreshold = requestDto.LowStockThreshold,
            TechnicalSpecsJson = requestDto.TechnicalSpecsJson,
            CreatedAt = DateTimeOffset.UtcNow,
            PriceTiers = requestDto.PriceTiers
                .Select(t => new ProductPriceTier
                {
                    Id = Guid.NewGuid(),
                    MinQuantity = t.MinQuantity,
                    MaxQuantity = t.MaxQuantity,
                    UnitPrice = t.UnitPrice
                })
                .ToList()
        };

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        var existing = await productRepository.GetForUpdateAsync(product.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{product.Id}' not found.");

        // If the SKU is changing, ensure the new SKU is not already in use by another product of the same supplier.
        if (!string.Equals(existing.Sku, product.Sku, StringComparison.OrdinalIgnoreCase))
        {
            var skuTaken = await productRepository.ExistsBySkuAsync(
                product.SupplierTenantId, product.Sku, cancellationToken);

            if (skuTaken)
                throw new InvalidOperationException(
                    $"SKU '{product.Sku}' already exists for this supplier.");
        }

        await productRepository.UpdateProductAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var removed = await productRepository.RemoveProductAsync(productId, cancellationToken);

        if (removed)
            await unitOfWork.SaveChangesAsync(cancellationToken);

        return removed;
    }
}
