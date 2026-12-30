namespace TeamBridge.Api.Exceptions;

public class ForbiddenException(string message = "Vous n'avez pas les droits nécessaires pour accéder à cette ressource")
    : Exception(message);
