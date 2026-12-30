using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Security;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<UserDTO>>> GetAll() =>
        Ok(await userService.FindAllAsync());

    [HttpGet("paginated")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<PageDTO<UserDTO>>> GetPage([FromQuery] int page = 0, [FromQuery] int size = 20) =>
        Ok(await userService.FindPageAsync(page, size));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserDTO>> GetById(long id) =>
        Ok(await userService.FindByIdAsync(id));

    [HttpGet("email/{email}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<UserDTO>> GetByEmail(string email) =>
        Ok(await userService.FindByEmailAsync(email));

    [HttpGet("role/{role}")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<UserDTO>>> GetByRole(Role role) =>
        Ok(await userService.FindByRoleAsync(role));

    [HttpGet("search")]
    [Authorize(Roles = Roles.Gestionnaires)]
    public async Task<ActionResult<List<UserDTO>>> Search([FromQuery] string nom) =>
        Ok(await userService.SearchByNomAsync(nom));

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UserDTO>> Create(UserCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await userService.CreateUserAsync(request));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<UserDTO>> Update(long id, UserUpdateRequest request) =>
        Ok(await userService.UpdateUserAsync(id, request));

    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(long id)
    {
        await userService.DeleteUserAsync(id);
        return NoContent();
    }

    [HttpGet("{userId:long}/competences")]
    public async Task<ActionResult<List<UserCompetenceDTO>>> GetCompetences(long userId) =>
        Ok(await userService.GetCompetencesAsync(userId));

    [HttpPost("{userId:long}/competences/{competenceId:long}")]
    public async Task<IActionResult> AddCompetence(long userId, long competenceId, [FromQuery] int niveau, [FromQuery] int? anneesExperience)
    {
        await userService.AddCompetenceAsync(userId, competenceId, niveau, anneesExperience);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpDelete("{userId:long}/competences/{competenceId:long}")]
    public async Task<IActionResult> RemoveCompetence(long userId, long competenceId)
    {
        await userService.RemoveCompetenceAsync(userId, competenceId);
        return NoContent();
    }

    [HttpGet("{userId:long}/projets")]
    public async Task<ActionResult<List<ProjetDTO>>> GetProjets(long userId) =>
        Ok(await userService.GetProjetsAsync(userId));

    [HttpGet("{userId:long}/projets/responsable")]
    public async Task<ActionResult<List<ProjetDTO>>> GetProjetsResponsable(long userId) =>
        Ok(await userService.GetProjetsResponsableAsync(userId));

    [HttpGet("{userId:long}/equipes")]
    public async Task<ActionResult<List<EquipeDTO>>> GetEquipes(long userId) =>
        Ok(await userService.GetEquipesAsync(userId));
}
