using System.ComponentModel.DataAnnotations;

namespace scolariteupf2.Models
{
    public class Utilisateur
    {
        [Key]
        public int UtilisateurId { get; set; }

        [Required]
        public string NomUtilisateur { get; set; }

        [Required]
        public string MotDePasse { get; set; }

        [Required]
        public string Role { get; set; } // "Admin", "Enseignant", etc.
    }
}
