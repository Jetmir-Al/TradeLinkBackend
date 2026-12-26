using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class TenantService(
    ITenantContext tenantContext,
    ITenantRepository tenantRepository,
    IUnitOfWork unitOfWork) : ITenantService
{
    public async Task<TenantProfileDto> GetCurrentTenantAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await tenantRepository.GetProfileByIdAsync(tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Tenant not found.");
    }

    public async Task<IReadOnlyList<VerifiedSupplierDto>> SearchVerifiedSuppliersAsync(
        string? search, CancellationToken cancellationToken) =>
        await tenantRepository.GetVerifiedSuppliersAsync(search, cancellationToken);

    public async Task UpdateProfileAsync(UpdateTenantProfileRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var tenant = await tenantRepository.GetForUpdateAsync(tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Tenant not found.");

        tenant.Name = request.Name.Trim();
        tenant.Description = request.Description.Trim();
        tenant.LogoUrl = request.LogoUrl;
        tenant.WebsiteUrl = request.WebsiteUrl;
        tenant.ContactEmail = request.ContactEmail;
        tenant.ContactPhone = request.ContactPhone;
        tenant.Address = request.Address;
        tenant.City = request.City;
        tenant.Country = request.Country;
        tenant.PostalCode = request.PostalCode;
        tenant.DefaultCurrency = request.DefaultCurrency;

        await tenantRepository.UpdateAsync(tenant, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
