using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class TenantService(
    ITenantContext tenantContext,
    ITenantRepository tenantRepository) : ITenantService
{
    /// <inheritdoc />
    public async Task<Tenant> GetCurrentTenantAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await tenantRepository.GetWithWarehousesAsync(tenantId, cancellationToken);
    }
    /// <inheritdoc />
    public Task<IReadOnlyList<Tenant>> SearchVerifiedSuppliersAsync(string? search, CancellationToken cancellationToken)
    => tenantRepository.GetVerifiedSuppliersAsync(search, cancellationToken);
    
    /// <inheritdoc />
    public async Task UpdateProfileAsync(UpdateTenantProfileRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
             ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var tenant = Tenant.Update(request.Name, 
            request.Description, 
            request.LogoUrl, 
            request.WebsiteUrl, 
            request.ContactEmail, 
            request.ContactPhone, 
            request.Address, 
            request.City, 
            request.Country, 
            request.PostalCode, 
            request.DefaultCurrency);

        await tenantRepository.UpdateTenantAsync(tenantId, tenant, cancellationToken);
    }
}
