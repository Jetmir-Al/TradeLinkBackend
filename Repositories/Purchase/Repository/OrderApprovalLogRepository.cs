using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class OrderApprovalLogRepository(ApplicationDbContext context) : IOrderApprovalLogRepository
{
    public async Task<IReadOnlyList<OrderApprovalLogDto>> GetByPurchaseOrderIdAsync(
        Guid purchaseOrderId, CancellationToken cancellationToken) =>
        await SelectLogs(context.OrderApprovalLogs
                .AsNoTracking()
                .Where(l => l.PurchaseOrderId == purchaseOrderId))
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrderApprovalLogDto>> GetRecentActivityByTenantAsync(
        Guid tenantId, int count, CancellationToken cancellationToken)
    {
        var take = count < 1 ? 20 : Math.Min(count, 100);

        return await SelectLogs(context.OrderApprovalLogs
                .AsNoTracking()
                .Where(l => l.PurchaseOrder.BuyerTenantId == tenantId
                            || l.PurchaseOrder.SupplierTenantId == tenantId))
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(OrderApprovalLog log, CancellationToken cancellationToken) =>
        await context.OrderApprovalLogs.AddAsync(log, cancellationToken);

    private static IQueryable<OrderApprovalLogDto> SelectLogs(IQueryable<OrderApprovalLog> query) =>
        query.Select(l => new OrderApprovalLogDto(
            l.Id,
            l.PurchaseOrderId,
            l.PurchaseOrder.PoNumber,
            l.ActionByUserId,
            l.ActionByUser.FullName,
            l.Action,
            l.Comment,
            l.CreatedAt));
}
