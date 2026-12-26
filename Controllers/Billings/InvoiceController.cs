using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Billings.Interfaces;
using TradeLinkBackend.Domain.Dtos;

namespace TradeLinkBackend.Controllers.Billings;

[ApiController]
[Route("/api/v1/billings")]
public class InvoiceController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet("invoices_pagination")]
    [ProducesResponseType(typeof(PagedResult<InvoiceListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvoices([FromQuery] InvoiceFilterParams filter, CancellationToken cancellationToken)
    {
        var invoices = await invoiceService.GetInvoicesAsync(filter, cancellationToken);
        return Ok(invoices);
    }

    [HttpGet("invoice_details")]
    [ProducesResponseType(typeof(InvoiceDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvoiceDetailsAsync([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var invoiceDetails = await invoiceService.GetInvoiceDetailsAsync(id, cancellationToken);
        return Ok(invoiceDetails);
    }

    [HttpGet("billing_stats")]
    [ProducesResponseType(typeof(BillingDashboardStats), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBillingStatsAsync(CancellationToken cancellationToken)
    {
        var billingStats = await invoiceService.GetBillingStatsAsync(cancellationToken);
        return Ok(billingStats);
    }

    [HttpPost("issue_invoice")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> IssueInvoiceForOrderAsync([FromBody] IssueInvoiceRequest request, CancellationToken cancellationToken)
    {
        await invoiceService.IssueInvoiceForOrderAsync(request, cancellationToken);
        return Ok();
    }

    [HttpPost("record_payment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordPaymentAsync([FromQuery] Guid invoiceId, [FromBody] RecordInvoicePaymentRequest request, CancellationToken cancellationToken)
    {
        await invoiceService.RecordPaymentAsync(invoiceId, request, cancellationToken);
        return Ok();
    }
}
