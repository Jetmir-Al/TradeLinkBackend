using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class PurchaseOrderRepository : IPurchaseOrderRepository
{
    public Task AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string> GenerateNextPoNumberAsync(int year, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PurchaseOrder?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PurchaseOrder?> GetByPoNumberAsync(string poNumber, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<OrderDashboardStats> GetOrderSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<PurchaseOrder>> GetPagedOrdersAsync(OrderFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<PurchaseOrder>> GetPendingApprovalsForTenantAsync(Guid buyerTenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<PurchaseOrder>> GetRecentOrdersAsync(int count, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdatePurchaseAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
