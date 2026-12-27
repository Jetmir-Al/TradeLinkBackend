using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Repositories.Common;
using TradeLinkBackend.Repositories.Shipments.Interfaces;

namespace TradeLinkBackend.Repositories.Shipments.Repository;

public class ShipmentRepository(ApplicationDbContext context) : IShipmentRepository
{
    public async Task<PagedResult<ShipmentListItemDto>> GetPagedShipmentsAsync(ShipmentFilterParams filter, Guid tenantId, CancellationToken cancellationToken)
    {
        var page = RepositoryQuery.NormalizePage(filter.Page);
        var pageSize = RepositoryQuery.NormalizePageSize(filter.PageSize);

        var query = context.Shipments
            .AsNoTracking()
            .Where(s => s.BuyerTenantId == tenantId || s.SupplierTenantId == tenantId);

        if (filter.Status.HasValue)
            query = query.Where(s => s.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = RepositoryQuery.ToContainsPattern(filter.Search);
            query = query.Where(s =>
                EF.Functions.ILike(s.ShipmentNumber, pattern) ||
                EF.Functions.ILike(s.TrackingNumber, pattern) ||
                EF.Functions.ILike(s.PurchaseOrder.PoNumber, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.ShipmentNumber)
            .Skip(RepositoryQuery.Skip(page, pageSize))
            .Take(pageSize)
            .Select(s => new
            {
                s.Id,
                s.ShipmentNumber,
                PoNumber = s.PurchaseOrder.PoNumber,
                CounterpartyName = s.BuyerTenantId == tenantId
                    ? s.SupplierTenant.Name
                    : s.BuyerTenant.Name,
                s.CarrierName,
                s.TrackingNumber,
                s.Status,
                s.CreatedAt,
                s.DeliveredAt,
                ItemCount = s.Items.Count
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(r => new ShipmentListItemDto(
                r.Id,
                r.ShipmentNumber,
                r.PoNumber,
                r.CounterpartyName,
                r.CarrierName,
                r.TrackingNumber,
                r.Status.ToString(),
                r.CreatedAt,
                r.DeliveredAt,
                r.ItemCount))
            .ToList();

        return new PagedResult<ShipmentListItemDto>(items, page, pageSize, totalCount);
    }

    public async Task<ShipmentDetailDto?> GetByIdWithManifestAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
    {
        var row = await context.Shipments
            .AsNoTracking()
            .Where(s => s.Id == id && (s.BuyerTenantId == tenantId || s.SupplierTenantId == tenantId))
            .Select(s => new
            {
                s.Id,
                s.ShipmentNumber,
                s.PurchaseOrderId,
                PoNumber = s.PurchaseOrder.PoNumber,
                s.Status,
                s.CarrierName,
                s.TrackingNumber,
                s.PalletOrBoxCount,
                s.TotalWeightKg,
                s.IsPartialShipment,
                s.DispatchedAt,
                s.EstimatedArrivalDate,
                s.DeliveredAt,
                ReceiverName = s.ReceiverNameSnapshot ?? (s.ReceivedByUser != null ? s.ReceivedByUser.FullName : null),
                s.ReceivingCondition,
                s.ReceivingNotes,
                s.CreatedAt,
                BuyerTenant = new TenantSummaryDto(
                    s.BuyerTenant.Id,
                    s.BuyerTenant.Name,
                    s.BuyerTenant.LogoUrl,
                    s.BuyerTenant.Country,
                    s.BuyerTenant.IsVerified,
                    s.BuyerTenant.DefaultCurrency,
                    s.BuyerTenant.CreditLimit,
                    s.BuyerTenant.AvailableCredit),
                SupplierTenant = new TenantSummaryDto(
                    s.SupplierTenant.Id,
                    s.SupplierTenant.Name,
                    s.SupplierTenant.LogoUrl,
                    s.SupplierTenant.Country,
                    s.SupplierTenant.IsVerified,
                    s.SupplierTenant.DefaultCurrency,
                    s.SupplierTenant.CreditLimit,
                    s.SupplierTenant.AvailableCredit),
                Items = s.Items
                    .OrderBy(it => it.SkuSnapshot)
                    .Select(it => new ShipmentItemDto(
                        it.Id,
                        it.PurchaseOrderItemId,
                        it.SkuSnapshot,
                        it.ProductNameSnapshot,
                        it.QuantityShipped))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new ShipmentDetailDto(
                row.Id,
                row.ShipmentNumber,
                row.PurchaseOrderId,
                row.PoNumber,
                row.Status.ToString(),
                row.CarrierName,
                row.TrackingNumber,
                row.PalletOrBoxCount,
                row.TotalWeightKg,
                row.IsPartialShipment,
                row.DispatchedAt,
                row.EstimatedArrivalDate,
                row.DeliveredAt,
                row.ReceiverName,
                row.ReceivingCondition,
                row.ReceivingNotes,
                row.CreatedAt,
                row.BuyerTenant,
                row.SupplierTenant,
                row.Items);
    }

    public async Task<IReadOnlyList<ShipmentSummaryDto>> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, Guid tenantId, CancellationToken cancellationToken) =>
        await context.Shipments
            .AsNoTracking()
            .Where(s => s.PurchaseOrderId == purchaseOrderId
                        && (s.BuyerTenantId == tenantId || s.SupplierTenantId == tenantId))
            .OrderBy(s => s.CreatedAt)
            .Select(s => new ShipmentSummaryDto(
                s.Id,
                s.ShipmentNumber,
                s.Status,
                s.CarrierName,
                s.TrackingNumber,
                s.CreatedAt,
                s.DeliveredAt))
            .ToListAsync(cancellationToken);

    public async Task<ShipmentDashboardStats> GetLogisticsSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var baseQuery = context.Shipments
            .AsNoTracking()
            .Where(s => s.BuyerTenantId == tenantId || s.SupplierTenantId == tenantId);

        var now = DateTimeOffset.UtcNow;
        var horizon = now.AddHours(48);

        var counts = await baseQuery
            .GroupBy(_ => 1)
            .Select(g => new
            {
                InTransitCount = g.Count(s =>
                    s.Status == ShipmentStatus.InTransit ||
                    s.Status == ShipmentStatus.AtRegionalHub ||
                    s.Status == ShipmentStatus.OutForDelivery),
                ArrivingWithin48HoursCount = g.Count(s =>
                    s.Status != ShipmentStatus.Delivered &&
                    s.EstimatedArrivalDate != null &&
                    s.EstimatedArrivalDate >= now &&
                    s.EstimatedArrivalDate <= horizon)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (counts is null)
            return new ShipmentDashboardStats(0, 0, 0);

        var partialOrdersCount = await baseQuery
            .Where(s => s.IsPartialShipment)
            .Select(s => s.PurchaseOrderId)
            .Distinct()
            .CountAsync(cancellationToken);

        return new ShipmentDashboardStats(
            counts.InTransitCount,
            counts.ArrivingWithin48HoursCount,
            partialOrdersCount);
    }

    public Task<string?> GetLatestShipmentNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"SHP-{year}-";
        return context.Shipments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.ShipmentNumber.StartsWith(prefix))
            .OrderByDescending(s => s.ShipmentNumber.Length)
            .ThenByDescending(s => s.ShipmentNumber)
            .Select(s => s.ShipmentNumber)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Shipment?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        context.Shipments.FirstOrDefaultAsync(
            s => s.Id == id && (s.BuyerTenantId == tenantId || s.SupplierTenantId == tenantId),
            cancellationToken);

    public async Task AddAsync(Shipment shipment, CancellationToken cancellationToken) =>
        await context.Shipments.AddAsync(shipment, cancellationToken);

    public Task UpdateShipmentAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        // Execute update async
        if (context.Entry(shipment).State == EntityState.Detached)
            context.Shipments.Update(shipment);

        return Task.CompletedTask;
    }
}
