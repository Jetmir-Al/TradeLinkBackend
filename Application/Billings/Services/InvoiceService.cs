using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using TradeLinkBackend.Application.Billings.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Billing;
using TradeLinkBackend.Domain.Models.Notifications;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;
using TradeLinkBackend.Repositories.Purchase.Interfaces;

namespace TradeLinkBackend.Application.Billings.Services;

public class InvoiceService(
    INotificationRepository notificationRepository,
    ITenantRepository tenantRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    IInvoiceRepository invoiceRepository,
    ITenantContext tenantContext) : IInvoiceService
{
    public async Task<BillingDashboardStats> GetBillingStatsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await invoiceRepository.GetBillingSummaryStatsAsync(tenantId, cancellationToken);
    }

    public async Task<Invoice> GetInvoiceDetailsAsync(Guid id, CancellationToken cancellationToken)
    => await invoiceRepository.GetByIdWithDetailsAsync(id, cancellationToken);

    public async Task<PagedResult<Invoice>> GetInvoicesAsync(InvoiceFilterParams filter, CancellationToken cancellationToken)
    => await invoiceRepository.GetPagedInvoicesAsync(filter, cancellationToken);

    public async Task IssueInvoiceForOrderAsync(IssueInvoiceRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var po = await purchaseOrderRepository.GetByIdWithDetailsAsync(request.PurchaseOrderId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.SupplierTenantId != tenantId)
            throw new UnauthorizedAccessException("Only the supplying organization can issue an invoice for this order.");

        var existing = await invoiceRepository.GetByPurchaseOrderIdAsync(po.Id, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Invoice {existing.InvoiceNumber} has already been issued for {po.PoNumber}.");

        var invoiceNumber = await invoiceRepository.GenerateNextInvoiceNumberAsync(DateTime.UtcNow.Year, cancellationToken);

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            PurchaseOrderId = po.Id,
            BuyerTenantId = po.BuyerTenantId,
            SupplierTenantId = po.SupplierTenantId,
            Status = InvoiceStatus.Open,
            TotalAmount = po.GrandTotal,
            AmountPaid = 0m,
            DueDate = DateTimeOffset.UtcNow.AddDays(request.NetDays)
        };

        await invoiceRepository.AddAsync(invoice, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            TenantId = po.BuyerTenantId,
            Category = NotificationCategory.BillingAndInvoice,
            Title = $"New Invoice Issued: {invoice.InvoiceNumber}",
            Message = $"{po.SupplierTenant.Name} issued invoice {invoice.InvoiceNumber} for {po.PoNumber} (${invoice.TotalAmount:N2}).",
            ActionUrl = $"/billing?invoice={invoice.InvoiceNumber}",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

    }

    public async Task RecordPaymentAsync(Guid invoiceId, RecordInvoicePaymentRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var invoice = await invoiceRepository.GetByIdWithDetailsAsync(invoiceId, cancellationToken)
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

        // Restore buyer's available B2B credit line
        var buyerTenant = await tenantRepository.GetByIdAsync(invoice.BuyerTenantId, cancellationToken);
        //if (buyerTenant?.AvaiableCredit is not null && buyerTenant.CreditLimit is not null)
        //{
        //    buyerTenant.AvaiableCredit = Math.Min(
        //        buyerTenant.CreditLimit.Value,
        //        buyerTenant.AvaiableCredit.Value + request.AmountPaid
        //    );
        //    await tenantRepository.UpdateTenantAsync(tenantId, buyerTenant, cancellationToken);
        //}

        await invoiceRepository.UpdateAsync(invoice, cancellationToken);

        await notificationRepository.AddAsync(new Notification
        {
            TenantId = invoice.SupplierTenantId,
            Category = NotificationCategory.BillingAndInvoice,
            Title = $"Payment Received: {invoice.InvoiceNumber}",
            Message = $"Wire remittance ({invoice.WireReferenceNumber}) of ${request.AmountPaid:N2} recorded for {invoice.InvoiceNumber}.",
            ActionUrl = $"/billing?invoice={invoice.InvoiceNumber}",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

    }
}
