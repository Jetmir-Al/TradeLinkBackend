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
