namespace TeamBridge.Api.Security;

public static class JwtClaims
{
    public const string Email = "sub";
    public const string UserId = "userId";
    public const string Role = "role";
    public const string Type = "tokenType";
    public const string AccessToken = "access";
    public const string RefreshToken = "refresh";
}
