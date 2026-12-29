using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;

namespace TradeLinkBackend.Application.Catalog.Interfaces;

public interface ICategoryService
{
    /// <summary>
    /// Get all categories async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Get all with product count async
    /// </summary>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<CategoryWithProductCountDto>> GetAllWithProductCountAsync(Guid? supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Get categories by slug
    /// </summary>
    /// <param name="slug"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CategoryDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
    /// <summary>
    /// Existing categories by slug
    /// </summary>
    /// <param name="slug"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken);
    /// <summary>
    /// Get category by id async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Add a new category async
    /// </summary>
    /// <param name="category"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Category category, CancellationToken cancellationToken);
    
    /// <summary>
    /// Update an existing category async
    /// </summary>
    /// <param name="category"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken);
}
