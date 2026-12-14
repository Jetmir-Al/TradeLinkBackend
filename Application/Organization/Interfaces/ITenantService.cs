using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Application.Organization.Interfaces;

public interface ITenantService
{
    /// <summary>
    /// Get current tenant
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Tenant> GetCurrentTenantAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Update tenant profile
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateProfileAsync(UpdateTenantProfileRequestDto request, CancellationToken cancellationToken);
    /// <summary>
    /// Search verified suppliers
    /// </summary>
    /// <param name="search"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Tenant>> SearchVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken);
}
