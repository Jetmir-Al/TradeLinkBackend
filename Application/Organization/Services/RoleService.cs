using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class RoleService(
    ITenantContext tenantContext,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : IRoleService
{
    public async Task CreateCustomRoleAsync(CreateRoleRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var name = request.Name.Trim();
        if (await roleRepository.ExistsByNameAsync(name, tenantId, excludeRoleId: null, cancellationToken))
            throw new InvalidOperationException($"Role '{name}' already exists.");

        var role = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            Description = request.Description.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await roleRepository.AddAsync(role, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteCustomRoleAsync(Guid roleId, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        if (!await roleRepository.RemoveAsync(roleId, tenantId, cancellationToken))
            throw new KeyNotFoundException("Role not found.");
    }

    public async Task<IReadOnlyList<RoleDto>> GetAvailableRolesAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await roleRepository.GetAvailableRolesAsync(tenantId, cancellationToken);
    }

    public async Task UpdateRoleByIdAsync(Guid roleId, UpdateRoleRequestDto requestDto, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var role = await roleRepository.GetForUpdateAsync(roleId, tenantId, cancellationToken)
            ?? throw new KeyNotFoundException("Role not found.");

        if (role.TenantId is null)
            throw new InvalidOperationException("System roles cannot be modified.");

        var name = requestDto.Name.Trim();
        if (await roleRepository.ExistsByNameAsync(name, tenantId, roleId, cancellationToken))
            throw new InvalidOperationException($"Role '{name}' already exists.");

        role.Name = name;
        role.Description = requestDto.Description.Trim();

        await roleRepository.UpdateAsync(role, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
