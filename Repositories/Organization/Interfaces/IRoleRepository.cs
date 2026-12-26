using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IRoleRepository
{
    /// <summary>
    /// Projects global roles (TenantId == null) and tenant-specific roles available to the tenant.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<RoleDto>> GetAvailableRolesAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Uniqueness check for role names across system roles and the tenant's custom roles.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <param name="excludeRoleId"></param>
    /// <param name="name"></param>
    /// <param name="tenantId"></param>
    Task<bool> ExistsByNameAsync(string name, Guid tenantId, Guid? excludeRoleId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the tracked role (system or tenant-owned) for editing/deletion guards.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="roleId"></param>
    /// <param name="cancellationToken"></param>
    Task<Role?> GetForUpdateAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads tracked roles assigned to a tenant for user role assignment.
    /// </summary>
    /// <param name="roleIds"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    Task<IReadOnlyList<Role>> GetByIdsAsync(IReadOnlyCollection<Guid> roleIds, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the tracked global system role used during onboarding (e.g., "Admin").
    /// </summary>
    /// <param name="name"
    /// <param name="cancellationToken"></param>
    Task<Role?> GetSystemRoleByNameAsync(string name, CancellationToken cancellationToken);
    /// <summary>
    /// Add role async
    /// </summary>
    /// <param name="role"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Role role, CancellationToken cancellationToken);
    /// <summary>
    /// Update role async
    /// </summary>
    /// <param name="role"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(Role role, CancellationToken cancellationToken);
    /// <summary>
    /// Remove role async
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> RemoveAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken);
}
