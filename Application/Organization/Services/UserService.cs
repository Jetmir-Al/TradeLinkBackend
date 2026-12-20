using Microsoft.AspNetCore.Identity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Organization.Services;

public class UserService(
    ITenantContext tenantContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository) : IUserService
{
    /// <inheritdoc />
    public async Task<User> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = tenantContext.UserId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        return await userRepository.GetByIdWithRolesAsync(userId, cancellationToken);
    }

    public async Task RegisterUserAsync(RegisterUserRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");
        
        if (await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");
       
        var assignedRoles = new List<Role>();
        
        foreach (var roleId in request.RoleIds.Distinct())
        {
            var role = await roleRepository.GetByIdAsync(roleId, cancellationToken)
                ?? throw new KeyNotFoundException($"Role {roleId} was not found.");
            assignedRoles.Add(role);
        }
        var user = User.Create(
            request.FullName,
            request.Email,
            string.Empty,
            request.ApprovalLimit,
            tenantId,
            assignedRoles
        );
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        await userRepository.AddUserAsync(user, cancellationToken);
    }

    ///<inheritdoc />
    public Task<IReadOnlyList<User>> GetTeamMembersAsync(CancellationToken cancellationToken)
    => userRepository.GetTeamMembersAsync(cancellationToken);
    
    /// <inheritdoc />
    public async Task InviteMemberAsync(InviteTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId
            ?? throw new UnauthorizedAccessException("Tenant context is missing.");

        if (await userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");

        var assignedRoles = new List<Role>();
        foreach (var roleId in request.RoleIds.Distinct())
        {
            var role = await roleRepository.GetByIdAsync(roleId, cancellationToken)
                ?? throw new KeyNotFoundException($"Role {roleId} was not found.");
            assignedRoles.Add(role);
        }

        var user = User.Create(
            request.FullName,
            request.Email,
            string.Empty, 
            request.ApprovalLimit,
            tenantId,
            assignedRoles
        );
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.TemporaryPassword);

        await userRepository.AddUserAsync(user, cancellationToken);

    }
    /// <inheritdoc />
    public async Task RemoveMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (tenantContext.UserId == userId)
            throw new InvalidOperationException("You cannot remove your own account.");

        var user = await userRepository.GetByIdWithRolesAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("Team member not found.");

        await userRepository.RemoveUserByIdAsync(user.Id, cancellationToken);
    }
    /// <inheritdoc />
    public async Task UpdateMemberAsync(Guid userId, UpdateTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        var user = User.Update(
            request.FullName,
            request.ApprovalLimit,
            request.RoleIds
        );

        await userRepository.UpdateUserAsync(userId, user, cancellationToken);
    }
}
