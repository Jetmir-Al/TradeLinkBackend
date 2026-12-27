using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Trading;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.Trading.Interfaces;

namespace TradeLinkBackend.Repositories.Trading.Repository;

public class TradingPartnershipRepository(ApplicationDbContext context) : ITradingPartnershipRepository
{
    public async Task<IReadOnlyList<PartnershipDto>> GetPartnershipsAsync(PartnerFilterParams filter, Guid tenantId, CancellationToken cancellationToken)
    {
        var query = context.TradingPartnerships
            .AsNoTracking()
            .Where(tp => tp.BuyerTenantId == tenantId || tp.SupplierTenantId == tenantId);

        query = filter.Role switch
        {
            PartnerRoleFilter.Suppliers => query.Where(tp => tp.BuyerTenantId == tenantId),
            PartnerRoleFilter.Buyers => query.Where(tp => tp.SupplierTenantId == tenantId),
            _ => query
        };

        if (filter.Status.HasValue)
            query = query.Where(tp => tp.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(tp =>
                EF.Functions.ILike(tp.BuyerTenant.Name, pattern) ||
                EF.Functions.ILike(tp.SupplierTenant.Name, pattern));
        }

        var ordered = query
            .OrderBy(tp => tp.BuyerTenantId == tenantId ? tp.SupplierTenant.Name : tp.BuyerTenant.Name)
            .ThenBy(tp => tp.Id);

        return await SelectPartnerships(ordered).ToListAsync(cancellationToken);
    }

    public Task<PartnershipDto?> GetByIdAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        SelectPartnerships(context.TradingPartnerships
                .AsNoTracking()
                .Where(tp => tp.Id == id && (tp.BuyerTenantId == tenantId || tp.SupplierTenantId == tenantId)))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<PartnershipDto?> GetByTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken) =>
        SelectPartnerships(context.TradingPartnerships
                .AsNoTracking()
                .Where(tp => tp.BuyerTenantId == buyerTenantId && tp.SupplierTenantId == supplierTenantId))
            .OrderByDescending(tp => tp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsBetweenTenantsAsync(Guid buyerTenantId, Guid supplierTenantId, CancellationToken cancellationToken) =>
        context.TradingPartnerships
            .AsNoTracking()
            .AnyAsync(
                tp => tp.BuyerTenantId == buyerTenantId && tp.SupplierTenantId == supplierTenantId,
                cancellationToken);

    public Task<TradingPartnership?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.TradingPartnerships.FirstOrDefaultAsync(
            tp => tp.Id == id && (tp.BuyerTenantId == tenantId || tp.SupplierTenantId == tenantId),
            cancellationToken);

    public async Task AddAsync(TradingPartnership partnership, CancellationToken cancellationToken) =>
        await context.TradingPartnerships.AddAsync(partnership, cancellationToken);

    public Task UpdateAsync(TradingPartnership partnership, CancellationToken cancellationToken)
    {
        /// Execute update async -> use that
        if (context.Entry(partnership).State == EntityState.Detached)
            context.TradingPartnerships.Update(partnership);

        return Task.CompletedTask;
    }

    private static IQueryable<PartnershipDto> SelectPartnerships(IQueryable<TradingPartnership> query) =>
        query.Select(tp => new PartnershipDto(
            tp.Id,
            tp.BuyerTenantId,
            new TenantSummaryDto(
                tp.BuyerTenant.Id,
                tp.BuyerTenant.Name,
                tp.BuyerTenant.LogoUrl,
                tp.BuyerTenant.Country,
                tp.BuyerTenant.IsVerified,
                tp.BuyerTenant.DefaultCurrency,
                tp.BuyerTenant.CreditLimit,
                tp.BuyerTenant.AvailableCredit),
            tp.SupplierTenantId,
            new TenantSummaryDto(
                tp.SupplierTenant.Id,
                tp.SupplierTenant.Name,
                tp.SupplierTenant.LogoUrl,
                tp.SupplierTenant.Country,
                tp.SupplierTenant.IsVerified,
                tp.SupplierTenant.DefaultCurrency,
                tp.SupplierTenant.CreditLimit,
                tp.SupplierTenant.AvailableCredit),
            tp.PaymentTerms,
            tp.OnTimeSlaRate,
            tp.Status,
            tp.CreatedAt));
}
