using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Application.Organization.Interfaces;

public interface IRoleService
{
    /// <summary>
    /// Get availabale roles async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<Role>> GetAvailableRolesAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Create custome role async
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateCustomRoleAsync(CreateRoleRequestDto request, CancellationToken cancellationToken);
    /// <summary>
    /// Delete custom role async
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task DeleteCustomRoleAsync(Guid roleId, CancellationToken cancellationToken);
    /// <summary>
    /// Update role by id async
    /// </summary>
    /// <param name="roleId"></param>
    /// <param name="requestDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateRoleByIdAsync(Guid roleId, UpdateRoleRequestDto requestDto, CancellationToken cancellationToken);
}
