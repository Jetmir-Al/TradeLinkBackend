using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Domain.Models.Trading;

public class TradingPartnership
{
    public Guid Id { get; set; }
    public Guid BuyerTenantId { get; set; }
    public Tenant BuyerTenant { get; set; } = null!;

    public Guid SupplierTenantId { get; set; }
    public Tenant SupplierTenant { get; set; } = null!;

    public PaymentTerms PaymentTerms { get; set; } = PaymentTerms.Net30;
    public decimal OnTimeSlaRate { get; set; } = 100.0m; 
    public PartnershipStatus Status { get; set; } = PartnershipStatus.Pending;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
