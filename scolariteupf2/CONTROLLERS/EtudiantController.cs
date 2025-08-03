using scolariteupf2.INTERFACES;
using scolariteupf2.Models;
using System.Collections.Generic;

namespace scolariteupf2.CONTROLLERS
{
    public class EtudiantController
    {
        private readonly IUnitOfWork _unitOfWork;

        public EtudiantController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Etudiant> GetEtudiants()
        {
            return _unitOfWork.Etudiants.GetAll();
        }

        public Etudiant GetEtudiant(int id)
        {
            return _unitOfWork.Etudiants.Get(id);
        }

        public void AjouterEtudiant(Etudiant e)
        {
            _unitOfWork.Etudiants.Add(e);
            _unitOfWork.Complete();
        }

        public void SupprimerEtudiant(int id)
        {
            var etudiant = _unitOfWork.Etudiants.Get(id);
            if (etudiant != null)
            {
                _unitOfWork.Etudiants.Remove(etudiant);
                _unitOfWork.Complete();
            }
        }

        public void ModifierEtudiant(Etudiant e)
        {
            _unitOfWork.Etudiants.Get(e.EtudiantId); // Charger pour valider s’il existe
            _unitOfWork.Complete(); // Les modifications sont déjà faites dans l’objet lié
        }
    }
}
