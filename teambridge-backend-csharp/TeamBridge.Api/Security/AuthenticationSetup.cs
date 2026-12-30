using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Middleware;

namespace TeamBridge.Api.Security;

public static class AuthenticationSetup
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();

        if (Encoding.UTF8.GetByteCount(options.Secret) < 32)
        {
            throw new InvalidOperationException("Jwt:Secret doit contenir au moins 32 caractères.");
        }

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.AddSingleton<IJwtService, JwtService>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(jwt =>
        {
            jwt.MapInboundClaims = false;
            jwt.TokenValidationParameters = options.ToValidationParameters();
            jwt.Events = new JwtBearerEvents
            {
                OnTokenValidated = LoadUserAsync,
                OnChallenge = context =>
                {
                    context.HandleResponse();
                    return ErrorResponse.Create(context.HttpContext, HttpStatusCode.Unauthorized, "Unauthorized",
                        "Vous devez être authentifié pour accéder à cette ressource").WriteAsync(context.HttpContext);
                },
                OnForbidden = context => ErrorResponse.Create(context.HttpContext, HttpStatusCode.Forbidden, "Forbidden",
                    "Vous n'avez pas les droits nécessaires pour effectuer cette action").WriteAsync(context.HttpContext)
            };
        });

        return services;
    }

    private static async Task LoadUserAsync(TokenValidatedContext context)
    {
        var principal = context.Principal!;

        if (principal.FindFirst(JwtClaims.Type)?.Value != JwtClaims.AccessToken
            || !long.TryParse(principal.FindFirst(JwtClaims.UserId)?.Value, CultureInfo.InvariantCulture, out var userId))
        {
            context.Fail("Token invalide");
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var user = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.Actif)
            .Select(u => new { u.Email, u.Role })
            .FirstOrDefaultAsync();

        if (user is null)
        {
            context.Fail("Compte introuvable ou désactivé");
            return;
        }

        var identity = new ClaimsIdentity(
        [
            new Claim(JwtClaims.UserId, userId.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtClaims.Email, user.Email),
            new Claim(JwtClaims.Role, user.Role.ToString())
        ], JwtBearerDefaults.AuthenticationScheme, JwtClaims.Email, JwtClaims.Role);

        context.Principal = new ClaimsPrincipal(identity);
    }
}
