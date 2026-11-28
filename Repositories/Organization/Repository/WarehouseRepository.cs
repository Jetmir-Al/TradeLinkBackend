using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class WarehouseRepository : IWarehouseRepository
{
    public Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task ClearDefaultFlagAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Warehouse?> GetDefaultWarehouseAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
