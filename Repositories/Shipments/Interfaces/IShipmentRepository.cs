using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Repositories.Shipments.Interfaces;

public interface IShipmentRepository
{
    /// <summary>
    /// Powers /shipments table with PurchaseOrder & Items included, status tabs (InTransit, OutForDelivery, Delivered), and ShipmentNumber / TrackingNumber / PoNumber search.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<Shipment>> GetPagedShipmentsAsync(ShipmentFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens Shipment Detail & POD Modal with full Items manifest, PurchaseOrder, BuyerTenant, SupplierTenant, and ReceivedByUser.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Shipment?> GetByIdWithManifestAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Shows all split deliveries linked to a single PO inside the Order Detail Modal.
    /// </summary>
    /// <param name="purchaseOrderId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Shipment>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken);
    /// <summary>
    /// Populates the 3 KPI cards on /shipments: InTransitCount, ArrivingWithin48HoursCount, and PartialOrdersCount.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<ShipmentDashboardStats>> GetLogisticsSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Generates sequential unique shipment IDs (e.g., "SHP-2026-3092").
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string> GenerateNextShipmentNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Supplier dispatches a full or partial shipment against a Processing Purchase Order.
    /// </summary>
    /// <param name="shipment"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken);
    /// <summary>
    /// Updates carrier milestones (InTransit → AtRegionalHub → OutForDelivery) or records Warehouse POD Sign-Off (DeliveredAt, ReceivedByUserId, ReceivingCondition, ReceivingNotes).
    /// </summary>
    /// <param name="shipment"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateShipmentAsync(Shipment shipment, CancellationToken cancellationToken);

}
