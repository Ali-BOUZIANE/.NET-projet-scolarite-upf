using scolariteupf2.Models;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace scolariteupf2.Data
{
    public class ScolariteDbContext : DbContext
    {
        public ScolariteDbContext() : base("name=DefaultConnection")
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Filiere> Filieres { get; set; }
        public DbSet<UE> UEs { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            modelBuilder.Entity<Etudiant>().ToTable("Etudiants");
            modelBuilder.Entity<Filiere>().ToTable("Filieres");
            modelBuilder.Entity<UE>().ToTable("UEs");
            modelBuilder.Entity<Inscription>().ToTable("Inscriptions");
            modelBuilder.Entity<Enseignant>().ToTable("Enseignants");
            modelBuilder.Entity<Utilisateur>().ToTable("Utilisateurs");

            base.OnModelCreating(modelBuilder);
        }
    }
}
