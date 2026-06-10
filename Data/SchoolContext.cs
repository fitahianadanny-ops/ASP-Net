using GestionEmploiTemps.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Data;

public class SchoolContext : DbContext
{
    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    public DbSet<Salle> Salles => Set<Salle>();
    public DbSet<Classe> Classes => Set<Classe>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<Prof> Profs => Set<Prof>();
    public DbSet<Seance> Seances => Set<Seance>();
    public DbSet<ClasseMatiere> ClasseMatieres => Set<ClasseMatiere>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Salle>(entity =>
        {
            entity.Property(s => s.NumSalle).HasMaxLength(3);
            entity.Property(s => s.Batiment).HasMaxLength(1);
        });

        modelBuilder.Entity<Matiere>(entity =>
        {
            entity.Property(m => m.CodeMatiere).HasMaxLength(6);
            entity.Property(m => m.DureeHeuresSemaine).HasPrecision(5, 2);
        });

        modelBuilder.Entity<ClasseMatiere>(entity =>
        {
            entity.HasKey(cm => new { cm.ClasseId, cm.CodeMatiere });

            entity.HasOne(cm => cm.Classe)
                .WithMany()
                .HasForeignKey(cm => cm.ClasseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cm => cm.Matiere)
                .WithMany()
                .HasForeignKey(cm => cm.CodeMatiere)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Seance>(entity =>
        {
            entity.HasOne(s => s.Classe)
                .WithMany()
                .HasForeignKey(s => s.ClasseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(s => s.Matiere)
                .WithMany()
                .HasForeignKey(s => s.CodeMatiere)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Prof)
                .WithMany()
                .HasForeignKey(s => s.ProfId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Salle)
                .WithMany()
                .HasForeignKey(s => s.NumSalle)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(s => s.NumSalle).HasMaxLength(3);
            entity.Property(s => s.CodeMatiere).HasMaxLength(6);
            entity.Property(s => s.TypeSeance).HasConversion<int>();
            entity.Property(s => s.DescriptionConference).HasMaxLength(500);
            entity.Property(s => s.NomAssociation).HasMaxLength(200);

            entity.HasIndex(s => new { s.Jour, s.HeureDebut, s.ClasseId });
            entity.HasIndex(s => new { s.Jour, s.HeureDebut, s.ProfId });
            entity.HasIndex(s => new { s.Jour, s.HeureDebut, s.NumSalle });
        });
    }
}
