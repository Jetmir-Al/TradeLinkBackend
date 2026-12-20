using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class RoleService(
    ITenantContext tenantContext,
    IRoleRepository roleRepository
    ) : IRoleService
{
    public async Task CreateCustomRoleAsync(CreateRoleRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var existing = await roleRepository.GetByNameAsync(request.Name.Trim(), cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Role '{request.Name}' already exists.");

        var role = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await roleRepository.AddAsync(role, cancellationToken);

    }

    public Task DeleteCustomRoleAsync(Guid roleId, CancellationToken cancellationToken)
    => roleRepository.RemoveAsync(roleId, cancellationToken);

    public async Task<IReadOnlyList<Role>> GetAvailableRolesAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");
        return await roleRepository.GetAvailableRolesAsync(tenantId, cancellationToken);
    }

    public async Task UpdateRoleByIdAsync(Guid roleId, UpdateRoleRequestDto requestDto, CancellationToken cancellationToken)
     => await roleRepository.UpdateRoleAsync(roleId, requestDto, cancellationToken);
}
