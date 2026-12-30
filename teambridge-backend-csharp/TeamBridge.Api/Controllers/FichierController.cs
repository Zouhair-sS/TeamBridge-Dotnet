using Microsoft.AspNetCore.Mvc;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Services;

namespace TeamBridge.Api.Controllers;

[ApiController]
[Route("api/fichiers")]
public class FichierController(IFichierService fichierService) : ControllerBase
{
    [HttpGet("projet/{projetId:long}")]
    public async Task<ActionResult<List<FichierDTO>>> GetByProjet(long projetId) =>
        Ok(await fichierService.FindByProjetAsync(projetId));

    [HttpGet("tache/{tacheId:long}")]
    public async Task<ActionResult<List<FichierDTO>>> GetByTache(long tacheId) =>
        Ok(await fichierService.FindByTacheAsync(tacheId));

    [HttpGet("uploader/{userId:long}")]
    public async Task<ActionResult<List<FichierDTO>>> GetByUploader(long userId) =>
        Ok(await fichierService.FindByUploaderAsync(userId));

    [HttpPost("upload")]
    public async Task<ActionResult<FichierDTO>> Upload([FromForm] FichierUploadRequest request) =>
        Ok(await fichierService.UploadAsync(request));

    [HttpGet("download/{id:long}")]
    public async Task<IActionResult> Download(long id)
    {
        var (chemin, typeMime, nom) = await fichierService.GetDownloadAsync(id);
        return PhysicalFile(chemin, typeMime, nom);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        await fichierService.DeleteFichierAsync(id);
        return NoContent();
    }
}
