using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Application.Organization.Interfaces;

public interface IUserService
{
    /// <summary>
    /// Get current user async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<User> GetCurrentUserAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Get team members async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<User>> GetTeamMembersAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Invite member async 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task InviteMemberAsync(InviteTeamMemberRequestDto request, CancellationToken cancellationToken);
    /// <summary>
    /// Update member async
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateMemberAsync(Guid userId, UpdateTeamMemberRequestDto request, CancellationToken cancellationToken);
    /// <summary>
    /// Remove member async
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RemoveMemberAsync(Guid userId, CancellationToken cancellationToken);
    /// <summary>
    /// Register user 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task RegisterUserAsync(RegisterUserRequestDto request, CancellationToken cancellationToken);
}
