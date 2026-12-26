using TradeLinkBackend.Application.Shipments.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Domain.Models.Shipments;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Purchase.Interfaces;
using TradeLinkBackend.Repositories.Shipments.Interfaces;

namespace TradeLinkBackend.Application.Shipments.Services;

public class ShipmentService(
    ITenantContext tenantContext,
    IShipmentRepository shipmentRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    INotificationRepository notificationRepository,
    IUnitOfWork unitOfWork) : IShipmentService
{
    public async Task ConfirmDeliveryPodAsync(Guid shipmentId, ConfirmDeliveryPodRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");
        var userId = tenantContext.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var shipment = await shipmentRepository.GetForUpdateAsync(shipmentId, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Shipment not found.");

        if (shipment.BuyerTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the receiving buyer organization can confirm delivery.");

        if (shipment.Status == ShipmentStatus.Delivered)
            throw new InvalidOperationException("Shipment has already been marked as delivered.");

        shipment.Status = ShipmentStatus.Delivered;
        shipment.DeliveredAt = DateTimeOffset.UtcNow;
        shipment.ReceivedByUserId = userId;
        shipment.ReceivingCondition = request.Condition;
        shipment.ReceivingNotes = request.ReceivingNotes?.Trim();

        await shipmentRepository.UpdateShipmentAsync(shipment, cancellationToken);

        // Check if the parent PurchaseOrder is now 100% fulfilled
        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(shipment.PurchaseOrderId, tenantId, cancellationToken);
        if (po is not null)
        {
            var allShipments = await shipmentRepository.GetByPurchaseOrderIdAsync(po.Id, tenantId, cancellationToken);
            var deliveredShipmentIds = allShipments
                .Where(s => s.Status == ShipmentStatus.Delivered || s.Id == shipment.Id)
                .Select(s => s.Id)
                .ToHashSet();

            var fullyDelivered = po.Items.All(item =>
                item.ShipmentItems
                    .Where(si => deliveredShipmentIds.Contains(si.ShipmentId))
                    .Sum(si => si.QuantityShipped) >= item.Quantity);

            if (fullyDelivered)
            {
                var nextStatus = request.Condition == ReceivingCondition.DamagedOrShort
                    ? PurchaseOrderStatus.Disputed
                    : PurchaseOrderStatus.Delivered;
                await purchaseOrderRepository.UpdateStatusAsync(po.Id, tenantId, nextStatus, cancellationToken);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DispatchShipmentAsync(CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(request.PurchaseOrderId, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.SupplierTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the supplying organization can dispatch shipments for this order.");

        if (po.Status is not (PurchaseOrderStatus.Processing or PurchaseOrderStatus.InTransit))
            throw new InvalidOperationException($"Cannot ship an order in '{po.Status}' status.");

        var shipmentItems = new List<ShipmentItem>();
        var pendingQuantities = new Dictionary<Guid, int>();

        foreach (var line in request.Items)
        {
            var poItem = po.Items.FirstOrDefault(i => i.Id == line.PurchaseOrderItemId)
                ?? throw new KeyNotFoundException($"PO item {line.PurchaseOrderItemId} not found.");

            var alreadyShipped = poItem.ShipmentItems.Sum(si => si.QuantityShipped)
                                 + pendingQuantities.GetValueOrDefault(poItem.Id);
            var remaining = poItem.Quantity - alreadyShipped;

            if (line.QuantityShipped <= 0 || line.QuantityShipped > remaining)
                throw new InvalidOperationException(
                    $"Invalid ship quantity for {poItem.SkuSnapshot}. Remaining unshipped: {remaining}.");

            pendingQuantities[poItem.Id] = pendingQuantities.GetValueOrDefault(poItem.Id) + line.QuantityShipped;

            shipmentItems.Add(new ShipmentItem
            {
                Id = Guid.NewGuid(),
                PurchaseOrderItemId = poItem.Id,
                SkuSnapshot = poItem.SkuSnapshot,
                ProductNameSnapshot = poItem.ProductNameSnapshot,
                QuantityShipped = line.QuantityShipped
            });
        }

        var isPartial = po.Items.Any(item =>
            item.ShipmentItems.Sum(si => si.QuantityShipped) + pendingQuantities.GetValueOrDefault(item.Id) < item.Quantity);

        var now = DateTimeOffset.UtcNow;
        var shipmentNumber = await GenerateNextShipmentNumberAsync(now.Year, cancellationToken);

        var shipment = new Shipment
        {
            Id = Guid.NewGuid(),
            ShipmentNumber = shipmentNumber,
            PurchaseOrderId = po.Id,
            BuyerTenantId = po.BuyerTenantId,
            SupplierTenantId = po.SupplierTenantId,
            CarrierName = request.CarrierName.Trim(),
            TrackingNumber = request.TrackingNumber.Trim(),
            Status = ShipmentStatus.InTransit,
            TotalWeightKg = request.TotalWeightKg,
            IsPartialShipment = isPartial,
            DispatchedAt = now,
            CreatedAt = now,
            Items = shipmentItems
        };

        await purchaseOrderRepository.UpdateStatusAsync(po.Id, tenantId, PurchaseOrderStatus.InTransit, cancellationToken);
        await shipmentRepository.AddAsync(shipment, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            TenantId = po.BuyerTenantId,
            Category = NotificationCategory.OrderAndApproval,
            Title = $"Shipment Dispatched: {shipment.ShipmentNumber}",
            Message = $"{po.SupplierTenant.Name} shipped {shipment.ShipmentNumber} ({shipment.CarrierName} • {shipment.TrackingNumber}) for {po.PoNumber}.",
            ActionUrl = $"/shipments?shipment={shipment.ShipmentNumber}",
            IsRead = false,
            CreatedAt = now
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<ShipmentDashboardStats> GetLogisticsStatsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await shipmentRepository.GetLogisticsSummaryStatsAsync(tenantId, cancellationToken);
    }

    public async Task<ShipmentDetailDto> GetShipmentManifestAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await shipmentRepository.GetByIdWithManifestAsync(id, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Shipment not found.");
    }

    public async Task<PagedResult<ShipmentListItemDto>> GetShipmentsAsync(
        ShipmentFilterParams filter, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await shipmentRepository.GetPagedShipmentsAsync(filter, tenantId, cancellationToken);
    }

    private async Task<string> GenerateNextShipmentNumberAsync(int year, CancellationToken cancellationToken)
    {
        var latest = await shipmentRepository.GetLatestShipmentNumberAsync(year, cancellationToken);
        var next = 3001;

        if (latest is not null)
        {
            var lastDash = latest.LastIndexOf('-');
            if (lastDash >= 0 && int.TryParse(latest[(lastDash + 1)..], out var sequence))
                next = sequence + 1;
        }

        return $"SHP-{year}-{next:D4}";
    }
}
