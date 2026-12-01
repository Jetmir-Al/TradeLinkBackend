using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class OrderApprovalLogRepository(ApplicationDbContext db) : IOrderApprovalLogRepository
{
    public async Task<IReadOnlyList<OrderApprovalLog>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken)
         => await db.OrderApprovalLogs
             .AsNoTracking()
             .Include(l => l.ActionByUser)
             .Where(l => l.PurchaseOrderId == purchaseOrderId)
             .OrderBy(l => l.CreatedAt)
             .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrderApprovalLog>> GetRecentActivityByTenantAsync(Guid tenantId, int count, CancellationToken cancellationToken)
        => await db.OrderApprovalLogs
            .AsNoTracking()
            .Include(l => l.ActionByUser)
            .Include(l => l.PurchaseOrder)
            .Where(l => l.PurchaseOrder.BuyerTenantId == tenantId)
            .OrderByDescending(l => l.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(OrderApprovalLog log, CancellationToken ct = default)
        => await db.OrderApprovalLogs.AddAsync(log, ct);

}
