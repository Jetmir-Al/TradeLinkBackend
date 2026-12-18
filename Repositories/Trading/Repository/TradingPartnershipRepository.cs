using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Trading;
using TradeLinkBackend.Repositories.Trading.Interfaces;

namespace TradeLinkBackend.Repositories.Trading.Repository;

public class TradingPartnershipRepository(ApplicationDbContext context) : ITradingPartnershipRepository
{
    public Task AddAsync(TradingPartnership partnership, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsBetweenTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<TradingPartnership?> GetActiveRelationshipAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<TradingPartnership?> GetByIdWithTenantsAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<TradingPartnership>> GetPartnershipsAsync(PartnerFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(TradingPartnership partnership, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
