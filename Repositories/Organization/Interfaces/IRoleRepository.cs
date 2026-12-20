using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IRoleRepository
{
    /// <summary>
    /// Returns both global roles (TenantId == null) and custom roles created by the current tenant (handled automatically by your global query filter).
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Role>> GetAvailableRolesAsync(Guid tenantId,CancellationToken cancellationToken);
    /// <summary>
    /// Fetch a role before assigning it to a User or editing its description.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Lookup default "Admin" role during initial company registration.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken);
    /// <summary>
    /// Create a custom tenant-specific role in Organization Settings.
    /// </summary>
    /// <param name="role"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Role role, CancellationToken cancellationToken);
    /// <summary>
    /// Update role
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="requestDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateRoleAsync(Guid roleId, UpdateRoleRequestDto requestDto, CancellationToken cancellationToken);
    /// <summary>
    /// Delete a custom tenant role (guard against deleting global roles where TenantId == null).
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveAsync(Guid roleId, CancellationToken cancellationToken);
}
