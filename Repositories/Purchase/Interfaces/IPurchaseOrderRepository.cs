using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Repositories.Purchase.Interfaces;

public interface IPurchaseOrderRepository
{
    /// <summary>
    /// Projects the tenant's orders filtered by perspective (Buying/Selling/All), status, partner, search, and date range.
    /// </summary>
    Task<PagedResult<OrderListItemDto>> GetPagedOrdersAsync(OrderFilterParams filter, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Assembles a single order detail DTO with tenant summaries, line items, approval logs, and shipments.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<OrderDetailDto?> GetByIdWithDetailsAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Deep-link lookup from Notifications (ActionUrl: "/orders?po=PO-2026-8942") or Global Command Palette (⌘K).
    /// </summary>
    /// <param name="poNumber"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<OrderDetailDto?> GetByPoNumberAsync(string poNumber, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Powers the Pending Approvals queue on the Dashboard and Orders screen for managers/approvers.
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<OrderListItemDto>> GetPendingApprovalsForTenantAsync(Guid buyerTenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Aggregates dashboard KPI counts and monthly spend in the database.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<OrderDashboardStats> GetOrderSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderListItemDto>> GetRecentOrdersAsync(Guid tenantId, int count, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the latest PO number matching the given year prefix so the service can compose the next number.
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    Task<string?> GetLatestPoNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Get for update async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PurchaseOrder?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add purchase order
    /// </summary>
    /// <param name="purchaseOrder"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken);
    /// <summary>
    /// Update purchase async
    /// </summary>
    /// <param name="purchaseOrder"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken);
    /// <summary>
    /// Updates Status (e.g., PendingApproval → Processing → InTransit → Delivered or Disputed), ExpectedDeliveryDate.
    /// </summary>
    /// <param name="purchaseOrder"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>

    Task<bool> UpdateStatusAsync(Guid purchaseOrderId, Guid tenantId, PurchaseOrderStatus status, CancellationToken cancellationToken);
}
