using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/taches")]
public class TacheController(ITacheService tacheService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TacheDTO>>> GetAll() =>
        Ok(await tacheService.FindAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<TacheDTO>> GetById(long id) =>
        Ok(await tacheService.FindByIdAsync(id));

    [HttpGet("projet/{projetId:long}")]
    public async Task<ActionResult<List<TacheDTO>>> GetByProjet(long projetId) =>
        Ok(await tacheService.FindByProjetAsync(projetId));

    [HttpGet("assigne/{assigneId:long}")]
    public async Task<ActionResult<List<TacheDTO>>> GetByAssigne(long assigneId) =>
        Ok(await tacheService.FindByAssigneAsync(assigneId));

    [HttpGet("en-retard")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<TacheDTO>>> GetEnRetard() =>
        Ok(await tacheService.FindLateAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<TacheDTO>> Create(TacheCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await tacheService.CreateTacheAsync(request));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<TacheDTO>> Update(long id, TacheUpdateRequest request) =>
        Ok(await tacheService.UpdateTacheAsync(id, request));

    [HttpPatch("{id:long}/statut")]
    public async Task<ActionResult<TacheDTO>> ChangeStatut(long id, [FromQuery] StatutTache nouveauStatut) =>
        Ok(await tacheService.ChangeStatutAsync(id, nouveauStatut));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> Delete(long id)
    {
        await tacheService.DeleteTacheAsync(id);
        return NoContent();
    }

    [HttpGet("{id:long}/suggestions")]
    public async Task<ActionResult<List<UserResumeDTO>>> SuggestAssignees(long id) =>
        Ok(await tacheService.SuggestAssigneesAsync(id));
}
