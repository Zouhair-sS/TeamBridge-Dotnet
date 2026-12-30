using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace TeamBridge.Api.Security;

public class JwtOptions
{
    public string Secret { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 1440;
    public int RefreshExpirationDays { get; set; } = 7;

    public TokenValidationParameters ToValidationParameters() => new()
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = SigningKey(),
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        NameClaimType = JwtClaims.Email,
        RoleClaimType = JwtClaims.Role
    };

    public SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(Secret));
}
