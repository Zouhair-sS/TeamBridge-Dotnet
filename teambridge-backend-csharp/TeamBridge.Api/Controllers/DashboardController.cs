using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(IProjetService projetService) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDTO>> GetStats() =>
        Ok(await projetService.GetDashboardStatsAsync());
}
