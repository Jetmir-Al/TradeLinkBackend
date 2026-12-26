using TradeLinkBackend.Domain.Models.Auth;

namespace TradeLinkBackend.Repositories.Auth.Interfaces;

public interface IPasswordResetTokenRepository
{
    /// <summary>
    /// Get by token hash async
    /// </summary>
    /// <param name="tokenHash"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>
    /// Invalidate active tokens for user async 
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task InvalidateActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken);
    /// <summary>
    /// Add token async
    /// </summary>
    /// <param name="token"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken);
    /// <summary>
    /// Update token async
    /// </summary>
    /// <param name="token"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(PasswordResetToken token, CancellationToken cancellationToken);
}
