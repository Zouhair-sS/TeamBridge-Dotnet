namespace TeamBridge.Api.Entities;

public class Equipe
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Departement { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.Now;

    public long? ChefId { get; set; }
    public User? Chef { get; set; }
    public List<User> Membres { get; set; } = [];
    public List<Projet> Projets { get; set; } = [];
}
