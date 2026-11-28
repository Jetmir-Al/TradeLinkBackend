using TradeLinkBackend.Domain.Models.AuditLog;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class OrderApprovalLogRepository : IOrderApprovalLogRepository
{
    public Task AddAsync(OrderApprovalLog log, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<OrderAprovalLog>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<OrderAprovalLog>> GetRecentActivityByTenantAsync(Guid tenantId, int count, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
