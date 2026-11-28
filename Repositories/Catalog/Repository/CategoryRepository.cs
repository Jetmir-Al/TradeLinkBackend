using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Repositories.Catalog.Repository;

public class CategoryRepository : ICategoryRepository
{
    public Task AddAsync(Category category, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountAsync(Guid? supplierTenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
