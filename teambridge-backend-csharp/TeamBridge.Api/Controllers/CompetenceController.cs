using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/competences")]
public class CompetenceController(ICompetenceService competenceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CompetenceDTO>>> GetAll() =>
        Ok(await competenceService.FindAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CompetenceDTO>> GetById(long id) =>
        Ok(await competenceService.FindByIdAsync(id));

    [HttpGet("nom/{nom}")]
    public async Task<ActionResult<CompetenceDTO>> GetByNom(string nom) =>
        Ok(await competenceService.FindByNomAsync(nom));

    [HttpGet("categorie/{categorie}")]
    public async Task<ActionResult<List<CompetenceDTO>>> GetByCategorie(string categorie) =>
        Ok(await competenceService.FindByCategorieAsync(categorie));

    [HttpGet("disponibles")]
    public async Task<ActionResult<List<CompetenceDTO>>> GetDisponibles() =>
        Ok(await competenceService.GetDisponiblesAsync());

    [HttpGet("stats/categories")]
    public async Task<ActionResult<List<CategorieStatDTO>>> GetStatsByCategorie() =>
        Ok(await competenceService.GetStatsByCategorieAsync());

    [HttpGet("{id:long}/utilisateurs")]
    public async Task<ActionResult<List<UserResumeDTO>>> GetUtilisateurs(long id, [FromQuery] NiveauCompetence niveauMin = NiveauCompetence.DEBUTANT) =>
        Ok(await competenceService.FindUsersAsync(id, niveauMin));

    [HttpGet("recommandations/{userId:long}")]
    public async Task<ActionResult<List<CompetenceDTO>>> GetRecommandees(long userId) =>
        Ok(await competenceService.GetRecommandeesAsync(userId));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<CompetenceDTO>> Create(CompetenceCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await competenceService.CreateCompetenceAsync(request));

    [HttpPut("{id:long}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<CompetenceDTO>> Update(long id, CompetenceUpdateRequest request) =>
        Ok(await competenceService.UpdateCompetenceAsync(id, request));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(long id)
    {
        await competenceService.DeleteCompetenceAsync(id);
        return NoContent();
    }
}
