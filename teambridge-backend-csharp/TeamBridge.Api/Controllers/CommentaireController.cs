using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/commentaires")]
public class CommentaireController(ICommentaireService commentaireService) : ControllerBase
{
    [HttpGet("tache/{tacheId:long}")]
    public async Task<ActionResult<List<CommentaireDTO>>> GetByTache(long tacheId) =>
        Ok(await commentaireService.FindByTacheAsync(tacheId));

    [HttpPost("tache/{tacheId:long}")]
    public async Task<ActionResult<CommentaireDTO>> Create(long tacheId, CommentaireCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await commentaireService.AddCommentaireAsync(tacheId, request));

    [HttpPost("{commentaireId:long}/repondre")]
    public async Task<ActionResult<CommentaireDTO>> Repondre(long commentaireId, CommentaireCreateRequest request) =>
        StatusCode(StatusCodes.Status201Created, await commentaireService.RepondreAsync(commentaireId, request));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        await commentaireService.DeleteCommentaireAsync(id);
        return NoContent();
    }
}
