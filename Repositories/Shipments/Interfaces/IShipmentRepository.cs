using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Repositories.Shipments.Interfaces;

public interface IShipmentRepository
{
    /// <summary>
    /// Projects the tenant's shipments (as buyer or supplier) with counterparty name, PO number, filters, and pagination.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<ShipmentListItemDto>> GetPagedShipmentsAsync(ShipmentFilterParams filter, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Projects a shipment with buyer/supplier summaries, receiver name, and its item manifest.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ShipmentDetailDto?> GetByIdWithManifestAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Lists all shipments linked to a purchase order.
    /// </summary>
    /// <param name="purchaseOrderId"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<ShipmentSummaryDto>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Aggregates logistics KPI counts in the database.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ShipmentDashboardStats> GetLogisticsSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the latest shipment number matching the given year prefix so the service can compose the next number.
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string?> GetLatestShipmentNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Get for update async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Shipment?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add shipment async
    /// </summary>
    /// <param name="shipment"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken);
    /// <summary>
    /// Update shipment async
    /// </summary>
    /// <param name="shipment"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateShipmentAsync(Shipment shipment, CancellationToken cancellationToken);
}
