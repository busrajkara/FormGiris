using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGiris.Model
{
    internal class Odunc
    {
        [Key]
        public int Id { get; set; }

        public int UyeId { get; set; }
        public virtual Uye Uye { get; set; }

        public int KitapId { get; set; }
        public virtual Kitap Kitap { get; set; }

        [Required]
        public DateTime OduncTarihi { get; set; }

    }
}
