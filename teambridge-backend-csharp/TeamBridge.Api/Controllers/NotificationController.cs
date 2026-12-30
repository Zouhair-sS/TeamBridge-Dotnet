using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationController(INotificationService notificationService) : ControllerBase
{
    [HttpGet("user/{userId:long}/non-lues")]
    public async Task<ActionResult<List<NotificationDTO>>> GetNonLues(long userId) =>
        Ok(await notificationService.GetUnreadAsync(userId));

    [HttpGet("user/{userId:long}")]
    public async Task<ActionResult<List<NotificationDTO>>> GetAll(long userId) =>
        Ok(await notificationService.GetAllAsync(userId));

    [HttpPut("{notificationId:long}/lire")]
    public async Task<IActionResult> MarkAsRead(long notificationId)
    {
        await notificationService.MarkAsReadAsync(notificationId);
        return NoContent();
    }

    [HttpPut("user/{userId:long}/lire-tout")]
    public async Task<IActionResult> MarkAllAsRead(long userId)
    {
        await notificationService.MarkAllAsReadAsync(userId);
        return NoContent();
    }
}
