using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGiris.Model
{
    internal class Tur
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ad { get; set; }

        public virtual ICollection<Kitap> Kitaplar { get; set; }
        public Tur()
        {
            Kitaplar = new List<Kitap>();
        }
    }
}
