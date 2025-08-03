using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace scolariteupf2.Models
{
    public class Filiere
    {
        [Key]
        public int FiliereId { get; set; }

        [Required]
        public string Nom { get; set; }

        public virtual ICollection<Etudiant> Etudiants { get; set; }
        public virtual ICollection<UE> UEs { get; set; }
    }
}
