using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IWarehouseRepository
{
    /// <summary>
    /// Projects all warehouses for the tenant (default first, then alphabetical).
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    Task<IReadOnlyList<WarehouseDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Check if warehouse exists
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the tracked warehouse for updates/default toggling.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    Task<Warehouse?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Projects the tenant's default warehouse for checkout pre-selection.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    Task<WarehouseDto?> GetDefaultWarehouseAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Stages IsDefault = false on the tenant's current default warehouses.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    Task ClearDefaultFlagAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add a new warehouse
    /// </summary>
    /// <param name="warehouse"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken);
    /// <summary>
    /// Update a warehouse async
    /// </summary>
    /// <param name="warehouse"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken);
    /// <summary>
    /// Remove warehouse async
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="warehouseId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveAsync(Guid tenantId, Guid warehouseId, CancellationToken cancellationToken);
}
