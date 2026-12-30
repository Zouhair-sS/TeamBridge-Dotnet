using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Security;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    long Id { get; }
    long? IdOrNull { get; }
    Role Role { get; }
    bool IsAdmin { get; }
    bool IsManager { get; }
    string? IpAdresse { get; }
    void EnsureSelfOrAdmin(long userId);
    void EnsureSelfOrManager(long userId);
}
