using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Repositories.Shipments.Interfaces;

namespace TradeLinkBackend.Repositories.Shipments.Repository;

public class ShipmentRepository(ApplicationDbContext context) : IShipmentRepository
{
    public Task AddAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string> GenerateNextShipmentNumberAsync(int year, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Shipment?> GetByIdWithManifestAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Shipment>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ShipmentDashboardStats>> GetLogisticsSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Shipment>> GetPagedShipmentsAsync(ShipmentFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateShipmentAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
