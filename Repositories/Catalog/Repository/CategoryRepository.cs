using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class CategoryRepository(ApplicationDbContext db) : ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken)
         => await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    /// <inheritdoc />
    public async Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountAsync(Guid? supplierTenantId, CancellationToken cancellationToken)
    {
        var rows = await db.Categories
            .AsNoTracking()
            .Select(c => new
            {
                Category = c,
                Count = c.Products.Count(p => !supplierTenantId.HasValue || p.SupplierTenantId == supplierTenantId)
            })
            .OrderBy(x => x.Category.Name)
            .ToListAsync(cancellationToken);

        return rows.Select(r => (r.Category, r.Count)).ToList();
    }
    /// <inheritdoc />
    public Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
        => db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken)
        => db.Categories
            .AsNoTracking()
            .AnyAsync(c => c.Slug == slug, cancellationToken);
    /// <inheritdoc />
    public async Task AddAsync(Category category, CancellationToken cancellationToken)
        => await db.Categories
            .AddAsync(category, cancellationToken);

    /// <inheritdoc />
    public async Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken)
        => await db.Categories
            .Where(c => c.Id == category.Id)
            .ExecuteUpdateAsync(data =>
                data.SetProperty(c => c, category), cancellationToken);
}
