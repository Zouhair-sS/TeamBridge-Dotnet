namespace TeamBridge.Api.Services;

public class FichierStorage(IConfiguration configuration, IWebHostEnvironment environment, ILogger<FichierStorage> logger) : IFichierStorage
{
    private readonly string _dossier = Path.Combine(environment.ContentRootPath, configuration["Upload:Directory"] ?? "uploads");

    public async Task<string> SaveAsync(IFormFile fichier)
    {
        Directory.CreateDirectory(_dossier);
        var nomStockage = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}";
        await using var flux = File.Create(GetPath(nomStockage));
        await fichier.CopyToAsync(flux);
        return nomStockage;
    }

    public string GetPath(string nomStockage) => Path.Combine(_dossier, Path.GetFileName(nomStockage));

    public void Delete(IEnumerable<string> nomsStockage)
    {
        foreach (var nom in nomsStockage)
        {
            try
            {
                File.Delete(GetPath(nom));
            }
            catch (IOException ex)
            {
                logger.LogWarning(ex, "Suppression impossible du fichier {Nom}", nom);
            }
        }
    }
}
