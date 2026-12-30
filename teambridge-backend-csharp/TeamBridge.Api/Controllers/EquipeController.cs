using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/equipes")]
public class EquipeController(IEquipeService equipeService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EquipeDTO>>> GetAll() =>
        Ok(await equipeService.FindAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EquipeDTO>> GetById(long id) =>
        Ok(await equipeService.FindByIdAsync(id));

    [HttpGet("chef/{chefId:long}")]
    public async Task<ActionResult<List<EquipeDTO>>> GetByChef(long chefId) =>
        Ok(await equipeService.FindByChefAsync(chefId));

    [HttpGet("membre/{userId:long}")]
    public async Task<ActionResult<List<EquipeDTO>>> GetByMembre(long userId) =>
        Ok(await equipeService.FindByMembreAsync(userId));

    [HttpGet("sans-chef")]
    public async Task<ActionResult<List<EquipeDTO>>> GetSansChef() =>
        Ok(await equipeService.FindSansChefAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<EquipeDTO>> Create(EquipeCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await equipeService.CreateEquipeAsync(request));

    [HttpPut("{id:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<EquipeDTO>> Update(long id, EquipeUpdateRequest request) =>
        Ok(await equipeService.UpdateEquipeAsync(id, request));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(long id)
    {
        await equipeService.DeleteEquipeAsync(id);
        return NoContent();
    }

    [HttpGet("{equipeId:long}/membres")]
    public async Task<ActionResult<List<UserResumeDTO>>> GetMembres(long equipeId) =>
        Ok(await equipeService.GetMembresAsync(equipeId));

    [HttpPost("{equipeId:long}/membres/{userId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> AddMembre(long equipeId, long userId)
    {
        await equipeService.AddMembreAsync(equipeId, userId);
        return NoContent();
    }

    [HttpDelete("{equipeId:long}/membres/{userId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> RemoveMembre(long equipeId, long userId)
    {
        await equipeService.RemoveMembreAsync(equipeId, userId);
        return NoContent();
    }

    [HttpPut("{equipeId:long}/chef/{userId:long}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<IActionResult> SetChef(long equipeId, long userId)
    {
        await equipeService.SetChefAsync(equipeId, userId);
        return NoContent();
    }

    [HttpGet("{id:long}/stats")]
    public async Task<ActionResult<EquipeStatsDTO>> GetStats(long id) =>
        Ok(await equipeService.GetStatsAsync(id));
}
