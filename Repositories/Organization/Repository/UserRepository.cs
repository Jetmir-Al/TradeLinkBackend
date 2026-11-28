using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Repositories.Organization.Repository;

public class UserRepository : IUserRepository
{
    public Task AddUserAsync(User user, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<User>> GetApproversAboveLimitAsync(decimal orderTotal, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<User?> GetByEmailForAuthAsync(string email, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<User>> GetTeamMembersAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task RemoveUserByIdAsync(Guid Id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateUserAsync(User user, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
