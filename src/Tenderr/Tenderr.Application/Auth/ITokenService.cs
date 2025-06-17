using Tenderr.Domain.Entities;

namespace Tenderr.Application.Auth;

public interface ITokenService
{
    Task<TokenResult> GenerateAccessTokenAsync(User user);
    TokenResult GenerateRefreshToken(User user);   
    Task<TokenResult> RefreshAccessTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
    Task RevokeRefreshTokenAsync(string refreshToken);
}

public record TokenResult(
    string Token,
    DateTime ExpiryDate,
    bool IsSuccess,
    string? Error = null
);
