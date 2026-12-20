using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Repositories.Billing.Interfaces;

namespace TradeLinkBackend.Repositories.Billing.Repository;

public class InvoiceRepository(ApplicationDbContext context) : IInvoiceRepository
{
    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var strategy = context.Database.CreateExecutionStrategy();

        //await strategy.ExecuteAsync(async () =>
        //{
        //    using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        //    try
        //    {
        //        await context.Invoices.AddAsync(invoice, cancellationToken);
        //        await context.SaveChangesAsync(cancellationToken);
        //        await transaction.CommitAsync(cancellationToken);
        //    }
        //    catch
        //    {
        //        await transaction.RollbackAsync(cancellationToken);
        //        throw;
        //    }
        //}, cancellationToken);
    }

    public async Task<string> GenerateNextInvoiceNumberAsync(int year, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<BillingDashboardStats> GetBillingSummaryStatsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Invoice?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Invoice?> GetByPurchaseOrderIdAsync(Guid purchaseOrderId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Invoice>> GetOverdueInvoicesAsync(DateTimeOffset asOfUtc, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<Invoice>> GetPagedInvoicesAsync(InvoiceFilterParams filter, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
