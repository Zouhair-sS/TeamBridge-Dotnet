using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;

namespace TeamBridge.Api.Services;

public interface ICommentaireService
{
    Task<List<CommentaireDTO>> FindByTacheAsync(long tacheId);
    Task<CommentaireDTO> AddCommentaireAsync(long tacheId, CommentaireCreateRequest request);
    Task<CommentaireDTO> RepondreAsync(long commentaireId, CommentaireCreateRequest request);
    Task DeleteCommentaireAsync(long id);
}
