using scolariteupf2.Data;
using scolariteupf2.INTERFACES;
using scolariteupf2.Models;

namespace scolariteupf2.REPOSITORY
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ScolariteDbContext _context;

        public IRepository<Etudiant> Etudiants { get; private set; }
        public IRepository<Filiere> Filieres { get; private set; }
        public IRepository<UE> UEs { get; private set; }
        public IRepository<Inscription> Inscriptions { get; private set; }
        public IRepository<Enseignant> Enseignants { get; private set; }
        public IRepository<Utilisateur> Utilisateurs { get; private set; }

        public UnitOfWork(ScolariteDbContext context)
        {
            _context = context;
            Etudiants = new GenericRepository<Etudiant>(_context);
            Filieres = new GenericRepository<Filiere>(_context);
            UEs = new GenericRepository<UE>(_context);
            Inscriptions = new GenericRepository<Inscription>(_context);
            Enseignants = new GenericRepository<Enseignant>(_context);
            Utilisateurs = new GenericRepository<Utilisateur>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
