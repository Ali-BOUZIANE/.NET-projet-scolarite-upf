using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace scolariteupf2.Models
{
    public class Inscription
    {
        [Key]
        public int InscriptionId { get; set; }

        public int EtudiantId { get; set; }
        public int UEId { get; set; }

        [Required]
        public string Annee { get; set; }

        [Required]
        public string Semestre { get; set; }

        public float? Note { get; set; }

        [ForeignKey("EtudiantId")]
        public virtual Etudiant Etudiant { get; set; }

        [ForeignKey("UEId")]
        public virtual UE UE { get; set; }
    }
}
