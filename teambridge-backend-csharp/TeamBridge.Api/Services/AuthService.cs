using TeamBridge.Api.DTOs.Auth;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class AuthService(
    IUserRepository userRepository,
    IJwtService jwtService) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await userRepository.FindByEmailAsync(request.Email!.Trim());

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password!, user.Password))
        {
            throw new InvalidCredentialsException();
        }

        if (!user.Actif)
        {
            throw new InvalidCredentialsException("Compte désactivé. Contactez un administrateur.");
        }

        user.DerniereConnexion = DateTime.Now;
        await userRepository.UpdateAsync(user);

        return CreateResponse(user);
    }

    public async Task<LoginResponse> RefreshTokenAsync(string? refreshToken)
    {
        var userId = await jwtService.ValidateRefreshTokenAsync(refreshToken)
            ?? throw new InvalidCredentialsException("Refresh token invalide ou expiré");

        var user = await userRepository.FindByIdAsync(userId);

        if (user is not { Actif: true })
        {
            throw new InvalidCredentialsException("Compte introuvable ou désactivé");
        }

        return CreateResponse(user);
    }

    private LoginResponse CreateResponse(User user) => new()
    {
        Token = jwtService.GenerateToken(user.Email, user.Id, user.Role.ToString()),
        RefreshToken = jwtService.GenerateRefreshToken(user.Email, user.Id),
        UserId = user.Id,
        Email = user.Email,
        Nom = user.Nom,
        Prenom = user.Prenom,
        Role = user.Role,
        PhotoUrl = user.PhotoUrl
    };
}
