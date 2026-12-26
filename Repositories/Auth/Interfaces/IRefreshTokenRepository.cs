using TradeLinkBackend.Domain.Models.Auth;

namespace TradeLinkBackend.Repositories.Auth.Interfaces;

public interface IRefreshTokenRepository
{
    /// <summary>
    /// Get by token hash async 
    /// </summary>
    /// <param name="tokenHash"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    /// <summary>
    /// Add token async
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    /// <summary>
    /// Update token
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
}
