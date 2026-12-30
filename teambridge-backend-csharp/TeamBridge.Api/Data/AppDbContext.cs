using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Projet> Projets => Set<Projet>();
    public DbSet<Tache> Taches => Set<Tache>();
    public DbSet<Equipe> Equipes => Set<Equipe>();
    public DbSet<Evenement> Evenements => Set<Evenement>();
    public DbSet<Competence> Competences => Set<Competence>();
    public DbSet<UserCompetence> UserCompetences => Set<UserCompetence>();
    public DbSet<CompetenceRequise> CompetencesRequises => Set<CompetenceRequise>();
    public DbSet<Commentaire> Commentaires => Set<Commentaire>();
    public DbSet<Fichier> Fichiers => Set<Fichier>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<HistoriqueAction> HistoriqueActions => Set<HistoriqueAction>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        configuration.Properties<Role>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<StatutProjet>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<StatutTache>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<Priorite>().HaveConversion<string>().HaveMaxLength(10);
        configuration.Properties<TypeEvenement>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<TypeNotification>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<NiveauCompetence>().HaveConversion<string>().HaveMaxLength(20);
        configuration.Properties<decimal>().HavePrecision(15, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(100);
            e.Property(u => u.Password).HasMaxLength(255);
            e.Property(u => u.Nom).HasMaxLength(50);
            e.Property(u => u.Prenom).HasMaxLength(50);
            e.Property(u => u.Telephone).HasMaxLength(20);
            e.Property(u => u.Adresse).HasColumnType("text");
            e.Property(u => u.PhotoUrl).HasMaxLength(255);
            e.Property(u => u.Poste).HasMaxLength(100);
            e.Property(u => u.Bio).HasColumnType("text");
            e.Ignore(u => u.NomComplet);
        });

        modelBuilder.Entity<Projet>(e =>
        {
            e.ToTable("projets");
            e.Property(p => p.Nom).HasMaxLength(100);
            e.Property(p => p.Description).HasColumnType("text");
            e.HasOne(p => p.Responsable).WithMany(u => u.ProjetsResponsable)
                .HasForeignKey(p => p.ResponsableId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(p => p.Equipe).WithMany(eq => eq.Projets)
                .HasForeignKey(p => p.EquipeId).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(p => p.Participants).WithMany(u => u.ProjetsParticipant)
                .UsingEntity("projet_participants",
                    r => r.HasOne(typeof(User)).WithMany().HasForeignKey("user_id"),
                    l => l.HasOne(typeof(Projet)).WithMany().HasForeignKey("projet_id"));
        });

        modelBuilder.Entity<Tache>(e =>
        {
            e.ToTable("taches");
            e.Property(t => t.Titre).HasMaxLength(150);
            e.Property(t => t.Description).HasColumnType("text");
            e.HasOne(t => t.Projet).WithMany(p => p.Taches)
                .HasForeignKey(t => t.ProjetId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Assigne).WithMany(u => u.TachesAssignees)
                .HasForeignKey(t => t.AssigneId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Equipe>(e =>
        {
            e.ToTable("equipes");
            e.Property(eq => eq.Nom).HasMaxLength(100);
            e.Property(eq => eq.Description).HasMaxLength(255);
            e.Property(eq => eq.Departement).HasMaxLength(50);
            e.HasOne(eq => eq.Chef).WithMany(u => u.EquipesChef)
                .HasForeignKey(eq => eq.ChefId).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(eq => eq.Membres).WithMany(u => u.Equipes)
                .UsingEntity("equipe_membres",
                    r => r.HasOne(typeof(User)).WithMany().HasForeignKey("user_id"),
                    l => l.HasOne(typeof(Equipe)).WithMany().HasForeignKey("equipe_id"));
        });

        modelBuilder.Entity<Evenement>(e =>
        {
            e.ToTable("evenements");
            e.Property(ev => ev.Nom).HasMaxLength(100);
            e.Property(ev => ev.Lieu).HasMaxLength(200);
            e.Property(ev => ev.Description).HasColumnType("text");
            e.HasOne(ev => ev.Projet).WithMany(p => p.Evenements)
                .HasForeignKey(ev => ev.ProjetId).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(ev => ev.Participants).WithMany(u => u.Evenements)
                .UsingEntity("evenement_participants",
                    r => r.HasOne(typeof(User)).WithMany().HasForeignKey("user_id"),
                    l => l.HasOne(typeof(Evenement)).WithMany().HasForeignKey("evenement_id"));
        });

        modelBuilder.Entity<Competence>(e =>
        {
            e.ToTable("competences");
            e.HasIndex(c => c.Nom).IsUnique();
            e.Property(c => c.Nom).HasMaxLength(50);
            e.Property(c => c.Description).HasMaxLength(255);
            e.Property(c => c.Categorie).HasMaxLength(50);
        });

        modelBuilder.Entity<UserCompetence>(e =>
        {
            e.ToTable("user_competences");
            e.HasIndex(uc => new { uc.UserId, uc.CompetenceId }).IsUnique();
            e.Property(uc => uc.Commentaire).HasColumnType("text");
            e.HasOne(uc => uc.User).WithMany(u => u.UserCompetences)
                .HasForeignKey(uc => uc.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(uc => uc.Competence).WithMany(c => c.UserCompetences)
                .HasForeignKey(uc => uc.CompetenceId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CompetenceRequise>(e =>
        {
            e.ToTable("competences_requises");
            e.HasOne(cr => cr.Tache).WithMany(t => t.CompetencesRequises)
                .HasForeignKey(cr => cr.TacheId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(cr => cr.Competence).WithMany()
                .HasForeignKey(cr => cr.CompetenceId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Commentaire>(e =>
        {
            e.ToTable("commentaires");
            e.Property(c => c.Contenu).HasColumnType("text");
            e.HasOne(c => c.Tache).WithMany(t => t.Commentaires)
                .HasForeignKey(c => c.TacheId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Auteur).WithMany(u => u.Commentaires)
                .HasForeignKey(c => c.AuteurId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Parent).WithMany(c => c.Reponses)
                .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Fichier>(e =>
        {
            e.ToTable("fichiers");
            e.Property(f => f.NomOriginal).HasMaxLength(255);
            e.Property(f => f.NomStockage).HasMaxLength(255);
            e.Property(f => f.Chemin).HasMaxLength(500);
            e.Property(f => f.TypeMime).HasMaxLength(100);
            e.HasOne(f => f.UploadPar).WithMany()
                .HasForeignKey(f => f.UploadParId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(f => f.Projet).WithMany(p => p.Fichiers)
                .HasForeignKey(f => f.ProjetId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(f => f.Tache).WithMany(t => t.Fichiers)
                .HasForeignKey(f => f.TacheId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.Property(n => n.Titre).HasMaxLength(100);
            e.Property(n => n.Message).HasColumnType("text");
            e.Property(n => n.Lien).HasMaxLength(255);
            e.HasOne(n => n.User).WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HistoriqueAction>(e =>
        {
            e.ToTable("historique_actions");
            e.Property(h => h.Action).HasMaxLength(50);
            e.Property(h => h.Entite).HasMaxLength(50);
            e.Property(h => h.AnciennesValeurs).HasColumnType("text");
            e.Property(h => h.NouvellesValeurs).HasColumnType("text");
            e.Property(h => h.IpAdresse).HasMaxLength(100);
            e.HasIndex(h => h.DateAction);
            e.HasOne(h => h.Utilisateur).WithMany()
                .HasForeignKey(h => h.UtilisateurId).OnDelete(DeleteBehavior.SetNull);
        });

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }

        modelBuilder.Entity<User>().Property(u => u.Actif).HasColumnName("is_active");
    }

    private static string ToSnakeCase(string name) =>
        Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
}
