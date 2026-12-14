using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class UserRepository(ApplicationDbContext db) : IUserRepository
{
    /// <inheritdoc />
    public async Task AddUserAsync(User user, CancellationToken cancellationToken)
    {
        await db.Users.AddAsync(user, cancellationToken);
    }
    /// <inheritdoc />
    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower(), cancellationToken);
    }
    /// <inheritdoc />
    public async Task<IReadOnlyList<User>> GetApproversAboveLimitAsync(decimal orderTotal, CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking()
            .Where(u => u.ApprovalLimit == null 
                   || u.ApprovalLimit >= orderTotal)
            .ToListAsync(cancellationToken);
    }
    /// <inheritdoc />
    public async Task<User?> GetByEmailForAuthAsync(string email, CancellationToken cancellationToken)
    {
        return await db.Users.IgnoreQueryFilters()
            .Include(u => u.Roles)
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.Trim().ToLower(), cancellationToken);
    }
    /// <inheritdoc />
    public async Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Users.Include(u => u.Roles).Include(u => u.Tenant).FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
    /// <inheritdoc />
    public async Task<IReadOnlyList<User>> GetTeamMembersAsync(CancellationToken cancellationToken)
    {
        return await db.Users
            .AsNoTracking()
            .Include(u => u.Roles)
            .OrderBy(u => u.FullName)
            .ToListAsync(cancellationToken);
    }
    /// <inheritdoc />
    public async Task RemoveUserByIdAsync(Guid Id, CancellationToken cancellationToken)
    {
        await db.Users
            .Where(data => data.Id == Id)
            .ExecuteDeleteAsync(cancellationToken);
    }
    /// <inheritdoc />
    public async Task UpdateUserAsync(Guid userId, User user, CancellationToken cancellationToken)
    {
        await db.Users
            .Where(data => data.Id == userId)
            .ExecuteUpdateAsync(data => 
                data.SetProperty(d => d, user), 
                cancellationToken);
    }
}
