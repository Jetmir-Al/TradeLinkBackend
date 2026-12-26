using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Auth;
using TradeLinkBackend.Repositories.Auth.Interfaces;

namespace TradeLinkBackend.Repositories.Auth.Repository;

public class PasswordResetTokenRepository(ApplicationDbContext context) : IPasswordResetTokenRepository
{
    public Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        context.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public Task InvalidateActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        return context.PasswordResetTokens
            .Where(t => t.UserId == userId && t.UsedAt == null && t.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, now), cancellationToken);
    }

    public async Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken) =>
        await context.PasswordResetTokens.AddAsync(token, cancellationToken);

    public Task UpdateAsync(PasswordResetToken token, CancellationToken cancellationToken)
    {
        if (context.Entry(token).State == EntityState.Detached)
            context.PasswordResetTokens.Update(token);

        return Task.CompletedTask;
    }
}
