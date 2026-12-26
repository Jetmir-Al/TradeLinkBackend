using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;
using TradeLinkBackend.Repositories.Common;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class ProductRepository(ApplicationDbContext context) : IProductRepository
{
    private sealed record ProductRow(
        Guid Id,
        Guid SupplierTenantId,
        string SupplierTenantName,
        Guid CategoryId,
        string CategoryName,
        string Sku,
        string Name,
        string Manufacturer,
        string PackSizeLabel,
        decimal BaseUnitPrice,
        int MinimumOrderQuantity,
        int StockQuantity,
        int LowStockThreshold,
        DateTimeOffset CreatedAt);

    public async Task<PagedResult<ProductDto>> GetPagedCatalogAsync(
        CatalogFilterParams filter, CancellationToken cancellationToken = default)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.Products.AsNoTracking();

        if (filter.SupplierTenantId.HasValue)
            query = query.Where(p => p.SupplierTenantId == filter.SupplierTenantId.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (filter.InStockOnly)
            query = query.Where(p => p.StockQuantity > 0);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(p =>
                EF.Functions.ILike(p.Sku, pattern) ||
                EF.Functions.ILike(p.Name, pattern) ||
                EF.Functions.ILike(p.Manufacturer, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.BaseUnitPrice).ThenBy(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.BaseUnitPrice).ThenBy(p => p.Id),
            "sku" => query.OrderBy(p => p.Sku).ThenBy(p => p.Id),
            _ => query.OrderBy(p => p.Name).ThenBy(p => p.Id)
        };

        var rows = await query
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .Select(p => new ProductRow(
                p.Id,
                p.SupplierTenantId,
                p.SupplierTenant.Name,
                p.CategoryId,
                p.Category.Name,
                p.Sku,
                p.Name,
                p.Manufacturer,
                p.PackSizeLabel,
                p.BaseUnitPrice,
                p.MinimumOrderQuantity,
                p.StockQuantity,
                p.LowStockThreshold,
                p.CreatedAt))
            .ToListAsync(cancellationToken);

        var tiersByProduct = await GetTiersByProductIdAsync(rows.Select(r => r.Id).ToList(), cancellationToken);

        var items = rows
            .Select(r => new ProductDto(
                r.Id,
                r.SupplierTenantId,
                r.SupplierTenantName,
                r.CategoryId,
                r.CategoryName,
                r.Sku,
                r.Name,
                r.Manufacturer,
                r.PackSizeLabel,
                r.BaseUnitPrice,
                r.MinimumOrderQuantity,
                r.StockQuantity,
                r.LowStockThreshold,
                r.CreatedAt,
                tiersByProduct.TryGetValue(r.Id, out var tiers) ? tiers : []))
            .ToList();

        return new PagedResult<ProductDto>(items, page, pageSize, totalCount);
    }

    public async Task<ProductDetailDto?> GetByIdWithTiersAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var row = await context.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.SupplierTenantId,
                SupplierTenantName = p.SupplierTenant.Name,
                p.CategoryId,
                CategoryName = p.Category.Name,
                p.Sku,
                p.Name,
                p.Manufacturer,
                p.PackSizeLabel,
                p.BaseUnitPrice,
                p.MinimumOrderQuantity,
                p.StockQuantity,
                p.LowStockThreshold,
                p.TechnicalSpecsJson,
                p.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
            return null;

        var tiers = await context.ProductPriceTiers
            .AsNoTracking()
            .Where(t => t.ProductId == id)
            .OrderBy(t => t.MinQuantity)
            .Select(t => new ProductPriceTierDto(t.Id, t.MinQuantity, t.MaxQuantity, t.UnitPrice))
            .ToListAsync(cancellationToken);

        return new ProductDetailDto(
            row.Id,
            row.SupplierTenantId,
            row.SupplierTenantName,
            row.CategoryId,
            row.CategoryName,
            row.Sku,
            row.Name,
            row.Manufacturer,
            row.PackSizeLabel,
            row.BaseUnitPrice,
            row.MinimumOrderQuantity,
            row.StockQuantity,
            row.LowStockThreshold,
            row.TechnicalSpecsJson,
            row.CreatedAt,
            tiers);
    }

    public async Task<ProductDto?> GetBySkuAsync(
        Guid supplierTenantId, string sku, CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim();
        var row = await context.Products
            .AsNoTracking()
            .Where(p => p.SupplierTenantId == supplierTenantId && EF.Functions.ILike(p.Sku, normalizedSku))
            .Select(p => new ProductRow(
                p.Id,
                p.SupplierTenantId,
                p.SupplierTenant.Name,
                p.CategoryId,
                p.Category.Name,
                p.Sku,
                p.Name,
                p.Manufacturer,
                p.PackSizeLabel,
                p.BaseUnitPrice,
                p.MinimumOrderQuantity,
                p.StockQuantity,
                p.LowStockThreshold,
                p.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
            return null;

        var tiers = await context.ProductPriceTiers
            .AsNoTracking()
            .Where(t => t.ProductId == row.Id)
            .OrderBy(t => t.MinQuantity)
            .Select(t => new ProductPriceTierDto(t.Id, t.MinQuantity, t.MaxQuantity, t.UnitPrice))
            .ToListAsync(cancellationToken);

        return ToProductDto(row, tiers);
    }

    public async Task<IReadOnlyList<ProductDto>> GetBySkusBatchAsync(
        Guid supplierTenantId, IEnumerable<string> skus, CancellationToken cancellationToken = default)
    {
        var normalizedSkus = skus
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        if (normalizedSkus.Count == 0)
            return [];

        var rows = await context.Products
            .AsNoTracking()
            .Where(p => p.SupplierTenantId == supplierTenantId && normalizedSkus.Contains(p.Sku.ToUpper()))
            .Select(p => new ProductRow(
                p.Id,
                p.SupplierTenantId,
                p.SupplierTenant.Name,
                p.CategoryId,
                p.Category.Name,
                p.Sku,
                p.Name,
                p.Manufacturer,
                p.PackSizeLabel,
                p.BaseUnitPrice,
                p.MinimumOrderQuantity,
                p.StockQuantity,
                p.LowStockThreshold,
                p.CreatedAt))
            .ToListAsync(cancellationToken);

        var tiersByProduct = await GetTiersByProductIdAsync(rows.Select(r => r.Id).ToList(), cancellationToken);

        return rows
            .Select(r => ToProductDto(
                r,
                tiersByProduct.TryGetValue(r.Id, out var tiers) ? tiers : []))
            .ToList();
    }

    public Task<bool> ExistsBySkuAsync(
        Guid supplierTenantId, string sku, CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        return context.Products.AnyAsync(
            p => p.SupplierTenantId == supplierTenantId && p.Sku.ToUpper() == normalizedSku,
            cancellationToken);
    }

    public async Task<IReadOnlyList<LowStockProductDto>> GetLowStockProductsAsync(
        Guid supplierTenantId, CancellationToken cancellationToken = default) =>
        await context.Products
            .AsNoTracking()
            .Where(p => p.SupplierTenantId == supplierTenantId && p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Sku)
            .Select(p => new LowStockProductDto(p.Id, p.Sku, p.Name, p.StockQuantity, p.LowStockThreshold))
            .ToListAsync(cancellationToken);

    public Task<Product?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        await context.Products.AddAsync(product, cancellationToken);

    public Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        // execute update async
        if (context.Entry(product).State == EntityState.Detached)
            context.Products.Update(product);

        return Task.CompletedTask;
    }

    public async Task<bool> RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var affected = await context.Products
            .Where(p => p.Id == productId)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }

    private async Task<Dictionary<Guid, IReadOnlyList<ProductPriceTierDto>>> GetTiersByProductIdAsync(
        IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        if (productIds.Count == 0)
            return [];

        var rows = await context.ProductPriceTiers
            .AsNoTracking()
            .Where(t => productIds.Contains(t.ProductId))
            .OrderBy(t => t.MinQuantity)
            .Select(t => new
            {
                t.ProductId,
                Tier = new ProductPriceTierDto(t.Id, t.MinQuantity, t.MaxQuantity, t.UnitPrice)
            })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(r => r.ProductId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<ProductPriceTierDto>)g.Select(r => r.Tier).ToList());
    }

    private static ProductDto ToProductDto(ProductRow row, IReadOnlyList<ProductPriceTierDto> tiers) =>
        new(
            row.Id,
            row.SupplierTenantId,
            row.SupplierTenantName,
            row.CategoryId,
            row.CategoryName,
            row.Sku,
            row.Name,
            row.Manufacturer,
            row.PackSizeLabel,
            row.BaseUnitPrice,
            row.MinimumOrderQuantity,
            row.StockQuantity,
            row.LowStockThreshold,
            row.CreatedAt,
            tiers);
}
