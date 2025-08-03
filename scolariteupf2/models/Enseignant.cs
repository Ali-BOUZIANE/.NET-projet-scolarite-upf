using System.ComponentModel.DataAnnotations;

namespace scolariteupf2.Models
{
    public class Enseignant
    {
        [Key]
        public int EnseignantId { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
