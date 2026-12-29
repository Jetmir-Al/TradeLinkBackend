using TradeLinkBackend.Application.Catalog.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Catalog;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Catalog.Interfaces;

namespace TradeLinkBackend.Application.Catalog.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await categoryRepository.GetAllAsync(cancellationToken);

    public async Task<IReadOnlyList<CategoryWithProductCountDto>> GetAllWithProductCountAsync(
        Guid? supplierTenantId, CancellationToken cancellationToken) =>
        await categoryRepository.GetAllWithProductCountAsync(supplierTenantId, cancellationToken);

    public async Task<CategoryDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken) =>
        await categoryRepository.GetBySlugAsync(slug, cancellationToken);

    public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken) =>
        await categoryRepository.ExistsBySlugAsync(slug, cancellationToken);

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await categoryRepository.GetByIdAsync(id, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken)
    {
        var slugTaken = await categoryRepository.ExistsBySlugAsync(category.Slug, cancellationToken);
        if (slugTaken)
            throw new InvalidOperationException($"A category with slug '{category.Slug}' already exists.");

        await categoryRepository.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        var existing = await categoryRepository.GetByIdAsync(category.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Category '{category.Id}' not found.");

        if (!string.Equals(existing.Slug, category.Slug, StringComparison.OrdinalIgnoreCase))
        {
            var slugTaken = await categoryRepository.ExistsBySlugAsync(category.Slug, cancellationToken);
            if (slugTaken)
                throw new InvalidOperationException($"A category with slug '{category.Slug}' already exists.");
        }

        await categoryRepository.UpdateCategoryAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
