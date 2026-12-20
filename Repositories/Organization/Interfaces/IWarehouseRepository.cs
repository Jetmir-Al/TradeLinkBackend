using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IWarehouseRepository
{
    /// <summary>
    /// Lists all warehouses for the current tenant (ordered with IsDefault first).
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Warehouse>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Fetch specific warehouse details before editing or snapshotting address onto a PurchaseOrder.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Warehouse?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Pre-selects the default receiving warehouse in Quick Order / Checkout.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Warehouse?> GetDefaultWarehouseAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Resets IsDefault = false on existing warehouses when a user marks a new warehouse as the default.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ClearDefaultFlagAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Add a new warehouse location in Organization Settings.
    /// </summary>
    /// <param name="warehouse"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken);
    /// <summary>
    /// Edit warehouse address or toggle IsDefault.
    /// </summary>
    /// <param name="warehouse"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken);
    /// <summary>
    /// Delete a warehouse location.
    /// </summary>
    /// <param name="warehouseId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveAsync(Guid warehouseId, CancellationToken cancellationToken);
}
