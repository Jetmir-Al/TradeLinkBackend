using Microsoft.EntityFrameworkCore;
using System.Data;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class WarehouseRepository(ApplicationDbContext db) : IWarehouseRepository
{
    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(Guid tenantId, CancellationToken ct = default)
        => await db.Warehouses
            .AsNoTracking()
            .Where(w => w.TenantId == tenantId)
            .OrderByDescending(w => w.IsDefault)
            .ThenBy(w => w.Name)
            .ToListAsync(ct);

    public Task<Warehouse?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default)
        => db.Warehouses
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == id, ct);

    public Task<Warehouse?> GetDefaultWarehouseAsync(CancellationToken ct = default)
        => db.Warehouses
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IsDefault, ct);

    public Task ClearDefaultFlagAsync(CancellationToken ct = default)
        => db.Warehouses
            .Where(w => w.IsDefault)
            .ExecuteUpdateAsync(s => 
                s.SetProperty(w => w.IsDefault, false), ct);

    public async Task AddAsync(Warehouse warehouse, CancellationToken ct = default)
        => await db.Warehouses.AddAsync(warehouse, ct);

    public async Task RemoveAsync(Guid warehouseId, CancellationToken cancellationToken)
        => await db.Warehouses
            .Where(data => data.Id == warehouseId)
            .ExecuteDeleteAsync(cancellationToken);

    public async Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        //left to update
        //await db.Warehouses
        //    .Where(data => data.Id == warehouse.Id)
        //    .ExecuteUpdateAsync(data =>
        //        data.SetProperty(d => d, warehouse),
        //    cancellationToken);
    }
}
