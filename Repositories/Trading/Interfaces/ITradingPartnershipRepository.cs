using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Trading;

namespace TradeLinkBackend.Repositories.Trading.Interfaces;

public interface ITradingPartnershipRepository
{
    /// <summary>
    /// Lists active/pending partners on /partners with BuyerTenant & SupplierTenant included, filtered by role (Suppliers, Buyers, All) and PartnershipStatus.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<PartnershipDto>> GetPartnershipsAsync(PartnerFilterParams filter, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Get by id async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PartnershipDto?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Get by tenants async
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PartnershipDto?> GetByTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Exists between tenants async
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBetweenTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Get for update async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TradingPartnership?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add trading partnership
    /// </summary>
    /// <param name="partnership"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(TradingPartnership partnership, CancellationToken cancellationToken);
    /// <summary>
    /// Update trading partnership async
    /// </summary>
    /// <param name="partnership"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(TradingPartnership partnership, CancellationToken cancellationToken);
}
