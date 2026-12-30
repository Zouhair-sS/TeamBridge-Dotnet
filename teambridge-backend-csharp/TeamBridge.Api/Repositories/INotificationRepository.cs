using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<List<Notification>> FindByUserAsync(long userId);
    Task<List<Notification>> FindUnreadByUserAsync(long userId);
    Task MarkAllAsReadAsync(long userId);
}
