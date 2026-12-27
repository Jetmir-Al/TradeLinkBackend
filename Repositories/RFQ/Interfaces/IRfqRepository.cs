using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.RFQ;

namespace TradeLinkBackend.Repositories.RFQ.Interfaces;

public interface IRfqRepository
{
    Task<PagedResult<RfqListItemDto>> GetPagedRfqsAsync(RfqFilterParams filter, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Powers /rfq table with BuyerTenant, SupplierTenant, and Items summary, filtered by RfqStatus (OpenAwaitingQuote, QuoteReceived, ConvertedToPo, Expired) and direction (Sent vs. Received).
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<RfqDetailDto?> GetByIdWithItemsAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Get expiring rfqs async
    /// </summary>
    /// <param name="cutoffDate"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<RfqListItemDto>> GetExpiringRfqsAsync(DateTimeOffset cutoffDate, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the latest RFQ number matching the given year prefix so the service can compose the next number.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <param name="year"></param>
    Task<string?> GetLatestRfqNumberAsync(int year, CancellationToken cancellationToken);
    /// <summary>
    /// Get for update async
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<RfqRequest?> GetForUpdateAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    /// <summary>
    /// Add rfq request async
    /// </summary>
    /// <param name="rfqRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>

    Task AddAsync(RfqRequest rfqRequest, CancellationToken cancellationToken);

    /// <summary>
    /// Update rfq request async
    /// </summary>
    /// <param name="rfqRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(RfqRequest rfqRequest, CancellationToken cancellationToken);
}
