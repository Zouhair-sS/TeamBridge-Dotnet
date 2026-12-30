namespace TeamBridge.Api.Exceptions;

public class InvalidCredentialsException(string message = "Email ou mot de passe incorrect")
    : Exception(message);
