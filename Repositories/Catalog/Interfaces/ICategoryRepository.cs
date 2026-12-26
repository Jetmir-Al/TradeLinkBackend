using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Repositories.Catalog.Interfaces;

public interface ICategoryRepository
{
    /// <summary>
    /// Populate category filter chips on /catalog and the category selector when adding a product.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Show live item counts next to each category filter (e.g., Industrial Fasteners (42)).
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CategoryWithProductCountDto>> GetAllWithProductCountAsync(Guid? supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Resolve URL-friendly category filter routes (e.g., /catalog?category=bearings-power-transmission).
    /// </summary>
    /// <param name="slug"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CategoryDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
    /// <summary>
    /// Validate slug uniqueness when seeding or creating a new category.
    /// </summary>
    /// <param name="slug"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);
    /// <summary>
    /// Get category by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Create a new product category.
    /// </summary>
    /// <param name="category"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Category category, CancellationToken cancellationToken);
    /// <summary>
    /// Rename a category or update its slug.
    /// </summary>
    /// <param name="category"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken);
}
