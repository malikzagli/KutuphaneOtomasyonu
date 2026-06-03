using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyonu.Models
{
    public class Uye
    {
        [Key]
        public int UyeId { get; set; }

        [StringLength(50)]
        public string Ad { get; set; }

        public string Soyad { get; set; }

        public string Telefon { get; set; }

        // One to Many ilişki
        public virtual ICollection<Emanet> Emanetler { get; set; }
    }
}