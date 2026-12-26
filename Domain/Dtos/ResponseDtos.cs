using TradeLinkBackend.Domain.Enums;

namespace TradeLinkBackend.Domain.Dtos;


/// <summary>
/// 
/// </summary>
/// <param name="Name"></param>
/// <param name="TaxVatId"></param>
/// <param name="DefaultCurrency"></param>
/// <param name="CreditLimit"></param>
/// <param name="AvaiableCredit"></param>
public record GetTenantByIdResponseDto(string Name, string TaxVatId, string DefaultCurrency, decimal? CreditLimit, decimal? AvaiableCredit);

/// <summary>
/// 
/// </summary>
/// <param name="SupplierTenantId"></param>
/// <param name="CategoryId"></param>
/// <param name="Search"></param>
/// <param name="InStockOnly"></param>
/// <param name="SortBy"></param>
/// <param name="Page"></param>
/// <param name="PageSize"></param>
public sealed record CatalogFilterParams(Guid? SupplierTenantId = null, Guid? CategoryId = null, string? Search = null, bool InStockOnly = false, string? SortBy = null, int Page = 1, int PageSize = 20);

/// <summary>
/// 
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="Items"></param>
/// <param name="Page"></param>
/// <param name="PageSize"></param>
/// <param name="TotalCount"></param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items,    int Page,    int PageSize,    int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

/// <summary>
/// 
/// </summary>
/// <param name="ActiveOrdersCount"></param>
/// <param name="PendingApprovalCount"></param>
/// <param name="InTransitCount"></param>
/// <param name="MonthlySpendTotal"></param>
public sealed record OrderDashboardStats(int ActiveOrdersCount, int PendingApprovalCount, int InTransitCount, decimal MonthlySpendTotal);
/// <summary>
/// Shipment dashboard stats
/// </summary>
/// <param name="InTransitCount"></param>
/// <param name="ArrivingWithin48HoursCount"></param>
/// <param name="PartialOrdersCount"></param>
public sealed record ShipmentDashboardStats(
    int InTransitCount,
    int ArrivingWithin48HoursCount,
    int PartialOrdersCount
);
/// <summary>
/// Billing Dashboard Stats
/// </summary>
/// <param name="OpenPayablesTotal"></param>
/// <param name="OpenReceivablesTotal"></param>
/// <param name="OverdueTotal"></param>
/// <param name="PaidThisMonthTotal"></param>
public sealed record BillingDashboardStats(
    decimal OpenPayablesTotal,
    decimal OpenReceivablesTotal,
    decimal OverdueTotal,
    decimal PaidThisMonthTotal
);


public sealed record CurrentUserDto(
    Guid Id,
    string FullName,
    string Email,
    decimal? ApprovalLimit,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    TenantSummaryDto Tenant
);

public sealed record TeamMemberDto(
    Guid Id,
    string FullName,
    string Email,
    decimal? ApprovalLimit,
    IReadOnlyList<string> Roles
);

public sealed record RoleDto(
    Guid Id,
    string Name,
    string Description,
    bool IsSystemRole,
    IReadOnlyList<string> Permissions
);

public sealed record WarehouseDto(
    Guid Id,
    string Name,
    string Address,
    string City,
    string Country,
    string PostalCode,
    bool IsDefault
);

public sealed record TenantSummaryDto(
    Guid Id,
    string Name,
    string? LogoUrl,
    string? Country,
    bool IsVerified,
    string DefaultCurrency,
    decimal? CreditLimit,
    decimal? AvailableCredit
);

public sealed record VerifiedSupplierDto(
    Guid Id,
    string Name,
    string? LogoUrl,
    string? Country,
    bool IsVerified
);

public sealed record ShipmentListItemDto(
    Guid Id,
    string ShipmentNumber,
    string PoNumber,
    string CounterpartyName,
    string CarrierName,
    string TrackingNumber,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DeliveredAt,
    int ItemCount
);

public sealed record InvoiceListItemDto(
    Guid Id,
    string InvoiceNumber,
    string PoNumber,
    string CounterpartyName,
    string Status,
    decimal TotalAmount,
    decimal AmountPaid,
    DateTimeOffset DueDate
);

public sealed record NotificationDto(
    Guid Id,
    string Category,
    string Title,
    string Message,
    string? ActionUrl,
    bool IsRead,
    DateTimeOffset CreatedAt);

// Organization profile / auth projections
public sealed record TenantProfileDto(
    Guid Id,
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
    string TaxVatId,
    AccountType AccountType,
    bool IsActive,
    decimal? CreditLimit,
    decimal? AvailableCredit,
    string DefaultCurrency,
    bool IsVerified,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<WarehouseDto> Warehouses
);

/// <summary>
/// Internal projection used by authentication flows. Never serialize directly to clients (contains PasswordHash).
/// </summary>
public sealed record AuthAccountDto(
    Guid Id,
    string FullName,
    string Email,
    string PasswordHash,
    decimal? ApprovalLimit,
    Guid TenantId,
    string TenantName,
    AccountType AccountType,
    string DefaultCurrency,
    decimal? CreditLimit,
    decimal? AvailableCredit,
    bool TenantIsActive,
    IReadOnlyList<string> Roles
);

// Billing
public sealed record InvoiceOrderItemDto(
    Guid Id,
    string SkuSnapshot,
    string ProductNameSnapshot,
    int Quantity,
    decimal AppliedUnitPrice,
    decimal LineTotal
);

public sealed record InvoiceDetailDto(
    Guid Id,
    string InvoiceNumber,
    string Status,
    DateTimeOffset IssueDate,
    DateTimeOffset DueDate,
    decimal TotalAmount,
    decimal AmountPaid,
    string? WireReferenceNumber,
    DateTimeOffset? PaidAt,
    Guid PurchaseOrderId,
    string PoNumber,
    string? PoReference,
    TenantSummaryDto BuyerTenant,
    TenantSummaryDto SupplierTenant,
    IReadOnlyList<InvoiceOrderItemDto> Items
);

// Shipments
public sealed record ShipmentItemDto(
    Guid Id,
    Guid PurchaseOrderItemId,
    string SkuSnapshot,
    string ProductNameSnapshot,
    int QuantityShipped
);

public sealed record ShipmentSummaryDto(
    Guid Id,
    string ShipmentNumber,
    ShipmentStatus Status,
    string CarrierName,
    string TrackingNumber,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DeliveredAt
);

public sealed record ShipmentDetailDto(
    Guid Id,
    string ShipmentNumber,
    Guid PurchaseOrderId,
    string PoNumber,
    string Status,
    string CarrierName,
    string TrackingNumber,
    int PalletOrBoxCount,
    decimal TotalWeightKg,
    bool IsPartialShipment,
    DateTimeOffset? DispatchedAt,
    DateTimeOffset? EstimatedArrivalDate,
    DateTimeOffset? DeliveredAt,
    string? ReceiverName,
    ReceivingCondition ReceivingCondition,
    string? ReceivingNotes,
    DateTimeOffset CreatedAt,
    TenantSummaryDto BuyerTenant,
    TenantSummaryDto SupplierTenant,
    IReadOnlyList<ShipmentItemDto> Items
);

// Purchase / Orders
public sealed record OrderListItemDto(
    Guid Id,
    string PoNumber,
    string? PoReference,
    Guid BuyerTenantId,
    string BuyerTenantName,
    Guid SupplierTenantId,
    string SupplierTenantName,
    string CounterpartyName,
    PurchaseOrderStatus Status,
    PaymentTerms PaymentTerms,
    decimal GrandTotal,
    DateTimeOffset? ExpectedDeliveryDate,
    DateTimeOffset CreatedAt,
    int ItemCount
);

public sealed record OrderItemShipmentDto(Guid ShipmentId, int QuantityShipped);

public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string SkuSnapshot,
    string ProductNameSnapshot,
    int Quantity,
    decimal AppliedUnitPrice,
    decimal LineTotal,
    IReadOnlyList<OrderItemShipmentDto> ShipmentItems
);

public sealed record OrderApprovalLogDto(
    Guid Id,
    Guid PurchaseOrderId,
    string PoNumber,
    Guid ActionByUserId,
    string ActionByUserName,
    ApprovalAction Action,
    string? Comment,
    DateTimeOffset CreatedAt
);

public sealed record OrderDetailDto(
    Guid Id,
    string PoNumber,
    string? PoReference,
    PurchaseOrderStatus Status,
    PaymentTerms PaymentTerms,
    string ShippingAddressSnapshot,
    decimal SubtotalAmount,
    decimal DiscountAmount,
    decimal FreightAmount,
    decimal TaxAmount,
    decimal GrandTotal,
    Guid? SourceRfqRequestId,
    DateTimeOffset? ExpectedDeliveryDate,
    DateTimeOffset CreatedAt,
    Guid BuyerTenantId,
    TenantSummaryDto BuyerTenant,
    Guid SupplierTenantId,
    TenantSummaryDto SupplierTenant,
    Guid CreatedByUserId,
    string CreatedByUserName,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<OrderApprovalLogDto> ApprovalLogs,
    IReadOnlyList<ShipmentSummaryDto> Shipments
);

// RFQ
public sealed record RfqItemDto(
    Guid Id,
    Guid? ProductId,
    string Sku,
    string ProductDescription,
    int RequestedQuantity,
    decimal CatalogListPrice,
    decimal TargetUnitPrice,
    decimal? QuotedUnitPrice
);

public sealed record RfqListItemDto(
    Guid Id,
    string RfqNumber,
    string Subject,
    Guid BuyerTenantId,
    string BuyerTenantName,
    Guid SupplierTenantId,
    string SupplierTenantName,
    RfqStatus Status,
    decimal TargetTotalAmount,
    decimal? QuotedTotalAmount,
    DateTimeOffset ValidUntil,
    DateTimeOffset CreatedAt,
    int ItemCount
);

public sealed record RfqDetailDto(
    Guid Id,
    string RfqNumber,
    string Subject,
    Guid BuyerTenantId,
    TenantSummaryDto BuyerTenant,
    Guid SupplierTenantId,
    TenantSummaryDto SupplierTenant,
    Guid CreatedByUserId,
    string CreatedByUserName,
    PaymentTerms RequestedPaymentTerms,
    DateTimeOffset? DesiredDeliveryDate,
    DateTimeOffset ValidUntil,
    decimal TargetTotalAmount,
    decimal? QuotedTotalAmount,
    decimal? QuotedFreightAmount,
    string? BuyerNotes,
    string? SupplierNotes,
    RfqStatus Status,
    Guid? ConvertedPurchaseOrderId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<RfqItemDto> Items
);

// Trading partners
public sealed record PartnershipDto(
    Guid Id,
    Guid BuyerTenantId,
    TenantSummaryDto BuyerTenant,
    Guid SupplierTenantId,
    TenantSummaryDto SupplierTenant,
    PaymentTerms PaymentTerms,
    decimal OnTimeSlaRate,
    PartnershipStatus Status,
    DateTimeOffset CreatedAt
);

// Catalog
public sealed record CategoryDto(Guid Id, string Name, string Slug);

public sealed record CategoryWithProductCountDto(Guid Id, string Name, string Slug, int ProductCount);

public sealed record ProductPriceTierDto(Guid Id, int MinQuantity, int? MaxQuantity, decimal UnitPrice);

public sealed record ProductDto(
    Guid Id,
    Guid SupplierTenantId,
    string SupplierTenantName,
    Guid CategoryId,
    string CategoryName,
    string Sku,
    string Name,
    string Manufacturer,
    string PackSizeLabel,
    decimal BaseUnitPrice,
    int MinimumOrderQuantity,
    int StockQuantity,
    int LowStockThreshold,
    DateTimeOffset CreatedAt,
    IReadOnlyList<ProductPriceTierDto> PriceTiers
);

public sealed record ProductDetailDto(
    Guid Id,
    Guid SupplierTenantId,
    string SupplierTenantName,
    Guid CategoryId,
    string CategoryName,
    string Sku,
    string Name,
    string Manufacturer,
    string PackSizeLabel,
    decimal BaseUnitPrice,
    int MinimumOrderQuantity,
    int StockQuantity,
    int LowStockThreshold,
    string? TechnicalSpecsJson,
    DateTimeOffset CreatedAt,
    IReadOnlyList<ProductPriceTierDto> PriceTiers
);

public sealed record LowStockProductDto(
    Guid Id,
    string Sku,
    string Name,
    int StockQuantity,
    int LowStockThreshold
);


