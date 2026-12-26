using Microsoft.EntityFrameworkCore;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Models.Auth;
using TradeLinkBackend.Repositories.Auth.Interfaces;

namespace TradeLinkBackend.Repositories.Auth.Repository;

public class RefreshTokenRepository(ApplicationDbContext context) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken) =>
        await context.RefreshTokens.AddAsync(refreshToken, cancellationToken);

    public Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        if (context.Entry(refreshToken).State == EntityState.Detached)
            context.RefreshTokens.Update(refreshToken);

        return Task.CompletedTask;
    }
}
