using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Billing;

namespace TradeLinkBackend.Repositories.Billing.Interfaces;

public interface IInvoiceRepository
{
    /// <summary>
    /// Projects the tenant's invoices (as buyer or supplier) with counterparty name, PO number, filters, and pagination.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<InvoiceListItemDto>> GetPagedInvoicesAsync(InvoiceFilterParams filter, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Projects a single invoice with buyer/supplier summaries and linked PO line items.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<InvoiceDetailDto?> GetByIdWithDetailsAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks whether an invoice has already been issued for a purchase order.
    /// </summary>
    /// <param name="purchaseOrderId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Invoice?> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Aggregates billing KPI totals in the database.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<BillingDashboardStats> GetBillingSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns Open invoices past DueDate so status can transition to Overdue.
    /// </summary>
    /// <param name="asOfUtc"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(DateTimeOffset asOfUtc, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the latest invoice number matching the given year prefix so the service can compose the next number.
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    Task<string?> GetLatestInvoiceNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Get invoice for update
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Invoice?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add invoice async
    /// </summary>
    /// <param name="invoice"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);
    /// <summary>
    /// Update invoice async
    /// </summary>
    /// <param name="invoice"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken);
}
