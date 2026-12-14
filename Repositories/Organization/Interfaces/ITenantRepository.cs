using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface ITenantRepository
{
    /// <summary>
    /// Load current organization profile
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GetTenantByIdResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Load company details + shipping locations in one query for Settings / Checkout.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Tenant?> GetWithWarehousesAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Validation during company onboarding/registration to prevent duplicate VAT IDs.
    /// </summary>
    /// <param name="taxVatId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsByTaxVatIdAsync(string taxVatId, CancellationToken cancellationToken);
    /// <summary>
    /// Powers the Find New Suppliers / Partners modal
    /// </summary>
    /// <param name="search"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Tenant>> GetVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken);
    /// <summary>
    /// Company registration / onboarding.
    /// </summary>
    /// <param name="tenant"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    /// <summary>
    /// Save edits to company name, logo, contact info, or available credit balance.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="tenant"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateTenantAsync(Guid tenantId, Tenant tenant, CancellationToken cancellationToken);
}
