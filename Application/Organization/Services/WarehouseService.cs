using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class WarehouseService(
    ITenantContext tenantContext,
    IWarehouseRepository warehouseRepository,
    IUnitOfWork unitOfWork) : IWarehouseService
{
    public async Task CreateWarehouseAsync(AddWarehouseRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var hasExisting = await warehouseRepository.ExistsAsync(tenantId, cancellationToken);
        var shouldBeDefault = request.IsDefault || !hasExisting;

        if (shouldBeDefault)
            await warehouseRepository.ClearDefaultFlagAsync(tenantId, cancellationToken);

        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Country = request.Country.Trim(),
            PostalCode = request.PostalCode.Trim(),
            IsDefault = shouldBeDefault,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await warehouseRepository.AddAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteWarehouseAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        await warehouseRepository.RemoveAsync(tenantId, id, cancellationToken);
    }

    public async Task<IReadOnlyList<WarehouseDto>> GetWarehousesAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await warehouseRepository.GetAllAsync(tenantId, cancellationToken);
    }

    public async Task SetDefaultWarehouseAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var warehouse = await warehouseRepository.GetByIdAsync(tenantId, id, cancellationToken)
            ?? throw new KeyNotFoundException("Warehouse not found.");

        await warehouseRepository.ClearDefaultFlagAsync(tenantId, cancellationToken);
        warehouse.IsDefault = true;

        await warehouseRepository.UpdateAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateWarehouseAsync(Guid id, AddWarehouseRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var warehouse = await warehouseRepository.GetByIdAsync(tenantId, id, cancellationToken)
            ?? throw new KeyNotFoundException("Warehouse not found.");

        if (request.IsDefault && !warehouse.IsDefault)
            await warehouseRepository.ClearDefaultFlagAsync(tenantId, cancellationToken);

        warehouse.Name = request.Name.Trim();
        warehouse.Address = request.Address.Trim();
        warehouse.City = request.City.Trim();
        warehouse.Country = request.Country.Trim();
        warehouse.PostalCode = request.PostalCode.Trim();
        warehouse.IsDefault = request.IsDefault;

        await warehouseRepository.UpdateAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
