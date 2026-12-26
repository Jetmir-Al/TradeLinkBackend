using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class TenantRepository(ApplicationDbContext context) : ITenantRepository
{
    public Task<GetTenantByIdResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Tenants
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new GetTenantByIdResponseDto(
                t.Name,
                t.TaxVatId,
                t.DefaultCurrency,
                t.CreditLimit,
                t.AvailableCredit))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<TenantProfileDto?> GetProfileByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Tenants
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TenantProfileDto(
                t.Id,
                t.Name,
                t.Description,
                t.LogoUrl,
                t.WebsiteUrl,
                t.ContactEmail,
                t.ContactPhone,
                t.Address,
                t.City,
                t.Country,
                t.PostalCode,
                t.TaxVatId,
                t.AccountType,
                t.IsActive,
                t.CreditLimit,
                t.AvailableCredit,
                t.DefaultCurrency,
                t.IsVerified,
                t.CreatedAt,
                t.UpdatedAt,
                t.Warehouses
                    .OrderByDescending(w => w.IsDefault)
                    .ThenBy(w => w.Name)
                    .Select(w => new WarehouseDto(
                        w.Id,
                        w.Name,
                        w.Address,
                        w.City,
                        w.Country,
                        w.PostalCode,
                        w.IsDefault))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsByTaxVatIdAsync(string taxVatId, CancellationToken cancellationToken) =>
        context.Tenants.AnyAsync(t => t.TaxVatId == taxVatId, cancellationToken);

    public async Task<IReadOnlyList<VerifiedSupplierDto>> GetVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken)
    {
        var query = context.Tenants
            .AsNoTracking()
            .Where(t => t.IsActive
                        && t.IsVerified
                        && (t.AccountType == AccountType.Supplier || t.AccountType == AccountType.Hybrid));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(search);
            query = query.Where(t => EF.Functions.ILike(t.Name, pattern));
        }

        return await query
            .OrderBy(t => t.Name)
            .Select(t => new VerifiedSupplierDto(
                t.Id,
                t.Name,
                t.LogoUrl,
                t.Country,
                t.IsVerified))
            .ToListAsync(cancellationToken);
    }

    public Task<Tenant?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        context.Tenants.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken) =>
        await context.Tenants.AddAsync(tenant, cancellationToken);

    public Task UpdateAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        /// execute update async
        if (context.Entry(tenant).State == EntityState.Detached)
            context.Tenants.Update(tenant);

        return Task.CompletedTask;
    }
}
