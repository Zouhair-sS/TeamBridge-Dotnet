using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class Evenement
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public TypeEvenement Type { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? Lieu { get; set; }
    public string? Description { get; set; }
    public int? CapaciteMax { get; set; }

    public long? ProjetId { get; set; }
    public Projet? Projet { get; set; }
    public List<User> Participants { get; set; } = [];
}
