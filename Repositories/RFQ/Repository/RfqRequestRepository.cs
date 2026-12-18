using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Repositories.RFQ.Interfaces;

namespace TradeLinkBackend.Repositories.RFQ.Repository;

public class RfqRequestRepository(ApplicationDbContext context) : IRfqRepository
{
    public Task AddAsync(RfqRequest rfqRequest, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string> GenerateNextRfqNumberAsync(int year, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RfqRequest?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<RfqRequest>> GetExpiringRfqsAsync(DateTimeOffset cutoffDate, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<RfqRequest>> GetPagedRfqsAsync(RfqFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateRfqRequestAsync(RfqRequest rfqRequest, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
