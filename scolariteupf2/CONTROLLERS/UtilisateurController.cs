using scolariteupf2.INTERFACES;
using scolariteupf2.Models;
using System.Collections.Generic;
using System.Linq;

namespace scolariteupf2.CONTROLLERS
{
    public class UtilisateurController
    {
        private readonly IUnitOfWork _unitOfWork;

        public UtilisateurController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void AjouterUtilisateur(Utilisateur utilisateur)
        {
            _unitOfWork.Utilisateurs.Add(utilisateur);
            _unitOfWork.Complete();
        }

        public IEnumerable<Utilisateur> GetAllUtilisateurs()
        {
            return _unitOfWork.Utilisateurs.GetAll();
        }

        public void ModifierUtilisateur(Utilisateur utilisateur)
        {
            _unitOfWork.Complete(); // les changements sont suivis automatiquement par EF
        }

        public void SupprimerUtilisateur(int id)
        {
            var user = _unitOfWork.Utilisateurs.Get(id);
            if (user != null)
            {
                _unitOfWork.Utilisateurs.Remove(user);
                _unitOfWork.Complete();
            }
        }

        public Utilisateur GetUtilisateur(string nomUtilisateur, string motDePasse)
        {
            return _unitOfWork.Utilisateurs
                .Find(u => u.NomUtilisateur == nomUtilisateur && u.MotDePasse == motDePasse)
                .FirstOrDefault();
        }
    }
}
