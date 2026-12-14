using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Application.Shipments.Interfaces;

public interface IShipmentService
{
    /// <summary>
    /// Get shipments async
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<Shipment>> GetShipmentsAsync(ShipmentFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Get shipment manifest async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Shipment> GetShipmentManifestAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Get logistics stats async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ShipmentDashboardStats> GetLogisticsStatsAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Dispatch shipment async
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task DispatchShipmentAsync(CreateShipmentRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Confirm delivery pod async
    /// </summary>
    /// <param name="shipmentId"></param>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ConfirmDeliveryPodAsync(Guid shipmentId, ConfirmDeliveryPodRequest request, CancellationToken cancellationToken);
}
