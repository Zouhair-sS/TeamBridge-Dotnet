using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class NotificationRepository(AppDbContext db) : Repository<Notification>(db), INotificationRepository
{
    public Task<List<Notification>> FindByUserAsync(long userId) =>
        Query.Where(n => n.UserId == userId).OrderByDescending(n => n.DateCreation).ToListAsync();

    public Task<List<Notification>> FindUnreadByUserAsync(long userId) =>
        Query.Where(n => n.UserId == userId && !n.Lu).OrderByDescending(n => n.DateCreation).ToListAsync();

    public Task MarkAllAsReadAsync(long userId) =>
        Db.Notifications
            .Where(n => n.UserId == userId && !n.Lu)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.Lu, true));
}
