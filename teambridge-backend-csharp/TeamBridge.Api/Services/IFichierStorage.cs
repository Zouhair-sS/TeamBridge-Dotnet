namespace TeamBridge.Api.Services;

public interface IFichierStorage
{
    Task<string> SaveAsync(IFormFile fichier);
    string GetPath(string nomStockage);
    void Delete(IEnumerable<string> nomsStockage);
}
