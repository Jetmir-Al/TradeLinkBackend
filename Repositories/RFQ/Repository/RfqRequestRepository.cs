using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.RFQ.Interfaces;

namespace TradeLinkBackend.Repositories.RFQ.Repository;

public class RfqRequestRepository(ApplicationDbContext context) : IRfqRepository
{
    public async Task<PagedResult<RfqListItemDto>> GetPagedRfqsAsync(RfqFilterParams filter, Guid tenantId, CancellationToken cancellationToken)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.RfqRequests
            .AsNoTracking()
            .Where(r => r.BuyerTenantId == tenantId || r.SupplierTenantId == tenantId);

        query = filter.Direction switch
        {
            OrderDirection.Buying => query.Where(r => r.BuyerTenantId == tenantId),
            OrderDirection.Selling => query.Where(r => r.SupplierTenantId == tenantId),
            _ => query
        };

        if (filter.Status.HasValue)
            query = query.Where(r => r.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(r =>
                EF.Functions.ILike(r.RfqNumber, pattern) ||
                EF.Functions.ILike(r.Subject, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await SelectListItems(query)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.RfqNumber)
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<RfqListItemDto>(items, page, pageSize, totalCount);
    }

    public Task<RfqDetailDto?> GetByIdWithItemsAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.RfqRequests
            .AsNoTracking()
            .Where(r => r.Id == id && (r.BuyerTenantId == tenantId || r.SupplierTenantId == tenantId))
            .Select(r => new RfqDetailDto(
                r.Id,
                r.RfqNumber,
                r.Subject,
                r.BuyerTenantId,
                new TenantSummaryDto(
                    r.BuyerTenant.Id,
                    r.BuyerTenant.Name,
                    r.BuyerTenant.LogoUrl,
                    r.BuyerTenant.Country,
                    r.BuyerTenant.IsVerified,
                    r.BuyerTenant.DefaultCurrency,
                    r.BuyerTenant.CreditLimit,
                    r.BuyerTenant.AvailableCredit),
                r.SupplierTenantId,
                new TenantSummaryDto(
                    r.SupplierTenant.Id,
                    r.SupplierTenant.Name,
                    r.SupplierTenant.LogoUrl,
                    r.SupplierTenant.Country,
                    r.SupplierTenant.IsVerified,
                    r.SupplierTenant.DefaultCurrency,
                    r.SupplierTenant.CreditLimit,
                    r.SupplierTenant.AvailableCredit),
                r.CreatedByUserId,
                r.CreatedByUser.FullName,
                r.RequestedPaymentTerms,
                r.DesiredDeliveryDate,
                r.ValidUntil,
                r.TargetTotalAmount,
                r.QuotedTotalAmount,
                r.QuotedFreightAmount,
                r.BuyerNotes,
                r.SupplierNotes,
                r.Status,
                r.ConvertedPurchaseOrderId,
                r.CreatedAt,
                r.Items
                    .OrderBy(it => it.Sku)
                    .ThenBy(it => it.Id)
                    .Select(it => new RfqItemDto(
                        it.Id,
                        it.ProductId,
                        it.Sku,
                        it.ProductDescription,
                        it.RequestedQuantity,
                        it.CatalogListPrice,
                        it.TargetUnitPrice,
                        it.QuotedUnitPrice))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<RfqListItemDto>> GetExpiringRfqsAsync(DateTimeOffset cutoffDate, CancellationToken cancellationToken)
    {
        var query = context.RfqRequests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.ValidUntil <= cutoffDate
                        && (r.Status == RfqStatus.OpenAwaitingQuote
                            || r.Status == RfqStatus.QuoteReceived
                            || r.Status == RfqStatus.CounterOffered));

        return await SelectListItems(query)
            .OrderBy(r => r.ValidUntil)
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetLatestRfqNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"RFQ-{year}-";
        return context.RfqRequests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.RfqNumber.StartsWith(prefix))
            .OrderByDescending(r => r.RfqNumber.Length)
            .ThenByDescending(r => r.RfqNumber)
            .Select(r => r.RfqNumber)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<RfqRequest?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.RfqRequests.FirstOrDefaultAsync(
            r => r.Id == id && (r.BuyerTenantId == tenantId || r.SupplierTenantId == tenantId),
            cancellationToken);

    public async Task AddAsync(RfqRequest rfqRequest, CancellationToken cancellationToken) =>
        await context.RfqRequests.AddAsync(rfqRequest, cancellationToken);

    public Task UpdateAsync(RfqRequest rfqRequest, CancellationToken cancellationToken)
    {
        if (context.Entry(rfqRequest).State == EntityState.Detached)
            context.RfqRequests.Update(rfqRequest);

        return Task.CompletedTask;
    }

    private static IQueryable<RfqListItemDto> SelectListItems(IQueryable<RfqRequest> query) =>
        query.Select(r => new RfqListItemDto(
            r.Id,
            r.RfqNumber,
            r.Subject,
            r.BuyerTenantId,
            r.BuyerTenant.Name,
            r.SupplierTenantId,
            r.SupplierTenant.Name,
            r.Status,
            r.TargetTotalAmount,
            r.QuotedTotalAmount,
            r.ValidUntil,
            r.CreatedAt,
            r.Items.Count));
}
