using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class NotificationDTO
{
    public long Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Message { get; set; }
    public TypeNotification Type { get; set; }
    public string? Lien { get; set; }
    public bool Lu { get; set; }
    public DateTime DateCreation { get; set; }
}
