using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Besin> Besinler { get; set; }
        public DbSet<OgunKaydi> OgunKayitlari { get; set; }
        public DbSet<AktiviteVeSuKaydi> AktiviteVeSuKayitlari { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vitacore.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // İlişkilerin yapılandırılması
            modelBuilder.Entity<OgunKaydi>()
                .HasOne(o => o.Kullanici)
                .WithMany(k => k.OgunKayitlari)
                .HasForeignKey(o => o.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OgunKaydi>()
                .HasOne(o => o.Besin)
                .WithMany(b => b.OgunKayitlari)
                .HasForeignKey(o => o.BesinId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AktiviteVeSuKaydi>()
                .HasOne(a => a.Kullanici)
                .WithMany(k => k.AktiviteKayitlari)
                .HasForeignKey(a => a.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);

            // Başlangıç Verileri (Seed Data) - Varsayılan Kullanıcı
            modelBuilder.Entity<Kullanici>().HasData(new Kullanici
            {
                Id = 1,
                AdSoyad = "Hayrunnisa Ekinci",
                Yas = 20,
                Cinsiyet = "Kadın",
                BoyCm = 165,
                KiloKg = 58,
                Hedef = "Kilo Koruma",
                GunlukKaloriHedefi = 1900,
                GunlukSuHedefiMl = 2500,
                OlusturmaTarihi = new DateTime(2026, 12, 1)
            });

            // Başlangıç Verileri (Seed Data) - Temel Besin Kataloğu (100g değerleri)
            modelBuilder.Entity<Besin>().HasData(
                new Besin { Id = 1, Ad = "Haşlanmış Yumurta", Kategori = "Kahvaltılık", Kalori100g = 155, Protein100g = 13, Karbonhidrat100g = 1.1, Yag100g = 11 },
                new Besin { Id = 2, Ad = "Tam Buğday Ekmeği", Kategori = "Tahıl", Kalori100g = 247, Protein100g = 13, Karbonhidrat100g = 41, Yag100g = 3.4 },
                new Besin { Id = 3, Ad = "Beyaz Peynir (Az Yağlı)", Kategori = "Kahvaltılık", Kalori100g = 190, Protein100g = 17, Karbonhidrat100g = 2.5, Yag100g = 12 },
                new Besin { Id = 4, Ad = "Siyah Zeytin", Kategori = "Kahvaltılık", Kalori100g = 115, Protein100g = 0.8, Karbonhidrat100g = 6, Yag100g = 10.7 },
                new Besin { Id = 5, Ad = "Yulaf Ezmesi", Kategori = "Tahıl", Kalori100g = 389, Protein100g = 16.9, Karbonhidrat100g = 66.3, Yag100g = 6.9 },
                new Besin { Id = 6, Ad = "Izgara Tavuk Göğsü", Kategori = "Ana Yemek", Kalori100g = 165, Protein100g = 31, Karbonhidrat100g = 0, Yag100g = 3.6 },
                new Besin { Id = 7, Ad = "Pirinç Pilavı", Kategori = "Ana Yemek", Kalori100g = 130, Protein100g = 2.7, Karbonhidrat100g = 28, Yag100g = 0.3 },
                new Besin { Id = 8, Ad = "Bulgur Pilavı", Kategori = "Ana Yemek", Kalori100g = 83, Protein100g = 3.1, Karbonhidrat100g = 18.6, Yag100g = 0.2 },
                new Besin { Id = 9, Ad = "Mercimek Çorbası", Kategori = "Çorba", Kalori100g = 56, Protein100g = 3.5, Karbonhidrat100g = 9.5, Yag100g = 0.8 },
                new Besin { Id = 10, Ad = "Izgara Somon", Kategori = "Ana Yemek", Kalori100g = 208, Protein100g = 20, Karbonhidrat100g = 0, Yag100g = 13 },
                new Besin { Id = 11, Ad = "Yoğurt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 61, Protein100g = 3.5, Karbonhidrat100g = 4.7, Yag100g = 3.3 },
                new Besin { Id = 12, Ad = "Muz", Kategori = "Meyve", Kalori100g = 89, Protein100g = 1.1, Karbonhidrat100g = 22.8, Yag100g = 0.3 },
                new Besin { Id = 13, Ad = "Elma", Kategori = "Meyve", Kalori100g = 52, Protein100g = 0.3, Karbonhidrat100g = 14, Yag100g = 0.2 },
                new Besin { Id = 14, Ad = "Çiğ Badem", Kategori = "Kuruyemiş", Kalori100g = 579, Protein100g = 21.2, Karbonhidrat100g = 21.6, Yag100g = 49.9 },
                new Besin { Id = 15, Ad = "Mevsim Salata (Zeytinyağlı)", Kategori = "Salata", Kalori100g = 45, Protein100g = 1.2, Karbonhidrat100g = 5.5, Yag100g = 2.1 }
            );
        }
    }
}