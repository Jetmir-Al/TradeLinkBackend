using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Purchase;

namespace TradeLinkBackend.Repositories.Purchase.Interfaces;

public interface IPurchaseOrderRepository
{
    /// <summary>
    /// Powers /orders table with AsNoTracking(), BuyerTenant & SupplierTenant included, status tabs (PendingApproval, Processing, InTransit, Delivered, Disputed), role perspective (All, Buying, Selling), and PoNumber / PoReference search.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<PurchaseOrder>> GetPagedOrdersAsync(OrderFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens Order Detail Modal with Items, ApprovalLogs (including ActionByUser), Shipments, BuyerTenant, and SupplierTenant loaded.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PurchaseOrder?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Deep-link lookup from Notifications (ActionUrl: "/orders?po=PO-2026-8942") or Global Command Palette (⌘K).
    /// </summary>
    /// <param name="poNumber"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PurchaseOrder?> GetByPoNumberAsync(string poNumber, CancellationToken cancellationToken);
    /// <summary>
    /// Powers the Pending Approvals queue on the Dashboard and Orders screen for managers/approvers.
    /// </summary>
    /// <param name="buyerTenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<PurchaseOrder>> GetPendingApprovalsForTenantAsync(Guid buyerTenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Aggregates Dashboard KPI cards in a single DB query: ActiveOrdersCount, PendingApprovalCount, TotalMonthlySpend, and InTransitCount.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<OrderDashboardStats> GetOrderSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Populates the Recent Purchase Orders;
    /// </summary>
    /// <param name="count">Default 5</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<PurchaseOrder>> GetRecentOrdersAsync(int count, CancellationToken cancellationToken);
    /// <summary>
    /// Generates sequential unique PO numbers (e.g., "PO-2026-8943").
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string> GenerateNextPoNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Creates a new PO (along with its Items and initial "Submitted" OrderApprovalLog) from Quick Order, Cart, or RFQ conversion.
    /// </summary>
    /// <param name="purchaseOrder"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken);
    /// <summary>
    /// Updates Status (e.g., PendingApproval → Processing → InTransit → Delivered or Disputed), ExpectedDeliveryDate.
    /// </summary>
    /// <param name="purchaseOrder"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdatePurchaseAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken);

}
