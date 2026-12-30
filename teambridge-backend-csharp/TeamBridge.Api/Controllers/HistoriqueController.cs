using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/historique")]
public class HistoriqueController(IHistoriqueService historiqueService) : ControllerBase
{
    [HttpGet("entite/{entite}/{entiteId:long}")]
    public async Task<ActionResult<List<HistoriqueActionDTO>>> GetByEntite(string entite, long entiteId) =>
        Ok(await historiqueService.GetByEntiteAsync(entite, entiteId));

    [HttpGet("utilisateur/{utilisateurId:long}")]
    public async Task<ActionResult<List<HistoriqueActionDTO>>> GetByUtilisateur(long utilisateurId) =>
        Ok(await historiqueService.GetByUtilisateurAsync(utilisateurId));

    [HttpGet("action/{typeAction}")]
    public async Task<ActionResult<List<HistoriqueActionDTO>>> GetByAction(TypeAction typeAction) =>
        Ok(await historiqueService.GetByActionAsync(typeAction));

    [HttpGet("recents")]
    public async Task<ActionResult<List<HistoriqueActionDTO>>> GetRecents([FromQuery] int limit = 50) =>
        Ok(await historiqueService.GetRecentsAsync(limit));

    [HttpGet("periode")]
    public async Task<ActionResult<List<HistoriqueActionDTO>>> GetByPeriode([FromQuery] DateTime debut, [FromQuery] DateTime fin) =>
        Ok(await historiqueService.GetByPeriodeAsync(debut, fin));

    [HttpGet("stats")]
    public async Task<ActionResult<HistoriqueStatsDTO>> GetStats() =>
        Ok(await historiqueService.GetStatsAsync());
}
