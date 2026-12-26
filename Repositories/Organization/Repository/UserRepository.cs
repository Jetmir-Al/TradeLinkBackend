using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<CurrentUserDto?> GetCurrentUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var data = await context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.ApprovalLimit,
                Tenant = new TenantSummaryDto(
                    u.Tenant.Id,
                    u.Tenant.Name,
                    u.Tenant.LogoUrl,
                    u.Tenant.Country,
                    u.Tenant.IsVerified,
                    u.Tenant.DefaultCurrency,
                    u.Tenant.CreditLimit,
                    u.Tenant.AvailableCredit)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (data is null)
            return null;

        var roles = await context.Roles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.Users.Any(u => u.Id == userId))
            .Select(r => new RoleDto(r.Id, r.Name, r.Description, r.TenantId == null, r.Permissions))
            .ToListAsync(cancellationToken);

        return new CurrentUserDto(
            data.Id,
            data.FullName,
            data.Email,
            data.ApprovalLimit,
            roles.Select(r => r.Name).ToList(),
            roles.SelectMany(r => r.Permissions).Distinct().ToList(),
            data.Tenant);
    }

    public Task<AuthAccountDto?> GetByEmailForAuthAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim();
        return SelectAccounts(context.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(u => EF.Functions.ILike(u.Email, normalizedEmail)))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<AuthAccountDto?> GetAuthAccountByIdAsync(Guid userId, CancellationToken cancellationToken) =>
        SelectAccounts(context.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(u => u.Id == userId))
            .FirstOrDefaultAsync(cancellationToken);

    private static IQueryable<AuthAccountDto> SelectAccounts(IQueryable<User> users) =>
        users.Select(u => new AuthAccountDto(
            u.Id,
            u.FullName,
            u.Email,
            u.PasswordHash,
            u.ApprovalLimit,
            u.TenantId,
            u.Tenant.Name,
            u.Tenant.AccountType,
            u.Tenant.DefaultCurrency,
            u.Tenant.CreditLimit,
            u.Tenant.AvailableCredit,
            u.Tenant.IsActive,
            u.Roles.Select(r => r.Name).ToList()));

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim();
        return context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => EF.Functions.ILike(u.Email, normalizedEmail), cancellationToken);
    }

    public async Task<IReadOnlyList<TeamMemberDto>> GetTeamMembersAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.FullName)
            .Select(u => new TeamMemberDto(
                u.Id,
                u.FullName,
                u.Email,
                u.ApprovalLimit,
                u.Roles.Select(r => r.Name).ToList()))
            .ToListAsync(cancellationToken);

    public async Task<User?> GetForUpdateAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.TenantId == tenantId, cancellationToken);

        if (user is not null)
            await context.Entry(user).Collection(u => u.Roles).LoadAsync(cancellationToken);

        return user;
    }

    public async Task AddUserAsync(User user, CancellationToken cancellationToken) =>
        await context.Users.AddAsync(user, cancellationToken);

    public Task UpdateUserAsync(User user, CancellationToken cancellationToken)
    {
        //execute update async
        if (context.Entry(user).State == EntityState.Detached)
            context.Users.Update(user);

        return Task.CompletedTask;
    }

    public Task RemoveUserByIdAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken) =>
        context.Users
            .Where(u => u.Id == userId && u.TenantId == tenantId)
            .ExecuteDeleteAsync(cancellationToken);
}
