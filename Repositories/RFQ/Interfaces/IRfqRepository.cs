using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.RFQ;

namespace TradeLinkBackend.Repositories.RFQ.Interfaces;

public interface IRfqRepository
{
    /// <summary>
    /// Powers /rfq table with BuyerTenant, SupplierTenant, and Items summary, filtered by RfqStatus (OpenAwaitingQuote, QuoteReceived, ConvertedToPo, Expired) and direction (Sent vs. Received).
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PagedResult<RfqRequest>> GetPagedRfqsAsync(RfqFilterParams filter, CancellationToken cancellationToken);
    /// <summary>
    /// Opens Quote Comparison Modal with line-by-line CatalogListPrice, TargetUnitPrice, and QuotedUnitPrice plus ConvertedPurchaseOrder.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<RfqRequest?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Used by a background job or dashboard alert to mark past-due quotes as RfqStatus.Expired or notify buyers before expiration.
    /// </summary>
    /// <param name="cutoffDate"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<RfqRequest>> GetExpiringRfqsAsync(DateTimeOffset cutoffDate, CancellationToken cancellationToken);
    /// <summary>
    /// Generates sequential unique RFQ IDs (e.g., "RFQ-2026-1049").
    /// </summary>
    /// <param name="year"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string> GenerateNextRfqNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Buyer submits a new custom bulk quote request with target pricing.
    /// </summary>
    /// <param name="rfqRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(RfqRequest rfqRequest, CancellationToken cancellationToken);
    /// <summary>
    /// Supplier submits quoted unit prices & freight (QuoteReceived), or Buyer accepts and sets ConvertedPurchaseOrderId (ConvertedToPo).
    /// </summary>
    /// <param name="rfqRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateRfqRequestAsync(RfqRequest rfqRequest, CancellationToken cancellationToken);


}
