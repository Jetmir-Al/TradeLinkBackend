using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IUserRepository
{
    /// <summary>
    /// Projects the logged-in user profile with role names, aggregated permissions, and tenant summary.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>    
    Task<CurrentUserDto?> GetCurrentUserByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Projects the account (including password hash and roles) required by the login flow.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<AuthAccountDto?> GetByEmailForAuthAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Projects the account required by the refresh-token flow.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    Task<AuthAccountDto?> GetAuthAccountByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Case-insensitive email uniqueness check.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="cancellationToken"></param>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Lists the tenant's team members with their role names.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>    
    Task<IReadOnlyList<TeamMemberDto>> GetTeamMembersAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the tracked user (with tracked role assignments) for updates and removal checks.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="tenantId"></param>
    /// <param name="cancellationToken"></param>    
    Task<User?> GetForUpdateAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
    /// <summary>
    /// Add user async
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddUserAsync(User user, CancellationToken cancellationToken);
    /// <summary>
    /// Update user profile
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateUserAsync(User user, CancellationToken cancellationToken);
    /// <summary>
    /// Remove user by id
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>

    Task RemoveUserByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
}
