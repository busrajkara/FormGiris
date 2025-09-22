using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGiris.Model
{
    internal class Uye
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Ad { get; set; }

        [Required, MaxLength(50)]
        public string Soyad { get; set; }

        [Required, StringLength(11)]
        public string Tc { get; set; }

        [Required, MaxLength(20)]
        public string Telefon { get; set; }

        [Required, MaxLength(50)]
        public string Sifre { get; set; }

        public virtual ICollection<Odunc> OduncAlimlari { get; set; }
    }
}
