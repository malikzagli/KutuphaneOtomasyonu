using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneOtomasyonu.Models
{
    public class Emanet
    {
        [Key]
        public int EmanetId { get; set; }

        public DateTime AlisTarihi { get; set; }

        public DateTime? IadeTarihi { get; set; }

        // Foreign Key -> Uye
        public int UyeId { get; set; }

        [ForeignKey("UyeId")]
        public virtual Uye Uye { get; set; }

        // Foreign Key -> Kitap
        public int KitapId { get; set; }

        [ForeignKey("KitapId")]
        public virtual Kitap Kitap { get; set; }
    }
}