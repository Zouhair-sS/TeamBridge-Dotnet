namespace TeamBridge.Api.Exceptions;

public class UnauthorizedException(string message = "Vous devez être authentifié pour accéder à cette ressource")
    : Exception(message);
