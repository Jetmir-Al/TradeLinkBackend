using TradeLinkBackend.Domain.Dtos;

namespace TradeLinkBackend.Application.Organization.Interfaces;

public interface IUserService
{
    /// <summary>
    /// Get current user async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken cancellationToken);
    /// <summary>
    /// Get team members async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyList<TeamMemberDto>> GetTeamMembersAsync(CancellationToken cancellationToken);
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
}
