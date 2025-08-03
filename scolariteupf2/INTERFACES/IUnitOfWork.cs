using scolariteupf2.Models;
using System;

namespace scolariteupf2.INTERFACES
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Etudiant> Etudiants { get; }
        IRepository<Filiere> Filieres { get; }
        IRepository<UE> UEs { get; }
        IRepository<Inscription> Inscriptions { get; }
        IRepository<Enseignant> Enseignants { get; }
        IRepository<Utilisateur> Utilisateurs { get; }

        int Complete();
    }
}
