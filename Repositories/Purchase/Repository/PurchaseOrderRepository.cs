using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Purchase;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Repositories.Purchase.Repository;

public class PurchaseOrderRepository(ApplicationDbContext context) : IPurchaseOrderRepository
{
    public async Task<PagedResult<OrderListItemDto>> GetPagedOrdersAsync(
        OrderFilterParams filter, Guid tenantId, CancellationToken cancellationToken)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId);

        query = filter.Direction switch
        {
            OrderDirection.Buying => query.Where(po => po.BuyerTenantId == tenantId),
            OrderDirection.Selling => query.Where(po => po.SupplierTenantId == tenantId),
            _ => query
        };

        if (filter.Status.HasValue)
            query = query.Where(po => po.Status == filter.Status.Value);

        if (filter.PartnerTenantId.HasValue)
        {
            var partnerTenantId = filter.PartnerTenantId.Value;
            query = query.Where(po => po.BuyerTenantId == partnerTenantId || po.SupplierTenantId == partnerTenantId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(po =>
                EF.Functions.ILike(po.PoNumber, pattern) ||
                (po.PoReference != null && EF.Functions.ILike(po.PoReference, pattern)));
        }

        if (filter.FromDate.HasValue)
            query = query.Where(po => po.CreatedAt >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(po => po.CreatedAt <= filter.ToDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await SelectListItems(query, tenantId)
            .OrderByDescending(po => po.CreatedAt)
            .ThenByDescending(po => po.PoNumber)
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderListItemDto>(items, page, pageSize, totalCount);
    }

    public async Task<OrderDetailDto?> GetByIdWithDetailsAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
    {
        var header = await context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.Id == id && (po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId))
            .Select(po => new
            {
                po.Id,
                po.PoNumber,
                po.PoReference,
                po.Status,
                po.PaymentTerms,
                po.ShippingAddressSnapshot,
                po.SubtotalAmount,
                po.DiscountAmount,
                po.FreightAmount,
                po.TaxAmount,
                po.GrandTotal,
                po.SourceRfqRequestId,
                po.ExpectedDeliveryDate,
                po.CreatedAt,
                po.BuyerTenantId,
                BuyerTenant = new TenantSummaryDto(
                    po.BuyerTenant.Id,
                    po.BuyerTenant.Name,
                    po.BuyerTenant.LogoUrl,
                    po.BuyerTenant.Country,
                    po.BuyerTenant.IsVerified,
                    po.BuyerTenant.DefaultCurrency,
                    po.BuyerTenant.CreditLimit,
                    po.BuyerTenant.AvailableCredit),
                po.SupplierTenantId,
                SupplierTenant = new TenantSummaryDto(
                    po.SupplierTenant.Id,
                    po.SupplierTenant.Name,
                    po.SupplierTenant.LogoUrl,
                    po.SupplierTenant.Country,
                    po.SupplierTenant.IsVerified,
                    po.SupplierTenant.DefaultCurrency,
                    po.SupplierTenant.CreditLimit,
                    po.SupplierTenant.AvailableCredit),
                po.CreatedByUserId,
                CreatedByUserName = po.CreatedByUser.FullName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (header is null)
            return null;

        var items = await context.PurchaseOrderItems
            .AsNoTracking()
            .Where(i => i.PurchaseOrderId == id)
            .OrderBy(i => i.SkuSnapshot)
            .ThenBy(i => i.Id)
            .Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.SkuSnapshot,
                i.ProductNameSnapshot,
                i.Quantity,
                i.AppliedUnitPrice,
                i.LineTotal,
                i.ShipmentItems
                    .OrderBy(si => si.ShipmentId)
                    .Select(si => new OrderItemShipmentDto(si.ShipmentId, si.QuantityShipped))
                    .ToList()))
            .ToListAsync(cancellationToken);

        var approvalLogs = await context.OrderApprovalLogs
            .AsNoTracking()
            .Where(l => l.PurchaseOrderId == id)
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .Select(l => new OrderApprovalLogDto(
                l.Id,
                l.PurchaseOrderId,
                l.PurchaseOrder.PoNumber,
                l.ActionByUserId,
                l.ActionByUser.FullName,
                l.Action,
                l.Comment,
                l.CreatedAt))
            .ToListAsync(cancellationToken);

        var shipments = await context.Shipments
            .AsNoTracking()
            .Where(s => s.PurchaseOrderId == id)
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.ShipmentNumber)
            .Select(s => new ShipmentSummaryDto(
                s.Id,
                s.ShipmentNumber,
                s.Status,
                s.CarrierName,
                s.TrackingNumber,
                s.CreatedAt,
                s.DeliveredAt))
            .ToListAsync(cancellationToken);

        return new OrderDetailDto(
            header.Id,
            header.PoNumber,
            header.PoReference,
            header.Status,
            header.PaymentTerms,
            header.ShippingAddressSnapshot,
            header.SubtotalAmount,
            header.DiscountAmount,
            header.FreightAmount,
            header.TaxAmount,
            header.GrandTotal,
            header.SourceRfqRequestId,
            header.ExpectedDeliveryDate,
            header.CreatedAt,
            header.BuyerTenantId,
            header.BuyerTenant,
            header.SupplierTenantId,
            header.SupplierTenant,
            header.CreatedByUserId,
            header.CreatedByUserName,
            items,
            approvalLogs,
            shipments);
    }

    public async Task<OrderDetailDto?> GetByPoNumberAsync(
        string poNumber, Guid tenantId, CancellationToken cancellationToken)
    {
        var normalizedPoNumber = poNumber.Trim();
        var orderId = await context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.PoNumber == normalizedPoNumber
                         && (po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId))
            .Select(po => (Guid?)po.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return orderId is null
            ? null
            : await GetByIdWithDetailsAsync(orderId.Value, tenantId, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderListItemDto>> GetPendingApprovalsForTenantAsync(
        Guid buyerTenantId, CancellationToken cancellationToken)
    {
        var query = context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.BuyerTenantId == buyerTenantId && po.Status == PurchaseOrderStatus.PendingApproval);

        return await SelectListItems(query, buyerTenantId)
            .OrderByDescending(po => po.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderDashboardStats> GetOrderSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

        var stats = await context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId)
            .GroupBy(_ => 1)
            .Select(g => new OrderDashboardStats(
                g.Count(po => po.Status == PurchaseOrderStatus.Processing || po.Status == PurchaseOrderStatus.InTransit),
                g.Count(po => po.BuyerTenantId == tenantId && po.Status == PurchaseOrderStatus.PendingApproval),
                g.Count(po => po.Status == PurchaseOrderStatus.InTransit),
                g.Where(po => po.BuyerTenantId == tenantId && po.CreatedAt >= monthStart)
                    .Sum(po => (decimal?)po.GrandTotal) ?? 0m))
            .FirstOrDefaultAsync(cancellationToken);

        return stats ?? new OrderDashboardStats(0, 0, 0, 0m);
    }

    public async Task<IReadOnlyList<OrderListItemDto>> GetRecentOrdersAsync(Guid tenantId, int count, CancellationToken cancellationToken)
    {
        var take = count < 1 ? 5 : Math.Min(count, 50);

        var query = context.PurchaseOrders
            .AsNoTracking()
            .Where(po => po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId);

        return await SelectListItems(query, tenantId)
            .OrderByDescending(po => po.CreatedAt)
            .ThenByDescending(po => po.PoNumber)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetLatestPoNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"PO-{year}-";
        return context.PurchaseOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(po => po.PoNumber.StartsWith(prefix))
            .OrderByDescending(po => po.PoNumber.Length)
            .ThenByDescending(po => po.PoNumber)
            .Select(po => po.PoNumber)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<PurchaseOrder?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.PurchaseOrders.FirstOrDefaultAsync(
            po => po.Id == id && (po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId),
            cancellationToken);

    public async Task AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken) =>
        await context.PurchaseOrders.AddAsync(purchaseOrder, cancellationToken);

    public Task UpdateAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken)
    {
        // execute update async
        if (context.Entry(purchaseOrder).State == EntityState.Detached)
            context.PurchaseOrders.Update(purchaseOrder);

        return Task.CompletedTask;
    }

    public async Task<bool> UpdateStatusAsync(Guid purchaseOrderId, Guid tenantId, PurchaseOrderStatus status, CancellationToken cancellationToken)
    {
        var order = await context.PurchaseOrders.FirstOrDefaultAsync(
            po => po.Id == purchaseOrderId && (po.BuyerTenantId == tenantId || po.SupplierTenantId == tenantId),
            cancellationToken);

        if (order is null)
            return false;

        order.Status = status;
        return true;
    }

    private static IQueryable<OrderListItemDto> SelectListItems(IQueryable<PurchaseOrder> query, Guid tenantId) =>
        query.Select(po => new OrderListItemDto(
            po.Id,
            po.PoNumber,
            po.PoReference,
            po.BuyerTenantId,
            po.BuyerTenant.Name,
            po.SupplierTenantId,
            po.SupplierTenant.Name,
            po.BuyerTenantId == tenantId ? po.SupplierTenant.Name : po.BuyerTenant.Name,
            po.Status,
            po.PaymentTerms,
            po.GrandTotal,
            po.ExpectedDeliveryDate,
            po.CreatedAt,
            po.Items.Count));
}
