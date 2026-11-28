using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Billing;

namespace TradeLinkBackend.Repositories.Billing.Interfaces;

public interface IInvoiceRepository
{
    /// <summary>
    /// Powers /billing ledger with PurchaseOrder, BuyerTenant, and SupplierTenant included, status filter tabs (Open, Overdue, Paid, Voided), and InvoiceNumber / PoNumber search.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<Invoice>> GetPagedInvoicesAsync(InvoiceFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens Invoice Detail & Payment Modal with linked PurchaseOrder line items and WireReferenceNumber.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Invoice?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Checks whether an invoice has already been issued for a delivered PO.
    /// </summary>
    /// <param name="purchaseOrderId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Invoice?> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken);
    /// <summary>
    /// Aggregates /billing & Dashboard financial cards: TotalOpenReceivables, TotalOpenPayables, OverdueAmount, and PaidThisMonth.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<BillingDashboardStats> GetBillingSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Identifies Open invoices past DueDate so status can transition to InvoiceStatus.Overdue and trigger alerts.
    /// </summary>
    /// <param name="asOfUtc"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(DateTimeOffset asOfUtc, CancellationToken cancellationToken);
    /// <summary>
    /// Generates sequential unique invoice numbers (e.g., "INV-2026-4110").
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string> GenerateNextInvoiceNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Issues an invoice upon PO processing or POD receiving confirmation.
    /// </summary>
    /// <param name="invoice"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);
    /// <summary>
    /// Records wire/ACH settlement (AmountPaid, WireReferenceNumber, PaidAt, Status = InvoiceStatus.Paid).
    /// </summary>
    /// <param name="invoice"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken);

}
