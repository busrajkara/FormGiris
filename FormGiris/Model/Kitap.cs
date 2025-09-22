using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGiris.Model
{
    internal class Kitap
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ad { get; set; }

        [Required, MaxLength(100)]
        public string Yazar { get; set; }

        [Required, MaxLength(50)]
        public string Koken { get; set; }

        // Tür (ilişki)
        public int TurId { get; set; }
        [ForeignKey("TurId")]
        public virtual Tur Tur { get; set; }

    }
}
