using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace scolariteupf2.Models
{
    public class UE
    {
        [Key]
        public int UEId { get; set; }

        [Required]
        public string Nom { get; set; }

        public int Credits { get; set; }

        public int FiliereId { get; set; }

        [ForeignKey("FiliereId")]
        public virtual Filiere Filiere { get; set; }

        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
}
