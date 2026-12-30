using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class Notification
{
    public long Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Message { get; set; }
    public TypeNotification Type { get; set; }
    public string? Lien { get; set; }
    public bool Lu { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.Now;

    public long UserId { get; set; }
    public User User { get; set; } = null!;
}
