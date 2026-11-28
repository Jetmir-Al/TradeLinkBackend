using TradeLinkBackend.Domain.Models.AuditLog;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Repositories.Purchase.Interfaces;

public interface IOrderApprovalLogRepository
{
    /// <summary>
    /// Loads chronological approval history (Submitted, Approved, Rejected) with ActionByUser name/role and timestamps (CreatedAt).
    /// </summary>
    /// <param name="purchaseOrderId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<OrderAprovalLog>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Powers compliance/audit activity feeds showing who approved or rejected high-value orders.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="count">Default 20</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<OrderAprovalLog>> GetRecentActivityByTenantAsync(Guid tenantId, int count, CancellationToken cancellationToken);

    /// <summary>
    /// Appends an immutable audit entry whenever a user submits, approves, or rejects a Purchase Order.
    /// </summary>
    /// <param name="log"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(OrderApprovalLog log, CancellationToken cancellationToken);


}
