using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/projets")]
public class ProjetController(IProjetService projetService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProjetDTO>>> GetAll() =>
        Ok(await projetService.FindAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProjetDTO>> GetById(long id) =>
        Ok(await projetService.FindByIdAsync(id));

    [HttpGet("statut/{statut}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<ProjetDTO>>> GetByStatut(StatutProjet statut) =>
        Ok(await projetService.FindByStatutAsync(statut));

    [HttpGet("responsable/{responsableId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<ProjetDTO>>> GetByResponsable(long responsableId) =>
        Ok(await projetService.FindByResponsableAsync(responsableId));

    [HttpGet("en-retard")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<ProjetDTO>>> GetEnRetard() =>
        Ok(await projetService.FindLateAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<ProjetDTO>> Create(ProjetCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await projetService.CreateProjetAsync(request));

    [HttpPut("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<ProjetDTO>> Update(long id, ProjetUpdateRequest request) =>
        Ok(await projetService.UpdateProjetAsync(id, request));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> Delete(long id)
    {
        await projetService.DeleteProjetAsync(id);
        return NoContent();
    }

    [HttpPost("{projetId:long}/participants/{userId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> AddParticipant(long projetId, long userId)
    {
        await projetService.AddParticipantAsync(projetId, userId);
        return NoContent();
    }

    [HttpDelete("{projetId:long}/participants/{userId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> RemoveParticipant(long projetId, long userId)
    {
        await projetService.RemoveParticipantAsync(projetId, userId);
        return NoContent();
    }

    [HttpGet("{id:long}/budget")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<BudgetSuiviDTO>> GetBudget(long id) =>
        Ok(await projetService.GetBudgetSuiviAsync(id));

    [HttpGet("{projetId:long}/membres")]
    public async Task<ActionResult<List<UserResumeDTO>>> GetMembres(long projetId) =>
        Ok(await projetService.GetMembresAsync(projetId));
}
