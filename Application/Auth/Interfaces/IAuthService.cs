using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Domain.Dtos;

namespace TradeLinkBackend.Application.Auth.Interfaces;

public interface IAuthService
{
    /// <summary>
    /// Login user request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Register user request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Refresh token request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Logout request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Forgot password request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken);
    /// <summary>
    /// Reset password request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken);

}
