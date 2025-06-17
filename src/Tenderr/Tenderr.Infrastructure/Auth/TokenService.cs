using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Tenderr.Application.Auth;
using Tenderr.Domain.Entities;

namespace Tenderr.Infrastructure.Auth;
public class TokenService : ITokenService
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration;
    
    // This would typically be stored in a database table
    private readonly Dictionary<string, RefreshTokenData> _refreshTokens = new();

    public TokenService(UserManager<User> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<TokenResult> GenerateAccessTokenAsync(User user)
    {
        try
        {
            // Create claims for the JWT token
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new("firstName", user.FirstName ?? string.Empty),
                new("lastName", user.LastName ?? string.Empty)
            };

            // Add user roles to claims
            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            // Create the JWT token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:AccessTokenExpiryMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new TokenResult(tokenString, expiry, true);
        }
        catch (Exception ex)
        {
            return new TokenResult(string.Empty, DateTime.MinValue, false, ex.Message);
        }
    }

    public TokenResult GenerateRefreshToken(User user)
    {
        try
        {
            // Generate a cryptographically secure random token
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var refreshToken = Convert.ToBase64String(randomBytes);

            var expiry = DateTime.UtcNow.AddDays(int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"]!));

            // Store refresh token (in production, this should be in a database)
            _refreshTokens[refreshToken] = new RefreshTokenData(user.Id, expiry);

            return new TokenResult(refreshToken, expiry, true);
        }
        catch (Exception ex)
        {
            return new TokenResult(string.Empty, DateTime.MinValue, false, ex.Message);
        }
    }

    // Additional methods for token validation, refresh, etc. would go here
    public Task<TokenResult> RefreshAccessTokenAsync(string refreshToken) =>
        // Implementation for refreshing access tokens
        throw new NotImplementedException();

    public Task<bool> ValidateTokenAsync(string token) =>
        // Implementation for token validation
        throw new NotImplementedException();

    public Task RevokeRefreshTokenAsync(string refreshToken) =>
        // Implementation for revoking refresh tokens
        throw new NotImplementedException();

}

internal record RefreshTokenData(string UserId, DateTime ExpiryDate);
