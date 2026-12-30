namespace TeamBridge.Api.Exceptions;

public class ResourceNotFoundException(string message)
    : Exception(message)
{
    public ResourceNotFoundException(string ressource, long id)
        : this($"{ressource} non trouvé(e) avec l'id: {id}")
    {
    }

    public ResourceNotFoundException(string ressource, string champ, string valeur)
        : this($"{ressource} non trouvé(e) avec {champ}: {valeur}")
    {
    }
}
