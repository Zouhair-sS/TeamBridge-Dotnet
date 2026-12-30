using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class FichierService(
    IFichierRepository fichierRepository,
    IProjetRepository projetRepository,
    ITacheRepository tacheRepository,
    IFichierStorage fichierStorage,
    IUserRepository userRepository,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : IFichierService
{
    private const long TailleMaximale = 10 * 1024 * 1024;

    private static readonly HashSet<string> TypesAutorises = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/gif", "image/webp",
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "text/plain",
        "application/zip",
        "application/x-zip-compressed",
        "application/x-rar-compressed"
    };

    public async Task<List<FichierDTO>> FindByProjetAsync(long projetId)
    {
        await EnsureAccesProjetAsync(projetId);
        return ToDtos(await fichierRepository.FindByProjetAsync(projetId));
    }

    public async Task<List<FichierDTO>> FindByTacheAsync(long tacheId)
    {
        await EnsureAccesTacheAsync(tacheId);
        return ToDtos(await fichierRepository.FindByTacheAsync(tacheId));
    }

    public async Task<List<FichierDTO>> FindByUploaderAsync(long userId)
    {
        currentUser.EnsureSelfOrAdmin(userId);
        return ToDtos(await fichierRepository.FindByUploaderAsync(userId));
    }

    public async Task<FichierDTO> UploadAsync(FichierUploadRequest request)
    {
        var contenu = request.File!;

        if (contenu.Length == 0)
        {
            throw new BusinessRuleException("Le fichier est vide", "EMPTY_FILE");
        }

        if (contenu.Length > TailleMaximale)
        {
            throw new BusinessRuleException(
                $"Le fichier dépasse la taille maximale de 10 MB. Taille actuelle: {DtoMapper.TailleLisible(contenu.Length)}",
                "FILE_TOO_LARGE");
        }

        if (!TypesAutorises.Contains(contenu.ContentType ?? string.Empty))
        {
            throw new BusinessRuleException("Type de fichier non autorisé", "INVALID_FILE_TYPE");
        }

        var nomOriginal = Path.GetFileName(contenu.FileName);

        if (nomOriginal.Length is 0 or > 255)
        {
            throw new BusinessRuleException("Le nom du fichier est invalide", "INVALID_FILE_NAME");
        }

        var projet = request.ProjetId is { } projetId ? await EnsureAccesProjetAsync(projetId) : null;
        var tache = request.TacheId is { } tacheId ? await EnsureAccesTacheAsync(tacheId) : null;
        var nomStockage = await fichierStorage.SaveAsync(contenu);

        try
        {
            var fichier = await fichierRepository.AddAsync(new Fichier
            {
                NomOriginal = nomOriginal,
                NomStockage = nomStockage,
                Chemin = fichierStorage.GetPath(nomStockage),
                TypeMime = contenu.ContentType!,
                Taille = contenu.Length,
                UploadPar = await userRepository.FindByIdAsync(currentUser.Id),
                Projet = projet,
                Tache = tache
            });

            await historiqueService.LogActionAsync(TypeAction.CREATE, "Fichier", fichier.Id,
                nouvellesValeurs: $"Upload du fichier: {nomOriginal} ({DtoMapper.TailleLisible(contenu.Length)})");

            return fichier.ToDto();
        }
        catch
        {
            fichierStorage.Delete([nomStockage]);
            throw;
        }
    }

    public async Task<(string Chemin, string TypeMime, string Nom)> GetDownloadAsync(long id)
    {
        var fichier = await GetFichierAsync(id);

        if (fichier.TacheId is { } tacheId)
        {
            await EnsureAccesTacheAsync(tacheId);
        }
        else if (fichier.ProjetId is { } projetId)
        {
            await EnsureAccesProjetAsync(projetId);
        }
        else if (fichier.UploadParId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new ForbiddenException("Vous n'avez pas accès à ce fichier");
        }

        var chemin = fichierStorage.GetPath(fichier.NomStockage);

        if (!File.Exists(chemin))
        {
            throw new ResourceNotFoundException("Le fichier physique n'existe plus sur le serveur");
        }

        return (chemin, fichier.TypeMime, fichier.NomOriginal);
    }

    public async Task DeleteFichierAsync(long id)
    {
        var fichier = await GetFichierAsync(id);

        if (fichier.UploadParId != currentUser.Id && !currentUser.IsAdmin)
        {
            throw new ForbiddenException("Vous n'avez pas le droit de supprimer ce fichier");
        }

        await fichierRepository.DeleteAsync(fichier);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Fichier", id,
            $"Suppression du fichier: {fichier.NomOriginal}");
        fichierStorage.Delete([fichier.NomStockage]);
    }

    private async Task<Projet> EnsureAccesProjetAsync(long projetId)
    {
        var projet = await projetRepository.FindByIdAsync(projetId)
            ?? throw new ResourceNotFoundException("Projet", projetId);

        if (!currentUser.IsAdmin && !projet.EstMembre(currentUser.Id))
        {
            throw new ForbiddenException("Vous n'avez pas accès aux fichiers de ce projet");
        }

        return projet;
    }

    private async Task<Tache> EnsureAccesTacheAsync(long tacheId)
    {
        var tache = await tacheRepository.FindByIdAsync(tacheId)
            ?? throw new ResourceNotFoundException("Tâche", tacheId);

        await EnsureAccesProjetAsync(tache.ProjetId);
        return tache;
    }

    private async Task<Fichier> GetFichierAsync(long id) =>
        await fichierRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Fichier", id);

    private static List<FichierDTO> ToDtos(List<Fichier> fichiers) => fichiers.Select(f => f.ToDto()).ToList();
}
