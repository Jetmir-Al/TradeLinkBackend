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
    DateTimeOffset CreatedAt
);


