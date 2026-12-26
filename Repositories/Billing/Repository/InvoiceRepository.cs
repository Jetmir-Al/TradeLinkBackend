using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Common;

namespace TradeLinkBackend.Repositories.Billing.Repository;

public class InvoiceRepository(ApplicationDbContext context) : IInvoiceRepository
{
    public async Task<PagedResult<InvoiceListItemDto>> GetPagedInvoicesAsync(
        InvoiceFilterParams filter, Guid tenantId, CancellationToken cancellationToken)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.Invoices
            .AsNoTracking()
            .Where(i => i.BuyerTenantId == tenantId || i.SupplierTenantId == tenantId);

        query = filter.Direction switch
        {
            OrderDirection.Buying => query.Where(i => i.BuyerTenantId == tenantId),
            OrderDirection.Selling => query.Where(i => i.SupplierTenantId == tenantId),
            _ => query
        };

        if (filter.Status.HasValue)
            query = query.Where(i => i.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(i =>
                EF.Functions.ILike(i.InvoiceNumber, pattern) ||
                EF.Functions.ILike(i.PurchaseOrder.PoNumber, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(i => i.IssueDate)
            .ThenByDescending(i => i.InvoiceNumber)
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .Select(i => new
            {
                i.Id,
                i.InvoiceNumber,
                PoNumber = i.PurchaseOrder.PoNumber,
                CounterpartyName = i.BuyerTenantId == tenantId
                    ? i.SupplierTenant.Name
                    : i.BuyerTenant.Name,
                i.Status,
                i.TotalAmount,
                i.AmountPaid,
                i.DueDate
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(r => new InvoiceListItemDto(
                r.Id,
                r.InvoiceNumber,
                r.PoNumber,
                r.CounterpartyName,
                r.Status.ToString(),
                r.TotalAmount,
                r.AmountPaid,
                r.DueDate))
            .ToList();

        return new PagedResult<InvoiceListItemDto>(items, page, pageSize, totalCount);
    }

    public async Task<InvoiceDetailDto?> GetByIdWithDetailsAsync(
        Guid id, Guid tenantId, CancellationToken cancellationToken)
    {
        var row = await context.Invoices
            .AsNoTracking()
            .Where(i => i.Id == id && (i.BuyerTenantId == tenantId || i.SupplierTenantId == tenantId))
            .Select(i => new
            {
                i.Id,
                i.InvoiceNumber,
                i.Status,
                i.IssueDate,
                i.DueDate,
                i.TotalAmount,
                i.AmountPaid,
                i.WireReferenceNumber,
                i.PaidAt,
                i.PurchaseOrderId,
                PoNumber = i.PurchaseOrder.PoNumber,
                i.PurchaseOrder.PoReference,
                BuyerTenant = new TenantSummaryDto(
                    i.BuyerTenant.Id,
                    i.BuyerTenant.Name,
                    i.BuyerTenant.LogoUrl,
                    i.BuyerTenant.Country,
                    i.BuyerTenant.IsVerified,
                    i.BuyerTenant.DefaultCurrency,
                    i.BuyerTenant.CreditLimit,
                    i.BuyerTenant.AvailableCredit),
                SupplierTenant = new TenantSummaryDto(
                    i.SupplierTenant.Id,
                    i.SupplierTenant.Name,
                    i.SupplierTenant.LogoUrl,
                    i.SupplierTenant.Country,
                    i.SupplierTenant.IsVerified,
                    i.SupplierTenant.DefaultCurrency,
                    i.SupplierTenant.CreditLimit,
                    i.SupplierTenant.AvailableCredit),
                Items = i.PurchaseOrder.Items
                    .OrderBy(it => it.SkuSnapshot)
                    .Select(it => new InvoiceOrderItemDto(
                        it.Id,
                        it.SkuSnapshot,
                        it.ProductNameSnapshot,
                        it.Quantity,
                        it.AppliedUnitPrice,
                        it.LineTotal))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new InvoiceDetailDto(
                row.Id,
                row.InvoiceNumber,
                row.Status.ToString(),
                row.IssueDate,
                row.DueDate,
                row.TotalAmount,
                row.AmountPaid,
                row.WireReferenceNumber,
                row.PaidAt,
                row.PurchaseOrderId,
                row.PoNumber,
                row.PoReference,
                row.BuyerTenant,
                row.SupplierTenant,
                row.Items);
    }

    public Task<Invoice?> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken) =>
        context.Invoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.PurchaseOrderId == purchaseOrderId, cancellationToken);

    public async Task<BillingDashboardStats> GetBillingSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

        var stats = await context.Invoices
            .AsNoTracking()
            .Where(i => i.BuyerTenantId == tenantId || i.SupplierTenantId == tenantId)
            .GroupBy(_ => 1)
            .Select(g => new BillingDashboardStats(
                g.Where(i => i.BuyerTenantId == tenantId && i.Status == InvoiceStatus.Open)
                    .Sum(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0m,
                g.Where(i => i.SupplierTenantId == tenantId && i.Status == InvoiceStatus.Open)
                    .Sum(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0m,
                g.Where(i => i.Status == InvoiceStatus.Overdue)
                    .Sum(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0m,
                g.Where(i => i.Status == InvoiceStatus.Paid && i.PaidAt >= monthStart)
                    .Sum(i => (decimal?)i.TotalAmount) ?? 0m))
            .FirstOrDefaultAsync(cancellationToken);

        return stats ?? new BillingDashboardStats(0m, 0m, 0m, 0m);
    }

    public async Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(
        DateTimeOffset asOfUtc, CancellationToken cancellationToken) =>
        await context.Invoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => i.Status == InvoiceStatus.Open && i.DueDate < asOfUtc)
            .OrderBy(i => i.DueDate)
            .ToListAsync(cancellationToken);

    public Task<string?> GetLatestInvoiceNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"INV-{year}-";
        return context.Invoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => i.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(i => i.InvoiceNumber.Length)
            .ThenByDescending(i => i.InvoiceNumber)
            .Select(i => i.InvoiceNumber)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Invoice?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.Invoices.FirstOrDefaultAsync(
            i => i.Id == id && (i.BuyerTenantId == tenantId || i.SupplierTenantId == tenantId),
            cancellationToken);

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken) =>
        await context.Invoices.AddAsync(invoice, cancellationToken);

    public Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        //left to update with execute update async if needed
        if (context.Entry(invoice).State == EntityState.Detached)
            context.Invoices.Update(invoice);

        return Task.CompletedTask;
    }
}
