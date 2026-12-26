using TradeLinkBackend.Application.Billings.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Application.Billings.Services;

public class InvoiceService(
    INotificationRepository notificationRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    IInvoiceRepository invoiceRepository,
    ITenantContext tenantContext,
    IUnitOfWork unitOfWork) : IInvoiceService
{
    public async Task<BillingDashboardStats> GetBillingStatsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await invoiceRepository.GetBillingSummaryStatsAsync(tenantId, cancellationToken);
    }

    public async Task<InvoiceDetailDto> GetInvoiceDetailsAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await invoiceRepository.GetByIdWithDetailsAsync(id, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice not found.");
    }

    public async Task<PagedResult<InvoiceListItemDto>> GetInvoicesAsync(
        InvoiceFilterParams filter, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await invoiceRepository.GetPagedInvoicesAsync(filter, tenantId, cancellationToken);
    }

    public async Task IssueInvoiceForOrderAsync(IssueInvoiceRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(request.PurchaseOrderId, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.SupplierTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the supplying organization can issue an invoice for this order.");

        var existing = await invoiceRepository.GetByPurchaseOrderIdAsync(po.Id, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Invoice {existing.InvoiceNumber} has already been issued for {po.PoNumber}.");

        var now = DateTimeOffset.UtcNow;
        var invoiceNumber = await GenerateNextInvoiceNumberAsync(now.Year, cancellationToken);

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = invoiceNumber,
            PurchaseOrderId = po.Id,
            BuyerTenantId = po.BuyerTenantId,
            SupplierTenantId = po.SupplierTenantId,
            IssueDate = now,
            DueDate = now.AddDays(request.NetDays),
            Status = InvoiceStatus.Open,
            TotalAmount = po.GrandTotal,
            AmountPaid = 0m
        };

        await invoiceRepository.AddAsync(invoice, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            TenantId = po.BuyerTenantId,
            Category = NotificationCategory.BillingAndInvoice,
            Title = $"New Invoice Issued: {invoice.InvoiceNumber}",
            Message = $"{po.SupplierTenant.Name} issued invoice {invoice.InvoiceNumber} for {po.PoNumber} (${invoice.TotalAmount:N2}).",
            ActionUrl = $"/invoice?invoice={invoice.InvoiceNumber}",
            IsRead = false,
            CreatedAt = now
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordPaymentAsync(Guid invoiceId, RecordInvoicePaymentRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var invoice = await invoiceRepository.GetForUpdateAsync(invoiceId, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice not found.");

        if (invoice.BuyerTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the buyer organization can settle this invoice.");

        if (invoice.Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Invoice is already marked as paid.");

        invoice.AmountPaid += request.AmountPaid;
        invoice.WireReferenceNumber = request.WireReferenceNumber.Trim();

        if (invoice.AmountPaid >= invoice.TotalAmount)
        {
            invoice.Status = InvoiceStatus.Paid;
            invoice.PaidAt = DateTimeOffset.UtcNow;
        }

        await invoiceRepository.UpdateAsync(invoice, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            Id = Guid.NewGuid(),
            TenantId = invoice.SupplierTenantId,
            Category = NotificationCategory.BillingAndInvoice,
            Title = $"Payment Received: {invoice.InvoiceNumber}",
            Message = $"Wire remittance ({invoice.WireReferenceNumber}) of ${request.AmountPaid:N2} recorded for {invoice.InvoiceNumber}.",
            ActionUrl = $"/invoice?invoice={invoice.InvoiceNumber}",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> GenerateNextInvoiceNumberAsync(int year, CancellationToken cancellationToken)
    {
        var latest = await invoiceRepository.GetLatestInvoiceNumberAsync(year, cancellationToken);
        var next = 4101;

        if (latest is not null)
        {
            var lastDash = latest.LastIndexOf('-');
            if (lastDash >= 0 && int.TryParse(latest[(lastDash + 1)..], out var sequence))
                next = sequence + 1;
        }

        return $"INV-{year}-{next:D4}";
    }
}
