using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;
using TradeLinkBackend.Application.Auth.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Auth;
using TradeLinkBackend.Domain.Models.Organization;
using TradeLinkBackend.Infrastructure.Infrastructures;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Middlewares;
using TradeLinkBackend.Repositories.Auth.Interfaces;
using TradeLinkBackend.Repositories.Organization.Interfaces;

namespace TradeLinkBackend.Application.Auth.Services;

public class AuthService(
    IHostEnvironment env,
    JwtTokenGenerator jwtTokenGenerator,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ITenantRepository tenantRepository,
    IWarehouseRepository warehouseRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IAuthService
{
    private const string RefreshCookieName = "tradelink_refresh";

    public Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var account = await userRepository.GetByEmailForAuthAsync(request.Email, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!account.TenantIsActive)
            throw new UnauthorizedAccessException("Account is inactive.");

        var hasher = new PasswordHasher<AuthAccountDto>();
        if (hasher.VerifyHashedPassword(account, account.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password.");

        return await IssueTokensAsync(account, existingRefreshTokenToRevoke: null, cancellationToken);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return;

        var hash = HashToken(request.RefreshToken);
        var stored = await refreshTokenRepository.GetByTokenHashAsync(hash, cancellationToken);
        if (stored is null || stored.RevokedAt is not null)
            return;

        stored.RevokedAt = DateTimeOffset.UtcNow;
        await refreshTokenRepository.UpdateAsync(stored, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken)
    {
        var rawToken = request.RefreshToken;
        if (string.IsNullOrWhiteSpace(rawToken))
            throw new UnauthorizedAccessException("Refresh token is missing.");

        var hash = HashToken(rawToken);
        var stored = await refreshTokenRepository.GetByTokenHashAsync(hash, cancellationToken);
        if (stored is null || !stored.IsActive)
            throw new UnauthorizedAccessException("Refresh token is invalid or expired.");

        var account = await userRepository.GetAuthAccountByIdAsync(stored.UserId, cancellationToken);
        if (account is null || !account.TenantIsActive)
            throw new UnauthorizedAccessException("Account is inactive.");

        return await IssueTokensAsync(account, stored, cancellationToken);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
            throw new ConflictException("Email is already registered.");

        if (await tenantRepository.ExistsByTaxVatIdAsync(request.TaxVatId.Trim(), cancellationToken))
            throw new ConflictException("Tax/VAT ID is already registered.");

        var adminRole = await roleRepository.GetSystemRoleByNameAsync("Admin", cancellationToken)
            ?? throw new InvalidOperationException("System role 'Admin' is missing.");

        var now = DateTimeOffset.UtcNow;
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = request.CompanyName.Trim(),
            Description = string.Empty,
            TaxVatId = request.TaxVatId.Trim(),
            AccountType = request.AccountType,
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Country = request.Country.Trim(),
            PostalCode = request.PostalCode.Trim(),
            IsActive = true,
            IsVerified = false,
            DefaultCurrency = "USD",
            CreatedAt = now
        };

        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Main Headquarters & Receiving",
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Country = request.Country.Trim(),
            PostalCode = request.PostalCode.Trim(),
            IsDefault = true,
            CreatedAt = now
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            TenantId = tenant.Id,
            CreatedAt = now,
            Roles = [adminRole]
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);

        await tenantRepository.AddAsync(tenant, cancellationToken);
        await warehouseRepository.AddAsync(warehouse, cancellationToken);
        await userRepository.AddUserAsync(user, cancellationToken);

        var account = new AuthAccountDto(
            user.Id,
            user.FullName,
            user.Email,
            user.PasswordHash,
            user.ApprovalLimit,
            tenant.Id,
            tenant.Name,
            tenant.AccountType,
            tenant.DefaultCurrency,
            tenant.CreditLimit,
            tenant.AvailableCredit,
            tenant.IsActive,
            [adminRole.Name]);

        return await IssueTokensAsync(account, existingRefreshTokenToRevoke: null, cancellationToken);
    }

    public Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task<AuthResponse> IssueTokensAsync(
        AuthAccountDto account, RefreshToken? existingRefreshTokenToRevoke, CancellationToken cancellationToken)
    {
        var accessToken = jwtTokenGenerator.GenerateToken(account);
        var expiresAt = DateTimeOffset.UtcNow.AddHours(8);

        var rawRefreshToken = GenerateOpaqueToken();
        var newRefreshHash = HashToken(rawRefreshToken);
        var refreshExpiresAt = DateTimeOffset.UtcNow.AddDays(14);

        if (existingRefreshTokenToRevoke is not null)
        {
            existingRefreshTokenToRevoke.RevokedAt = DateTimeOffset.UtcNow;
            existingRefreshTokenToRevoke.ReplacedByTokenHash = newRefreshHash;
            await refreshTokenRepository.UpdateAsync(existingRefreshTokenToRevoke, cancellationToken);
        }

        await refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = account.Id,
            TokenHash = newRefreshHash,
            ExpiresAt = refreshExpiresAt
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            AccessToken: accessToken,
            ExpiresAt: expiresAt,
            User: new AuthUserDto(
                account.Id,
                account.FullName,
                account.Email,
                account.ApprovalLimit,
                account.Roles
            ),
            Tenant: new AuthTenantDto(
                account.TenantId,
                account.TenantName,
                account.AccountType.ToString(),
                account.DefaultCurrency,
                account.CreditLimit,
                account.AvailableCredit
            )
        );
    }

    private CookieOptions BuildCookieOptions(DateTimeOffset expiresAt) => new()
    {
        HttpOnly = true,
        Secure = !env.IsDevelopment(),
        SameSite = env.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
        Expires = expiresAt,
        Path = "/api/auth"
    };

    private static string GenerateOpaqueToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    private static string HashToken(string rawToken)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
