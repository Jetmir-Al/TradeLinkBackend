using TradeLinkBackend.Domain.Dtos;

namespace TradeLinkBackend.Application.Billings.Interfaces;

public interface IInvoiceService
{
    /// <summary>
    /// Get invoices paginated async
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<InvoiceListItemDto>> GetInvoicesAsync(InvoiceFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Get invoice details async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<InvoiceDetailDto> GetInvoiceDetailsAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Get billing stats async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<BillingDashboardStats> GetBillingStatsAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Issue invoice for order async
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task IssueInvoiceForOrderAsync(IssueInvoiceRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Record payment async
    /// </summary>
    /// <param name="invoiceId"></param>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RecordPaymentAsync(Guid invoiceId, RecordInvoicePaymentRequest request, CancellationToken cancellationToken);
}
