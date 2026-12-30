namespace TeamBridge.Api.Exceptions;

public class EmailAlreadyExistsException(string email)
    : Exception($"L'email '{email}' est déjà utilisé");
