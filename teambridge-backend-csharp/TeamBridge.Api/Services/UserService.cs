using System.Text.Json;
using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class UserService(
    IUserRepository userRepository,
    ICompetenceRepository competenceRepository,
    IUserCompetenceRepository userCompetenceRepository,
    IProjetRepository projetRepository,
    IEquipeRepository equipeRepository,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : IUserService
{
    public async Task<List<UserDTO>> FindAllAsync() => ToDtos(await userRepository.FindAllAsync());

    public async Task<PageDTO<UserDTO>> FindPageAsync(int page, int size)
    {
        page = Math.Max(page, 0);
        size = Math.Clamp(size, 1, 100);
        var total = await userRepository.CountAsync();

        return new PageDTO<UserDTO>
        {
            Content = ToDtos(await userRepository.FindPageAsync(page, size)),
            Number = page,
            Size = size,
            TotalElements = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<UserDTO> FindByIdAsync(long id)
    {
        currentUser.EnsureSelfOrManager(id);
        return (await GetUserAsync(id)).ToDto();
    }

    public async Task<UserDTO> FindByEmailAsync(string email) =>
        (await userRepository.FindByEmailAsync(email)
            ?? throw new ResourceNotFoundException("Utilisateur", "email", email)).ToDto();

    public async Task<List<UserDTO>> FindByRoleAsync(Role role) => ToDtos(await userRepository.FindByRoleAsync(role));

    public async Task<List<UserDTO>> SearchByNomAsync(string nom) => ToDtos(await userRepository.SearchByNomAsync(nom));

    public async Task<UserDTO> CreateUserAsync(UserCreateRequest request)
    {
        var email = request.Email!.Trim();

        if (await userRepository.ExistsByEmailAsync(email))
        {
            throw new EmailAlreadyExistsException(email);
        }

        var user = await userRepository.AddAsync(new User
        {
            Email = email,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password!),
            Nom = request.Nom!.Trim(),
            Prenom = request.Prenom!.Trim(),
            Telephone = Nettoyer(request.Telephone),
            Adresse = Nettoyer(request.Adresse),
            Poste = Nettoyer(request.Poste),
            Bio = Nettoyer(request.Bio),
            Role = currentUser.IsAdmin ? request.Role ?? Role.MEMBRE : Role.MEMBRE
        });

        await historiqueService.LogActionAsync(TypeAction.CREATE, "User", user.Id,
            nouvellesValeurs: $"Création de l'utilisateur: {user.Email}",
            utilisateurId: currentUser.IdOrNull ?? user.Id);

        return user.ToDto();
    }

    public async Task<UserDTO> UpdateUserAsync(long id, UserUpdateRequest request)
    {
        currentUser.EnsureSelfOrAdmin(id);
        var user = await GetUserAsync(id);
        var ancienEtat = CaptureEtat(user);

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var email = request.Email.Trim();

            if (!email.Equals(user.Email, StringComparison.OrdinalIgnoreCase) && await userRepository.ExistsByEmailAsync(email))
            {
                throw new EmailAlreadyExistsException(email);
            }

            user.Email = email;
        }

        if (!string.IsNullOrWhiteSpace(request.Nom)) user.Nom = request.Nom.Trim();
        if (!string.IsNullOrWhiteSpace(request.Prenom)) user.Prenom = request.Prenom.Trim();
        if (request.Telephone is not null) user.Telephone = Nettoyer(request.Telephone);
        if (request.Adresse is not null) user.Adresse = Nettoyer(request.Adresse);
        if (request.Poste is not null) user.Poste = Nettoyer(request.Poste);
        if (request.Bio is not null) user.Bio = Nettoyer(request.Bio);
        if (request.PhotoUrl is not null) user.PhotoUrl = Nettoyer(request.PhotoUrl);
        if (request.Role is { } role && currentUser.IsAdmin) user.Role = role;

        await userRepository.UpdateAsync(user);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "User", id, ancienEtat, CaptureEtat(user));

        return user.ToDto();
    }

    public async Task DeleteUserAsync(long id)
    {
        var user = await GetUserAsync(id);

        if (await userRepository.HasActiveProjetsAsync(id))
        {
            throw new BusinessRuleException(
                "Impossible de supprimer un utilisateur responsable de projets actifs", "USER_HAS_ACTIVE_PROJECTS");
        }

        await userRepository.DeleteAsync(user);

        if (id != currentUser.Id)
        {
            await historiqueService.LogActionAsync(TypeAction.DELETE, "User", id, CaptureEtat(user));
        }
    }

    public async Task<List<UserCompetenceDTO>> GetCompetencesAsync(long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        await GetUserAsync(userId);
        return (await userCompetenceRepository.FindByUserAsync(userId)).Select(uc => uc.ToDto()).ToList();
    }

    public async Task AddCompetenceAsync(long userId, long competenceId, int niveau, int? anneesExperience)
    {
        currentUser.EnsureSelfOrAdmin(userId);
        await GetUserAsync(userId);

        var competence = await competenceRepository.FindByIdAsync(competenceId)
            ?? throw new ResourceNotFoundException("Compétence", competenceId);

        if (!Enum.IsDefined((NiveauCompetence)niveau))
        {
            throw new BusinessRuleException("Le niveau doit être compris entre 1 et 4", "INVALID_LEVEL");
        }

        if (anneesExperience is < 0 or > 60)
        {
            throw new BusinessRuleException("Les années d'expérience doivent être comprises entre 0 et 60", "INVALID_EXPERIENCE");
        }

        if (await userCompetenceRepository.FindByUserAndCompetenceAsync(userId, competenceId) is not null)
        {
            throw new BusinessRuleException("L'utilisateur possède déjà cette compétence", "DUPLICATE_COMPETENCE");
        }

        await userCompetenceRepository.AddAsync(new UserCompetence
        {
            UserId = userId,
            CompetenceId = competenceId,
            Niveau = (NiveauCompetence)niveau,
            AnneesExperience = anneesExperience
        });

        await historiqueService.LogActionAsync(TypeAction.UPDATE, "UserCompetence", userId,
            nouvellesValeurs: $"Ajout de la compétence: {competence.Nom} (niveau {niveau})");
    }

    public async Task RemoveCompetenceAsync(long userId, long competenceId)
    {
        currentUser.EnsureSelfOrAdmin(userId);

        var userCompetence = await userCompetenceRepository.FindByUserAndCompetenceAsync(userId, competenceId)
            ?? throw new ResourceNotFoundException("L'utilisateur ne possède pas cette compétence");
        var nom = userCompetence.Competence.Nom;

        await userCompetenceRepository.DeleteAsync(userCompetence);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "UserCompetence", userId,
            nouvellesValeurs: $"Suppression de la compétence: {nom}");
    }

    public async Task<List<ProjetDTO>> GetProjetsAsync(long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        return (await projetRepository.FindByUserRelatedAsync(userId)).Select(p => p.ToDto()).ToList();
    }

    public async Task<List<ProjetDTO>> GetProjetsResponsableAsync(long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        return (await projetRepository.FindByResponsableAsync(userId)).Select(p => p.ToDto()).ToList();
    }

    public async Task<List<EquipeDTO>> GetEquipesAsync(long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        return (await equipeRepository.FindByMembreAsync(userId)).Select(e => e.ToDto()).ToList();
    }

    private async Task<User> GetUserAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Utilisateur", id);

    private static List<UserDTO> ToDtos(List<User> users) => users.Select(u => u.ToDto()).ToList();

    private static string? Nettoyer(string? valeur) => string.IsNullOrWhiteSpace(valeur) ? null : valeur.Trim();

    private static string CaptureEtat(User user) =>
        JsonSerializer.Serialize(new { nom = user.Nom, prenom = user.Prenom, email = user.Email, role = user.Role.ToString() });
}
