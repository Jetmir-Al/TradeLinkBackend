using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class ProductRepository(ApplicationDbContext db) : IProductRepository
{
    public async Task<PagedResult<Product>> GetPagedCatalogAsync(CatalogFilterParams filter, CancellationToken ct = default)
    {
        var query = db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.PriceTiers.OrderBy(t => t.MinQuantity))
            .AsQueryable();

        if (filter.SupplierTenantId.HasValue)
            query = query.Where(p => p.SupplierTenantId == filter.SupplierTenantId);

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId);

        if (filter.InStockOnly)
            query = query.Where(p => p.StockQuantity > 0);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = $"%{filter.Search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Sku, term) ||
                EF.Functions.ILike(p.Name, term) ||
                EF.Functions.ILike(p.Manufacturer, term));
        }

        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.BaseUnitPrice),
            "price_desc" => query.OrderByDescending(p => p.BaseUnitPrice),
            "sku" => query.OrderBy(p => p.Sku),
            _ => query.OrderBy(p => p.Name)
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>(items, filter.Page, filter.PageSize, total);
    }

    public Task<Product?> GetByIdWithTiersAsync(Guid id, CancellationToken ct = default)
        => db.Products
            .Include(p => p.Category)
            .Include(p => p.PriceTiers.OrderBy(t => t.MinQuantity))
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetBySkuAsync(Guid supplierTenantId, string sku, CancellationToken ct = default)
        => db.Products.AsNoTracking()
            .Include(p => p.PriceTiers.OrderBy(t => t.MinQuantity))
            .FirstOrDefaultAsync(p => p.SupplierTenantId == supplierTenantId && p.Sku.ToLower() == sku.Trim().ToLower(), ct);

    public async Task<IReadOnlyList<Product>> GetBySkusBatchAsync(
        Guid supplierTenantId, IEnumerable<string> skus, CancellationToken ct = default)
    {
        var normalized = skus.Select(s => s.Trim().ToUpperInvariant()).Distinct().ToList();
        return await db.Products.AsNoTracking()
            .Include(p => p.PriceTiers.OrderBy(t => t.MinQuantity))
            .Where(p => p.SupplierTenantId == supplierTenantId && normalized.Contains(p.Sku.ToUpper()))
            .ToListAsync(ct);
    }

    public Task<bool> ExistsBySkuAsync(Guid supplierTenantId, string sku, CancellationToken ct = default)
        => db.Products.AnyAsync(p => p.SupplierTenantId == supplierTenantId && p.Sku.ToLower() == sku.Trim().ToLower(), ct);

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(Guid supplierTenantId, CancellationToken ct = default)
        => await db.Products.AsNoTracking()
            .Where(p => p.SupplierTenantId == supplierTenantId && p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync(ct);

    public async Task<decimal> GetApplicableUnitPriceAsync(Guid productId, int quantity, CancellationToken ct = default)
    {
        var product = await db.Products.AsNoTracking()
            .Include(p => p.PriceTiers)
            .FirstOrDefaultAsync(p => p.Id == productId, ct)
            ?? throw new KeyNotFoundException($"Product {productId} not found.");

        var tier = product.PriceTiers
            .Where(t => quantity >= t.MinQuantity && (!t.MaxQuantity.HasValue || quantity <= t.MaxQuantity.Value))
            .OrderByDescending(t => t.MinQuantity)
            .FirstOrDefault();

        return tier?.UnitPrice ?? product.BaseUnitPrice;
    }

    public async Task AddAsync(Product product, CancellationToken ct = default)
        => await db.Products.AddAsync(product, ct);

    public async Task UpdateProductAsync(Product product, CancellationToken ct = default)
        => await db.Products
            .Where(p => p.Id == product.Id)
            .ExecuteUpdateAsync(data =>
                data.SetProperty(p => p, product), ct);
    public async Task RemoveProductAsync(Product product, CancellationToken ct = default)
        => await db.Products
            .Where(data => data.Id == product.Id)
            .ExecuteDeleteAsync(ct);
}
