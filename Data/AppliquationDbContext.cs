using Microsoft.EntityFrameworkCore;
using ExamCsharp.Entities;

namespace ExamCsharp.Data {
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<AnneeScolaire> AnneeScolaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder mb) {
            
            
            mb.Entity<AnneeScolaire>().HasData(new AnneeScolaire { 
                Id = 1, 
                Code = "2025", 
                Libelle = "2025-2026", 
                Statut = StatutAnnee.EN_COURS 
            });

            
            mb.Entity<Classe>().HasData(
                new Classe { Id = 1, Code = "L3IAGE", Libelle = "Licence 3 IAGE" },
                new Classe { Id = 2, Code = "M1GL", Libelle = "Master 1 GL" },
                new Classe { Id = 3, Code = "ETSE", Libelle = "Expertise Technique et Systèmes Embarqués" },
                new Classe { Id = 4, Code = "IA", Libelle = "Intelligence Artificielle" },
                new Classe { Id = 5, Code = "CYBER", Libelle = "Cybersécurité et Réseaux" }
            );

            
            mb.Entity<Etudiant>().HasData(
                new Etudiant { Id = 1, Matricule = "MAT01", Prenom = "Oumy", Nom = "Ndoye" },
                new Etudiant { Id = 2, Matricule = "MAT02", Prenom = "Kine", Nom = "Diagne" },
                new Etudiant { Id = 3, Matricule = "MAT03", Prenom = "Mata", Nom = "Diagne" },
                new Etudiant { Id = 4, Matricule = "MAT04", Prenom = "Ibrahima", Nom = "Sow" },
                new Etudiant { Id = 5, Matricule = "MAT05", Prenom = "Aissatou", Nom = "Diallo" }
            );
        }
    }
}