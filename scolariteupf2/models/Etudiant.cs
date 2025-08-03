using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace scolariteupf2.Models
{
    public class Etudiant
    {
        [Key]
        public int EtudiantId { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        public DateTime DateNaissance { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Telephone { get; set; }

        public int FiliereId { get; set; }

        [ForeignKey("FiliereId")]
        public virtual Filiere Filiere { get; set; }
    }
}
