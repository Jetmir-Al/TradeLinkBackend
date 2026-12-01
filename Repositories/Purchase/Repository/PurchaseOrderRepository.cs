using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class PurchaseOrderRepository(ApplicationDbContext db) : IPurchaseOrderRepository
{
    public async Task<PagedResult<PurchaseOrder>> GetPagedOrdersAsync(OrderFilterParams filter, CancellationToken ct = default)
    {
        var query = db.PurchaseOrders.AsNoTracking()
            .Include(po => po.BuyerTenant)
            .Include(po => po.SupplierTenant)
            .Include(po => po.Items)
            .AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(po => po.Status == filter.Status);

        if (filter.PartnerTenantId.HasValue)
            query = query.Where(po => po.BuyerTenantId == filter.PartnerTenantId || po.SupplierTenantId == filter.PartnerTenantId);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = $"%{filter.Search.Trim()}%";
            query = query.Where(po => EF.Functions.ILike(po.PoNumber, term) ||
                                      (po.PoReference != null && EF.Functions.ILike(po.PoReference, term)));
        }

        if (filter.FromDate.HasValue) query = query.Where(po => po.CreatedAt >= filter.FromDate);
        if (filter.ToDate.HasValue) query = query.Where(po => po.CreatedAt <= filter.ToDate);

        query = query.OrderByDescending(po => po.CreatedAt);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(ct);

        return new PagedResult<PurchaseOrder>(items, filter.Page, filter.PageSize, total);
    }

    public Task<PurchaseOrder?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => db.PurchaseOrders
            .Include(po => po.BuyerTenant)
            .Include(po => po.SupplierTenant)
            .Include(po => po.CreatedByUser)
            .Include(po => po.Items).ThenInclude(i => i.ShipmentItems)
            .Include(po => po.ApprovalLogs).ThenInclude(l => l.ActionByUser)
            .Include(po => po.Shipments)
            .FirstOrDefaultAsync(po => po.Id == id, ct);

    public Task<PurchaseOrder?> GetByPoNumberAsync(string poNumber, CancellationToken ct = default)
        => db.PurchaseOrders
            .Include(po => po.BuyerTenant)
            .Include(po => po.SupplierTenant)
            .Include(po => po.Items)
            .FirstOrDefaultAsync(po => po.PoNumber == poNumber.Trim(), ct);

    public async Task<IReadOnlyList<PurchaseOrder>> GetPendingApprovalsForTenantAsync(Guid buyerTenantId, CancellationToken ct = default)
        => await db.PurchaseOrders.AsNoTracking()
            .Include(po => po.SupplierTenant)
            .Include(po => po.CreatedByUser)
            .Where(po => po.BuyerTenantId == buyerTenantId && po.Status == PurchaseOrderStatus.PendingApproval)
            .OrderByDescending(po => po.CreatedAt)
            .ToListAsync(ct);

    public async Task<OrderDashboardStats> GetOrderSummaryStatsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var monthStart = new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, TimeSpan.Zero);

        var orders = await db.PurchaseOrders.AsNoTracking()
            .Where(po => po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId)
            .Select(po => new { po.BuyerTenantId, po.Status, po.GrandTotal, po.CreatedAt })
            .ToListAsync(ct);

        return new OrderDashboardStats(
            ActiveOrdersCount: orders.Count(o => o.Status is PurchaseOrderStatus.Processing or PurchaseOrderStatus.InTransit),
            PendingApprovalCount: orders.Count(o => o.BuyerTenantId == tenantId && o.Status == PurchaseOrderStatus.PendingApproval),
            InTransitCount: orders.Count(o => o.Status == PurchaseOrderStatus.InTransit),
            MonthlySpendTotal: orders.Where(o => o.BuyerTenantId == tenantId && o.CreatedAt >= monthStart).Sum(o => o.GrandTotal)
        );
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetRecentOrdersAsync(int count = 5, CancellationToken ct = default)
        => await db.PurchaseOrders.AsNoTracking()
            .Include(po => po.BuyerTenant)
            .Include(po => po.SupplierTenant)
            .OrderByDescending(po => po.CreatedAt)
            .Take(count)
            .ToListAsync(ct);

    public async Task<string> GenerateNextPoNumberAsync(int year, CancellationToken ct = default)
    {
        var prefix = $"PO-{year}-";
        var count = await db.PurchaseOrders.IgnoreQueryFilters()
            .CountAsync(po => po.PoNumber.StartsWith(prefix), ct);
        return $"{prefix}{8900 + count + 1:D4}";
    }

    public async Task AddAsync(PurchaseOrder purchaseOrder, CancellationToken ct = default)
        => await db.PurchaseOrders.AddAsync(purchaseOrder, ct);

    public async Task UpdatePurchaseAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken)
        => await db.PurchaseOrders
            .Where(po => po.Id == purchaseOrder.Id)
            .ExecuteUpdateAsync(data =>
                data.SetProperty(po => po, purchaseOrder), cancellationToken);
}
