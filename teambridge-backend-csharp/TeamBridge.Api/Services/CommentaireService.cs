using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class CommentaireService(
    ICommentaireRepository commentaireRepository,
    ITacheRepository tacheRepository,
    IUserRepository userRepository,
    INotificationService notificationService,
    ICurrentUser currentUser) : ICommentaireService
{
    public async Task<List<CommentaireDTO>> FindByTacheAsync(long tacheId)
    {
        await GetTacheAsync(tacheId);
        return (await commentaireRepository.FindRacinesByTacheAsync(tacheId)).Select(c => c.ToDto()).ToList();
    }

    public async Task<CommentaireDTO> AddCommentaireAsync(long tacheId, CommentaireCreateRequest request)
    {
        var tache = await GetTacheAsync(tacheId);
        var parent = request.ParentId is { } parentId ? await GetCommentaireAsync(parentId) : null;

        if (parent is not null && parent.TacheId != tacheId)
        {
            throw new BusinessRuleException("Le commentaire parent appartient à une autre tâche", "INVALID_PARENT");
        }

        return await CreateAsync(tache, request.Contenu!, parent);
    }

    public async Task<CommentaireDTO> RepondreAsync(long commentaireId, CommentaireCreateRequest request)
    {
        var parent = await GetCommentaireAsync(commentaireId);
        return await CreateAsync(await GetTacheAsync(parent.TacheId), request.Contenu!, parent);
    }

    public async Task DeleteCommentaireAsync(long id)
    {
        var commentaire = await GetCommentaireAsync(id);

        if (commentaire.AuteurId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new ForbiddenException("Seul l'auteur ou un administrateur peut supprimer ce commentaire.");
        }

        await commentaireRepository.DeleteAsync(commentaire);
    }

    private async Task<CommentaireDTO> CreateAsync(Tache tache, string contenu, Commentaire? parent)
    {
        var commentaire = await commentaireRepository.AddAsync(new Commentaire
        {
            Tache = tache,
            Auteur = await userRepository.FindByIdAsync(currentUser.Id) ?? throw new UnauthorizedException(),
            Contenu = contenu.Trim(),
            Parent = parent
        });

        await notificationService.NotifyNewCommentAsync(tache, commentaire);

        return commentaire.ToDto();
    }

    private async Task<Tache> GetTacheAsync(long id) =>
        await tacheRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Tâche", id);

    private async Task<Commentaire> GetCommentaireAsync(long id) =>
        await commentaireRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Commentaire", id);
}
