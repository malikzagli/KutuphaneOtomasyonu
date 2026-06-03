using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KutuphaneOtomasyonu.Models
{
    public class Kitap
    {
        public Kitap()
        {
            Emanetler = new HashSet<Emanet>();
        }

        [Key]
        public int KitapId { get; set; }

        public string KitapAdi { get; set; }

        public string Yazar { get; set; }

        public int SayfaSayisi { get; set; }

        public virtual ICollection<Emanet> Emanetler { get; set; }
    }
}