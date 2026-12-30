namespace TeamBridge.Api.Entities.Enums;

public enum NiveauCompetence
{
    DEBUTANT = 1,
    INTERMEDIAIRE = 2,
    CONFIRME = 3,
    EXPERT = 4
}

public static class NiveauCompetenceExtensions
{
    public static List<NiveauCompetence> AuMoins(this NiveauCompetence minimum) =>
        Enum.GetValues<NiveauCompetence>().Where(n => n >= minimum).ToList();

    public static string Libelle(this NiveauCompetence niveau) => niveau switch
    {
        NiveauCompetence.DEBUTANT => "Débutant",
        NiveauCompetence.INTERMEDIAIRE => "Intermédiaire",
        NiveauCompetence.CONFIRME => "Confirmé",
        NiveauCompetence.EXPERT => "Expert",
        _ => niveau.ToString()
    };
}
