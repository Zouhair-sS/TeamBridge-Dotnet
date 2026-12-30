using System.Net;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using TeamBridge.Api.Exceptions;

namespace TeamBridge.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            if (context.RequestAborted.IsCancellationRequested)
            {
                return;
            }

            await ToResponse(context, ex).WriteAsync(context);
        }
    }

    private ErrorResponse ToResponse(HttpContext context, Exception exception)
    {
        switch (exception)
        {
            case ResourceNotFoundException:
                return ErrorResponse.Create(context, HttpStatusCode.NotFound, "Not Found", exception.Message);
            case BusinessRuleException rule:
                return ErrorResponse.Create(context, HttpStatusCode.BadRequest, "Business Rule Violation", rule.Message, rule.Code);
            case ForbiddenException:
                return ErrorResponse.Create(context, HttpStatusCode.Forbidden, "Forbidden", exception.Message);
            case EmailAlreadyExistsException:
                return ErrorResponse.Create(context, HttpStatusCode.Conflict, "Conflict", exception.Message);
            case InvalidCredentialsException or UnauthorizedException:
                return ErrorResponse.Create(context, HttpStatusCode.Unauthorized, "Unauthorized", exception.Message);
            case DbUpdateException { InnerException: MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry } }:
                return ErrorResponse.Create(context, HttpStatusCode.Conflict, "Conflict", "Cet élément existe déjà.");
            case BadHttpRequestException bad:
                return ErrorResponse.Create(context, (HttpStatusCode)bad.StatusCode, "Bad Request", "La requête est invalide.");
            default:
                logger.LogError(exception, "Erreur non gérée sur {Path}", context.Request.Path);
                return ErrorResponse.Create(context, HttpStatusCode.InternalServerError, "Internal Server Error",
                    "Une erreur est survenue. Veuillez réessayer plus tard.");
        }
    }
}
