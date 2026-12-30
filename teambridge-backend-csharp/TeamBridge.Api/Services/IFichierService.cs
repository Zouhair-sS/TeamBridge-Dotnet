using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;

namespace TeamBridge.Api.Services;

public interface IFichierService
{
    Task<List<FichierDTO>> FindByProjetAsync(long projetId);
    Task<List<FichierDTO>> FindByTacheAsync(long tacheId);
    Task<List<FichierDTO>> FindByUploaderAsync(long userId);
    Task<FichierDTO> UploadAsync(FichierUploadRequest request);
    Task<(string Chemin, string TypeMime, string Nom)> GetDownloadAsync(long id);
    Task DeleteFichierAsync(long id);
}
