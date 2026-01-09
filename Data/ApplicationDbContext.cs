using Microsoft.EntityFrameworkCore;
using GestEtudiant.Models;
using GestEtudiant.Models.Enum;

namespace GestEtudiant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Données initiales
            modelBuilder.Entity<Classe>().HasData(
                new Classe { Id = 1, Code = "L1INFO", Libelle = "Licence 1 Informatique" },
                new Classe { Id = 2, Code = "L2INFO", Libelle = "Licence 2 Informatique" },
                new Classe { Id = 3, Code = "M1INFO", Libelle = "Master 1 Informatique" }
            );

            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire { Id = 1, Libelle = "2024-2025", Statut = Statut.Cloturee },
                new AnneeScolaire { Id = 2, Libelle = "2025-2026", Statut = Statut.EnCours }
            );

            modelBuilder.Entity<Etudiant>().HasData(
                new Etudiant { Id = 1, Matricule = "E001", Nom = "Sall", Prenom = "Mame", DateNaissance = new DateTime(2005, 5, 15) },
                new Etudiant { Id = 2, Matricule = "E002", Nom = "Sall", Prenom = "Aly", DateNaissance = new DateTime(2004, 8, 22) }
            );
        }
    }
}