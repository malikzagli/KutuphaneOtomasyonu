using System.Data.Entity;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Data
{
    public class KutuphaneContext : DbContext
    {
        public KutuphaneContext() : base("name=KutuphaneDB")
        {
        }

        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<Emanet> Emanetler { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Emanet>()
                .HasRequired(e => e.Uye)
                .WithMany(u => u.Emanetler)
                .HasForeignKey(e => e.UyeId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Emanet>()
                .HasRequired(e => e.Kitap)
                .WithMany(k => k.Emanetler)
                .HasForeignKey(e => e.KitapId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}