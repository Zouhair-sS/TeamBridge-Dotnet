using System.Globalization;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;

namespace TeamBridge.Api.Security;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public bool IsAuthenticated => accessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public long? IdOrNull =>
        IsAuthenticated && long.TryParse(Claim(JwtClaims.UserId), CultureInfo.InvariantCulture, out var id) ? id : null;

    public long Id => IdOrNull ?? throw new UnauthorizedException();

    public Role Role => Enum.TryParse<Role>(Claim(JwtClaims.Role), out var role) ? role : Role.MEMBRE;

    public bool IsAdmin => IsAuthenticated && Role == Role.ADMIN;

    public bool IsManager => IsAuthenticated && (Role is Role.ADMIN or Role.RESPONSABLE);

    public string? IpAdresse => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public void EnsureSelfOrAdmin(long userId)
    {
        if (!IsAdmin && Id != userId)
        {
            throw new ForbiddenException();
        }
    }

    public void EnsureSelfOrManager(long userId)
    {
        if (!IsManager && Id != userId)
        {
            throw new ForbiddenException();
        }
    }

    private string? Claim(string type) => accessor.HttpContext?.User.FindFirst(type)?.Value;
}
