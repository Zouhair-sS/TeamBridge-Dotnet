using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace TeamBridge.Api.Middleware;

public static class ValidationErrors
{
    public static IActionResult ToResult(ActionContext context)
    {
        var entries = context.ModelState.Where(e => e.Value is { Errors.Count: > 0 }).ToList();
        var jsonInvalide = entries.Any(e => e.Key.StartsWith('$') || e.Value!.Errors.Any(x => x.Exception is not null));

        var response = jsonInvalide
            ? ErrorResponse.Create(context.HttpContext, HttpStatusCode.BadRequest, "Malformed JSON Request",
                "La requête contient des données invalides. Vérifiez le format JSON.")
            : ErrorResponse.Create(context.HttpContext, HttpStatusCode.BadRequest, "Validation Error",
                entries.SelectMany(e => e.Value!.Errors).Select(e => e.ErrorMessage).FirstOrDefault() ?? "Données invalides");

        return new BadRequestObjectResult(response);
    }
}
