using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class TenantRepository(ApplicationDbContext _context) : ITenantRepository
{
    /// <inheritdoc />
    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        await _context.AddAsync(tenant, cancellationToken);
    }
    /// <inheritdoc />
    public async Task<bool> ExistsByTaxVatIdAsync(string taxVatId, CancellationToken cancellationToken)
    {
        return await _context.Tenants.AnyAsync(t => t.TaxVatId == taxVatId, cancellationToken);
    }
    /// <inheritdoc />
    public async Task<GetTenantByIdResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Tenants
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(data => new GetTenantByIdResponseDto(
                data.Name,
                data.TaxVatId,
                data.DefaultCurrency,
                data.CreditLimit,
                data.AvailableCredit
                ))
            .FirstOrDefaultAsync(cancellationToken);
    }
    /// <inheritdoc />
    public async Task<IReadOnlyList<Tenant>> GetVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken)
    {
        //var query = _context.Tenants.IgnoreQueryFilters()
        //    .AsNoTracking()
        //    .Where(t => t.IsActive && t.IsVerified &&
        //               (t.AccountType == AccountType.Supplier || t.AccountType == AccountType.Hybrid));

        //if (!string.IsNullOrWhiteSpace(search))
        //    query = query.Where(t => EF.Functions.ILike(t.Name, $"%{search.Trim()}%"));

        //return await query.OrderBy(t => t.Name).ToListAsync(cancellationToken);

       throw new NotImplementedException("sd");
    }
    /// <inheritdoc />
    public async Task<Tenant?> GetWithWarehousesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Tenants
            .AsNoTracking()
            .Include(t => t.Warehouses)
            .Where(t => t.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpdateTenantAsync(Guid tenantId, Tenant tenant, CancellationToken cancellationToken)
    {
        //await _context.Tenants.ExecuteUpdateAsync(, cancellationToken);
    }
}
