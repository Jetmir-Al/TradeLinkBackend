using TradeLinkBackend.Domain.Enums;

namespace TradeLinkBackend.Domain.Dtos;


public sealed record OrderFilterParams(
    PurchaseOrderStatus? Status = null,
    OrderDirection? Direction = null, // All, Buying (BuyerTenantId == me), Selling (SupplierTenantId == me)
    Guid? PartnerTenantId = null,
    string? Search = null, // Matches PoNumber or PoReference
    DateTimeOffset? FromDate = null,
    DateTimeOffset? ToDate = null,
    int Page = 1,
    int PageSize = 20
);

// Notifications
public sealed record NotificationFilterParams(
    NotificationCategory? Category = null,
    bool UnreadOnly = false,
    int Page = 1,
    int PageSize = 20
);


public sealed record PartnerFilterParams(
    PartnershipStatus? Status = null,
    PartnerRoleFilter Role = PartnerRoleFilter.All, // All, Suppliers, Buyers
    string? Search = null
);

// Shipments
public sealed record ShipmentFilterParams(
    ShipmentStatus? Status = null,
    string? Search = null, // ShipmentNumber, TrackingNumber, or PoNumber
    int Page = 1,
    int PageSize = 20
);


// RFQs
public sealed record RfqFilterParams(
    RfqStatus? Status = null,
    OrderDirection Direction = OrderDirection.All,
    string? Search = null, // RfqNumber or Subject
    int Page = 1,
    int PageSize = 20
);

// Invoices
public sealed record InvoiceFilterParams(
    InvoiceStatus? Status = null,
    OrderDirection Direction = OrderDirection.All,
    string? Search = null, // InvoiceNumber or PoNumber
    int Page = 1,
    int PageSize = 20
);