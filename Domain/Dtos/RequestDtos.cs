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

/// <summary>
/// Update tenant request dto
/// </summary>
/// <param name="Name"></param>
/// <param name="Description"></param>
/// <param name="LogoUrl"></param>
/// <param name="WebsiteUrl"></param>
/// <param name="ContactEmail"></param>
/// <param name="ContactPhone"></param>
/// <param name="Address"></param>
/// <param name="City"></param>
/// <param name="Country"></param>
/// <param name="PostalCode"></param>
/// <param name="DefaultCurrency"></param>
public sealed record UpdateTenantProfileRequestDto(
    string Name,
    string Description,
    string? LogoUrl,
    string? WebsiteUrl,
    string? ContactEmail,
    string? ContactPhone,
    string? Address,
    string? City,
    string? Country,
    string? PostalCode,
    string DefaultCurrency
);


/// <summary>
/// Invite team member request dto
/// </summary>
/// <param name="FullName"></param>
/// <param name="Email"></param>
/// <param name="TemporaryPassword"></param>
/// <param name="ApprovalLimit"></param>
/// <param name="RoleIds"></param>
public sealed record InviteTeamMemberRequestDto(
    string FullName,
    string Email,
    string TemporaryPassword,
    decimal? ApprovalLimit,
    IReadOnlyList<Guid> RoleIds
);

/// <summary>
/// Update team member request dto
/// </summary>
/// <param name="FullName"></param>
/// <param name="ApprovalLimit"></param>
/// <param name="RoleIds"></param>
public sealed record UpdateTeamMemberRequestDto(string FullName, decimal? ApprovalLimit, IReadOnlyList<Guid> RoleIds);

/// <summary>
/// Register user request dto
/// </summary>
/// <param name="FullName"></param>
/// <param name="Email"></param>
/// <param name="Password"></param>
/// <param name="ApprovalLimit"></param>
/// <param name="RoleIds"></param>
public sealed record RegisterUserRequestDto(string FullName, string Email, string Password, decimal? ApprovalLimit, IReadOnlyList<Guid> RoleIds);
/// <summary>
/// Create role request dto
/// </summary>
/// <param name="Name"></param>
/// <param name="Description"></param>
public sealed record CreateRoleRequestDto(string Name, string Description);
/// <summary>
/// Update role request dto
/// </summary>
/// <param name="Name"></param>
/// <param name="Description"></param>
public sealed record UpdateRoleRequestDto(string Name, string Description);
/// <summary>
/// Add warehouse request
/// </summary>
/// <param name="Name"></param>
/// <param name="Address"></param>
/// <param name="City"></param>
/// <param name="Country"></param>
/// <param name="PostalCode"></param>
/// <param name="IsDefault"></param>
public sealed record AddWarehouseRequest(
    string Name,
    string Address,
    string City,
    string Country,
    string PostalCode,
    bool IsDefault
);
/// <summary>
/// Issue invoice request
/// </summary>
/// <param name="PurchaseOrderId"></param>
/// <param name="NetDays"></param>
public sealed record IssueInvoiceRequest(Guid PurchaseOrderId, int NetDays = 30);
/// <summary>
/// ReCORD Invoice payment request
/// </summary>
/// <param name="AmountPaid"></param>
/// <param name="WireReferenceNumber"></param>
public sealed record RecordInvoicePaymentRequest(decimal AmountPaid, string WireReferenceNumber);

/// <summary>
/// Dispatch item dto
/// </summary>
/// <param name="PurchaseOrderItemId"></param>
/// <param name="QuantityShipped"></param>
public sealed record DispatchItemDto(Guid PurchaseOrderItemId, int QuantityShipped);
/// <summary>
/// Create shipment request
/// </summary>
/// <param name="PurchaseOrderId"></param>
/// <param name="CarrierName"></param>
/// <param name="TrackingNumber"></param>
/// <param name="TotalWeightKg"></param>
/// <param name="Items"></param>
public sealed record CreateShipmentRequest(
    Guid PurchaseOrderId,
    string CarrierName,
    string TrackingNumber,
    decimal TotalWeightKg,
    IReadOnlyList<DispatchItemDto> Items
);
/// <summary>
/// Confirm Delivery Pod Request
/// </summary>
/// <param name="Condition"></param>
/// <param name="ReceivingNotes"></param>
public sealed record ConfirmDeliveryPodRequest(
    ReceivingCondition Condition,
    string? ReceivingNotes
);

public sealed record AddProductWithTiersRequestDto(
    string Name,
    string Manufacturer,
    string PackSizeLabel,
    string Sku,
    Guid CategoryId,
    Guid SupplierTenantId,
    decimal BaseUnitPrice,
    int StockQuantity,
    string? TechnicalSpecsJson,
    int LowStockThreshold,
    int MinimumOrderQuantity,
    IReadOnlyList<ProductPriceTierRequestDto> PriceTiers
);

public sealed record ProductPriceTierRequestDto(
    int MinQuantity,
    int? MaxQuantity,
    decimal UnitPrice
);


public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterRequest(
    string CompanyName,
    string TaxVatId,
    AccountType AccountType,
    string Address,
    string City,
    string Country,
    string PostalCode,
    string FullName,
    string Email,
    string Password
);

public sealed record RefreshRequest(string? RefreshToken);
public sealed record LogoutRequest(string? RefreshToken);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);

public sealed record AuthUserDto(
    Guid Id,
    string FullName,
    string Email,
    decimal? ApprovalLimit,
    IReadOnlyList<string> Roles
);

public sealed record AuthTenantDto(
    Guid Id,
    string Name,
    string AccountType,
    string DefaultCurrency,
    decimal? CreditLimit,
    decimal? AvailableCredit
);

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    AuthUserDto User,
    AuthTenantDto Tenant
);