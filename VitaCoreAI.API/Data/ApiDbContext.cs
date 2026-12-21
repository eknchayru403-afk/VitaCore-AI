using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using VitaCoreAI.Shared.Models;

namespace VitaCoreAI.API.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Besin> Besinler => Set<Besin>();
        public DbSet<OgunKaydi> OgunKayitlari => Set<OgunKaydi>();
        public DbSet<AktiviteVeSuKaydi> AktiviteVeSuKayitlari => Set<AktiviteVeSuKaydi>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OgunKaydi>().HasOne<Kullanici>().WithMany().HasForeignKey(x => x.KullaniciId);
            modelBuilder.Entity<OgunKaydi>().HasOne(x => x.Besin).WithMany().HasForeignKey(x => x.BesinId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<AktiviteVeSuKaydi>().HasOne<Kullanici>().WithMany().HasForeignKey(x => x.KullaniciId);
            modelBuilder.Entity<Besin>().HasData(
                new Besin { Id = 1, Ad = "Haşlanmış Yumurta", Kategori = "Kahvaltılık", Kalori100g = 155, Protein100g = 13, Karbonhidrat100g = 1.1, Yag100g = 11 },
                new Besin { Id = 2, Ad = "Izgara Tavuk Göğsü", Kategori = "Ana Yemek", Kalori100g = 165, Protein100g = 31, Karbonhidrat100g = 0, Yag100g = 3.6 },
                new Besin { Id = 3, Ad = "Yulaf Ezmesi", Kategori = "Tahıl", Kalori100g = 389, Protein100g = 16.9, Karbonhidrat100g = 66.3, Yag100g = 6.9 },
                new Besin { Id = 4, Ad = "Yoğurt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 61, Protein100g = 3.5, Karbonhidrat100g = 4.7, Yag100g = 3.3 },
                new Besin { Id = 5, Ad = "Bulgur Pilavı", Kategori = "Tahıl", Kalori100g = 83, Protein100g = 3.1, Karbonhidrat100g = 18.6, Yag100g = 0.2 }
            );
        }
    }
}