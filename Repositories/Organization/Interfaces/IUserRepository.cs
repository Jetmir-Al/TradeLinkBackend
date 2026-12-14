using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Repositories.Organization.Interfaces;

public interface IUserRepository
{
    /// <summary>
    /// Load logged-in user profile, ApprovalLimit, and assigned Roles for JWT claims & Navbar.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>
    /// Load user profile for authentication purposes.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<User?> GetByEmailForAuthAsync(string email, CancellationToken cancellationToken);
    /// <summary>
    /// Check if a user exists by their email.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    /// <summary>
    /// Lists all users in the current tenant along with their Roles and ApprovalLimit in Settings.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<User>> GetTeamMembersAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Finds managers whose ApprovalLimit >= orderTotal (or null = unlimited) when a junior buyer submits a large PO.
    /// </summary>
    /// <param name="orderTotal"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<User>> GetApproversAboveLimitAsync(decimal orderTotal, CancellationToken cancellationToken);
    /// <summary>
    /// Register new user
    /// </summary>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddUserAsync(User user, CancellationToken cancellationToken);
    /// <summary>
    /// Update user profile, password hash, assigned roles, or spending ApprovalLimit
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="user"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateUserAsync(Guid userId, User user, CancellationToken cancellationToken);
    /// <summary>
    /// Remove/deactivate a team member from the organization.
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveUserByIdAsync(Guid Id, CancellationToken cancellationToken);

}
