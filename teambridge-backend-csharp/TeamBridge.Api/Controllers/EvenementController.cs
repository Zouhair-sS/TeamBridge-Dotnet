using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/evenements")]
public class EvenementController(IEvenementService evenementService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EvenementDTO>>> GetAll() =>
        Ok(await evenementService.FindAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EvenementDTO>> GetById(long id) =>
        Ok(await evenementService.FindByIdAsync(id));

    [HttpGet("prochains")]
    public async Task<ActionResult<List<EvenementDTO>>> GetProchains() =>
        Ok(await evenementService.FindProchainsAsync());

    [HttpGet("projet/{projetId:long}")]
    public async Task<ActionResult<List<EvenementDTO>>> GetByProjet(long projetId) =>
        Ok(await evenementService.FindByProjetAsync(projetId));

    [HttpGet("participant/{userId:long}")]
    public async Task<ActionResult<List<EvenementDTO>>> GetByParticipant(long userId) =>
        Ok(await evenementService.FindByParticipantAsync(userId));

    [HttpGet("periode")]
    public async Task<ActionResult<List<EvenementDTO>>> GetByPeriode([FromQuery] DateTime debut, [FromQuery] DateTime fin) =>
        Ok(await evenementService.FindBetweenAsync(debut, fin));

    [HttpGet("stats")]
    public async Task<ActionResult<EvenementStatsDTO>> GetStats() =>
        Ok(await evenementService.GetStatsAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<EvenementDTO>> Create(EvenementCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await evenementService.CreateEvenementAsync(request));

    [HttpPut("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<EvenementDTO>> Update(long id, EvenementUpdateRequest request) =>
        Ok(await evenementService.UpdateEvenementAsync(id, request));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> Delete(long id)
    {
        await evenementService.DeleteEvenementAsync(id);
        return NoContent();
    }

    [HttpPost("{evenementId:long}/inscription/{userId:long}")]
    public async Task<IActionResult> Inscrire(long evenementId, long userId)
    {
        await evenementService.InscrireParticipantAsync(evenementId, userId);
        return NoContent();
    }

    [HttpDelete("{evenementId:long}/desinscription/{userId:long}")]
    public async Task<IActionResult> Desinscrire(long evenementId, long userId)
    {
        await evenementService.DesinscrireParticipantAsync(evenementId, userId);
        return NoContent();
    }
}
