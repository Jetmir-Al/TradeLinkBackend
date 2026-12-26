using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface ITenantRepository
{
    /// <summary>
    /// Lightweight tenant projection (credit/currency data) used by billing and dashboard flows.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param> 
    Task<GetTenantByIdResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Full organization profile with shipping locations, projected in a single query.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    Task<TenantProfileDto?> GetProfileByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Checks Tax/VAT uniqueness during company onboarding.
    /// </summary>
    /// <param name="taxVatId"></param>
    /// <param name="cancellationToken"></param>    
    Task<bool> ExistsByTaxVatIdAsync(string taxVatId, CancellationToken cancellationToken);

    /// <summary>
    /// Projects verified suppliers for the Find Partners modal with optional name search.
    /// </summary>
    /// <param name="search"></param>
    /// <param name="cancellationToken"></param>
    Task<IReadOnlyList<VerifiedSupplierDto>> GetVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the tracked entity for profile updates.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    Task<Tenant?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Add tenant async
    /// </summary>
    /// <param name="tenant"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    /// <summary>
    /// Update tenant async
    /// </summary>
    /// <param name="tenant"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken);
}
