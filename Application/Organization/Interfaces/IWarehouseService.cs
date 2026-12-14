using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Application.Organization.Interfaces;

public interface IWarehouseService
{
    /// <summary>
    /// Get warehouses for the current tenant. If no warehouses exist, create a default warehouse and return it.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Warehouse>> GetWarehousesAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Create ware house
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateWarehouseAsync(AddWarehouseRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Update warehouse async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateWarehouseAsync(Guid id, AddWarehouseRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Set default warehouse async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SetDefaultWarehouseAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Delete warehouse
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task DeleteWarehouseAsync(Guid id, CancellationToken cancellationToken);

}
