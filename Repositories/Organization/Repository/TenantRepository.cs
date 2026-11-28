using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class TenantRepository : ITenantRepository
{
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByTaxVatIdAsync(string taxVatId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<GetTenantByIdResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Tenant>> GetVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Tenant?> GetWithWarehousesAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateTenantAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
