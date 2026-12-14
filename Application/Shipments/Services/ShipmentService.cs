using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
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
    INotificationRepository notificationRepository
    ) : IShipmentService
{
    public async Task ConfirmDeliveryPodAsync(Guid shipmentId, ConfirmDeliveryPodRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");
        var userId = tenantContext.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var shipment = await shipmentRepository.GetByIdWithManifestAsync(shipmentId, cancellationToken)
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
        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(shipment.PurchaseOrderId, cancellationToken);
        if (po is not null)
        {
            var allShipments = await shipmentRepository.GetByPurchaseOrderIdAsync(po.Id, cancellationToken);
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
                po.Status = request.Condition == ReceivingCondition.DamagedOrShort
                    ? PurchaseOrderStatus.Disputed
                    : PurchaseOrderStatus.Delivered;
                await purchaseOrderRepository.UpdatePurchaseAsync(po, cancellationToken);
            }
        }

    }

    public async Task DispatchShipmentAsync(CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(request.PurchaseOrderId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.SupplierTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the supplying organization can dispatch shipments for this order.");

        if (po.Status is not (PurchaseOrderStatus.Processing or PurchaseOrderStatus.InTransit))
            throw new InvalidOperationException($"Cannot ship an order in '{po.Status}' status.");

        var shipmentItems = new List<ShipmentItem>();
        foreach (var line in request.Items)
        {
            var poItem = po.Items.FirstOrDefault(i => i.Id == line.PurchaseOrderItemId)
                ?? throw new KeyNotFoundException($"PO item {line.PurchaseOrderItemId} not found.");

            var alreadyShipped = poItem.ShipmentItems.Sum(si => si.QuantityShipped);
            var remaining = poItem.Quantity - alreadyShipped;

            if (line.QuantityShipped <= 0 || line.QuantityShipped > remaining)
                throw new InvalidOperationException(
                    $"Invalid ship quantity for {poItem.SkuSnapshot}. Remaining unshipped: {remaining}.");

            shipmentItems.Add(new ShipmentItem
            {
                Id = Guid.NewGuid(),
                PurchaseOrderItemId = poItem.Id,
                QuantityShipped = line.QuantityShipped
            });
        }

        var shipmentNumber = await shipmentRepository.GenerateNextShipmentNumberAsync(DateTime.UtcNow.Year, cancellationToken);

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
            CreatedAt = DateTimeOffset.UtcNow,
            Items = shipmentItems
        };

        po.Status = PurchaseOrderStatus.InTransit;
        await purchaseOrderRepository.UpdatePurchaseAsync(po, cancellationToken);
        await shipmentRepository.AddAsync(shipment, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            TenantId = po.BuyerTenantId,
            Category = NotificationCategory.OrderAndApproval,
            Title = $"Shipment Dispatched: {shipment.ShipmentNumber}",
            Message = $"{po.SupplierTenant.Name} shipped {shipment.ShipmentNumber} ({shipment.CarrierName} • {shipment.TrackingNumber}) for {po.PoNumber}.",
            ActionUrl = $"/shipments?shipment={shipment.ShipmentNumber}",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

    }

    public async Task<ShipmentDashboardStats> GetLogisticsStatsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");
        return null;
        //return await shipmentRepository.GetLogisticsSummaryStatsAsync(tenantId, cancellationToken);
    }

    public async Task<Shipment> GetShipmentManifestAsync(Guid id, CancellationToken cancellationToken)
    => await shipmentRepository.GetByIdWithManifestAsync(id, cancellationToken);

    public async Task<PagedResult<Shipment>> GetShipmentsAsync(ShipmentFilterParams filter, CancellationToken cancellationToken)
    => await shipmentRepository.GetPagedShipmentsAsync(filter, cancellationToken);
}
