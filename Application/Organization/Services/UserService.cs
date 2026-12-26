using Microsoft.AspNetCore.Identity;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class UserService(
    ITenantContext tenantContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : IUserService
{
    public async Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = tenantContext.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        return await userRepository.GetCurrentUserByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");
    }

    public async Task<IReadOnlyList<TeamMemberDto>> GetTeamMembersAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await userRepository.GetTeamMembersAsync(tenantId, cancellationToken);
    }

    public async Task InviteMemberAsync(InviteTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        if (await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");

        var roleIds = request.RoleIds.Distinct().ToList();
        var assignedRoles = (await roleRepository.GetByIdsAsync(roleIds, tenantId, cancellationToken)).ToList();
        if (assignedRoles.Count != roleIds.Count)
            throw new KeyNotFoundException("One or more roles were not found.");

        var user = User.Create(
            request.FullName.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            string.Empty,
            request.ApprovalLimit,
            tenantId,
            assignedRoles);
        user.Id = Guid.NewGuid();
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.TemporaryPassword);

        await userRepository.AddUserAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        if (tenantContext.UserId == userId)
            throw new InvalidOperationException("You cannot remove your own account.");

        var user = await userRepository.GetForUpdateAsync(tenantId, userId, cancellationToken)
            ?? throw new KeyNotFoundException("Team member not found.");

        await userRepository.RemoveUserByIdAsync(tenantId, user.Id, cancellationToken);
    }

    public async Task UpdateMemberAsync(Guid userId, UpdateTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        var user = await userRepository.GetForUpdateAsync(tenantId, userId, cancellationToken)
            ?? throw new KeyNotFoundException("Team member not found.");

        var roleIds = request.RoleIds.Distinct().ToList();
        var roles = await roleRepository.GetByIdsAsync(roleIds, tenantId, cancellationToken);
        if (roles.Count != roleIds.Count)
            throw new KeyNotFoundException("One or more roles were not found.");

        user.FullName = request.FullName.Trim();
        user.ApprovalLimit = request.ApprovalLimit;
        user.Roles.Clear();
        foreach (var role in roles)
            user.Roles.Add(role);

        await userRepository.UpdateUserAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
