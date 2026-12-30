using System.Globalization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace TeamBridge.Api.Security;

public class JwtService(IOptions<JwtOptions> options) : IJwtService
{
    private readonly JwtOptions _options = options.Value;
    private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false };

    public string GenerateToken(string email, long userId, string role) =>
        CreateToken(new Dictionary<string, object>
        {
            [JwtClaims.Email] = email,
            [JwtClaims.UserId] = userId,
            [JwtClaims.Role] = role,
            [JwtClaims.Type] = JwtClaims.AccessToken
        }, TimeSpan.FromMinutes(_options.ExpirationMinutes));

    public string GenerateRefreshToken(string email, long userId) =>
        CreateToken(new Dictionary<string, object>
        {
            [JwtClaims.Email] = email,
            [JwtClaims.UserId] = userId,
            [JwtClaims.Type] = JwtClaims.RefreshToken
        }, TimeSpan.FromDays(_options.RefreshExpirationDays));

    public async Task<long?> ValidateRefreshTokenAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        var result = await _handler.ValidateTokenAsync(refreshToken, _options.ToValidationParameters());

        if (!result.IsValid
            || result.ClaimsIdentity.FindFirst(JwtClaims.Type)?.Value != JwtClaims.RefreshToken
            || !long.TryParse(result.ClaimsIdentity.FindFirst(JwtClaims.UserId)?.Value, CultureInfo.InvariantCulture, out var userId))
        {
            return null;
        }

        return userId;
    }

    private string CreateToken(Dictionary<string, object> claims, TimeSpan duration)
    {
        var now = DateTime.UtcNow;

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Claims = claims,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(duration),
            SigningCredentials = new SigningCredentials(_options.SigningKey(), SecurityAlgorithms.HmacSha256)
        });
    }
}
