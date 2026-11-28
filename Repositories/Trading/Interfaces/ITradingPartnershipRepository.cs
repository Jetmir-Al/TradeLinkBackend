using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Trading;

namespace TradeLinkBackend.Repositories.Trading.Interfaces;

public interface ITradingPartnershipRepository
{
    /// <summary>
    /// Lists active/pending partners on /partners with BuyerTenant & SupplierTenant included, filtered by role (Suppliers, Buyers, All) and PartnershipStatus.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<TradingPartnership>> GetPartnershipsAsync(PartnerFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens Partner Detail / Contract Terms Drawer showing PaymentTerms, OnTimeSlaRate, and Status.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TradingPartnership?> GetByIdWithTenantsAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Validates an active Verified relationship before allowing PO/RFQ submission and resolves default PaymentTerms.
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TradingPartnership?> GetActiveRelationshipAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Prevents duplicate partnership invitations between the same two companies.
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="supplierTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsBetweenTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Sends a new B2B connection request (Status = PartnershipStatus.Pending).
    /// </summary>
    /// <param name="partnership"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(TradingPartnership partnership, CancellationToken cancellationToken);
    /// <summary>
    /// Approves/suspends a partnership, updates negotiated PaymentTerms (Net15–Net60), or recalculates OnTimeSlaRate.
    /// </summary>
    /// <param name="partnership"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(TradingPartnership partnership, CancellationToken cancellationToken);
}
