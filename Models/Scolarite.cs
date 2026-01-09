using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace examen.Models
{
    public enum EtatAnnee { EnCours, Cloturer }

    public class Etudiant {
        [Key] public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
    }

    public class AnneeScolaire {
        [Key] public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public EtatAnnee Etat { get; set; }
    }

    public class Classe {
        [Key] public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
    }

    public class Inscription {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal Montant { get; set; }
        public string EtudiantMatricule { get; set; } = string.Empty;
        public virtual Etudiant Etudiant { get; set; } = null!;
        public string ClasseCode { get; set; } = string.Empty;
        public virtual Classe Classe { get; set; } = null!;
        public string AnneeScolaireCode { get; set; } = string.Empty;
        public virtual AnneeScolaire AnneeScolaire { get; set; } = null!;
    }

    public class ScolariteContext : DbContext {
        public ScolariteContext(DbContextOptions<ScolariteContext> options) : base(options) { }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
    }
}