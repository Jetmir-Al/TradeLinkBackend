using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CategoryWithProductCountDto>> GetAllWithProductCountAsync(
        Guid? supplierTenantId, CancellationToken cancellationToken) =>
        await context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryWithProductCountDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Products.Count(p => supplierTenantId == null || p.SupplierTenantId == supplierTenantId)))
            .ToListAsync(cancellationToken);

    public Task<CategoryDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken) =>
        context.Categories
            .AsNoTracking()
            .Where(c => c.Slug == slug)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken) =>
        context.Categories.AnyAsync(c => c.Slug == slug, cancellationToken);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken) =>
        await context.Categories.AddAsync(category, cancellationToken);

    public Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        // execute update async 
        if (context.Entry(category).State == EntityState.Detached)
            context.Categories.Update(category);

        return Task.CompletedTask;
    }
}
