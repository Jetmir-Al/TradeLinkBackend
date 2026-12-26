using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class WarehouseRepository(ApplicationDbContext context) : IWarehouseRepository
{
    public async Task<IReadOnlyList<WarehouseDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.Warehouses
            .AsNoTracking()
            .Where(w => w.TenantId == tenantId)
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
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(Guid tenantId, CancellationToken cancellationToken) =>
        context.Warehouses.AnyAsync(w => w.TenantId == tenantId, cancellationToken);

    public Task<Warehouse?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken) =>
        context.Warehouses.FirstOrDefaultAsync(w => w.Id == id && w.TenantId == tenantId, cancellationToken);

    public Task<WarehouseDto?> GetDefaultWarehouseAsync(Guid tenantId, CancellationToken cancellationToken) =>
        context.Warehouses
            .AsNoTracking()
            .Where(w => w.TenantId == tenantId && w.IsDefault)
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseDto(
                w.Id,
                w.Name,
                w.Address,
                w.City,
                w.Country,
                w.PostalCode,
                w.IsDefault))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task ClearDefaultFlagAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var defaultWarehouses = await context.Warehouses
            .Where(w => w.TenantId == tenantId && w.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var warehouse in defaultWarehouses)
            warehouse.IsDefault = false;
    }

    public async Task AddAsync(Warehouse warehouse, CancellationToken cancellationToken) =>
        await context.Warehouses.AddAsync(warehouse, cancellationToken);

    public Task UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        // execute update async
        if (context.Entry(warehouse).State == EntityState.Detached)
            context.Warehouses.Update(warehouse);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid tenantId, Guid warehouseId, CancellationToken cancellationToken) =>
        context.Warehouses
            .Where(w => w.Id == warehouseId && w.TenantId == tenantId)
            .ExecuteDeleteAsync(cancellationToken);
}
