using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using VitaCoreAI.Shared.Services;

namespace VitaCoreAI.Data
{
    public static class VeritabaniGuncelleyici
    {
        public static void LifKolonunuHazirla(AppDbContext db)
        {
            var connection = db.Database.GetDbConnection();
            bool acik = connection.State == ConnectionState.Open;
            if (!acik) connection.Open();
            try
            {
                using var tx = connection.BeginTransaction();
                foreach (var (tablo, kolon, tur) in new[] {
                    ("Besinler", "Lif100g", "REAL"),
                    ("Kullanicilar", "GunlukHareket", "INTEGER"),
                    ("Kullanicilar", "EgzersizSikligi", "INTEGER"),
                    ("OgunKayitlari", "KayitBesinAdi", "TEXT"),
                    ("OgunKayitlari", "KayitKategori", "TEXT"),
                    ("OgunKayitlari", "KayitDegerKaynak", "TEXT"),
                    ("OgunKayitlari", "KayitKalori100g", "REAL"),
                    ("OgunKayitlari", "KayitProtein100g", "REAL"),
                    ("OgunKayitlari", "KayitKarbonhidrat100g", "REAL"),
                    ("OgunKayitlari", "KayitYag100g", "REAL"),
                    ("OgunKayitlari", "KayitLif100g", "REAL"),
                    ("AktiviteVeSuKayitlari", "AdimSayisi", "INTEGER"),
                    ("AktiviteVeSuKayitlari", "AktiviteKodu", "TEXT"),
                    ("AktiviteVeSuKayitlari", "Yogunluk", "TEXT"),
                    ("AktiviteVeSuKayitlari", "Met", "REAL"),
                    ("AktiviteVeSuKayitlari", "TahminiEnerjiKcal", "REAL")
                })
                {
                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = $"PRAGMA table_info({tablo})";
                    bool varMi = false;
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read()) if (string.Equals(reader.GetString(1), kolon, StringComparison.OrdinalIgnoreCase)) varMi = true;
                    if (!varMi) { cmd.CommandText = $"ALTER TABLE {tablo} ADD COLUMN {kolon} {tur} NULL"; cmd.ExecuteNonQuery(); }
                }
                tx.Commit();
            }
            finally { if (!acik) connection.Close(); }

            // Eski katalogda yalnızca eksik, eşleşen lif verileri tamamlanır.
            foreach (var b in db.Besinler.Where(b => b.Lif100g == null).ToList())
                b.Lif100g = LifReferansi.Bul(b.Ad);
            db.SaveChanges();

            // Eski enerji toplamını aynen koru; diğer değerlerin tarihsel olarak
            // doğrulanamadığını işaretle. Tekrarlanan açılışlar kayıtları değiştirmez.
            db.Database.ExecuteSqlRaw("""
                UPDATE OgunKayitlari
                SET KayitBesinAdi = (SELECT Ad FROM Besinler WHERE Id = OgunKayitlari.BesinId),
                    KayitKategori = (SELECT Kategori FROM Besinler WHERE Id = OgunKayitlari.BesinId),
                    KayitDegerKaynak = 'Eski kayıt - geçiş anındaki katalog',
                    KayitKalori100g = CASE WHEN Gramaj > 0 THEN ToplamKalori * 100.0 / Gramaj ELSE NULL END,
                    KayitProtein100g = (SELECT Protein100g FROM Besinler WHERE Id = OgunKayitlari.BesinId),
                    KayitKarbonhidrat100g = (SELECT Karbonhidrat100g FROM Besinler WHERE Id = OgunKayitlari.BesinId),
                    KayitYag100g = (SELECT Yag100g FROM Besinler WHERE Id = OgunKayitlari.BesinId),
                    KayitLif100g = (SELECT Lif100g FROM Besinler WHERE Id = OgunKayitlari.BesinId)
                WHERE KayitDegerKaynak IS NULL
                """);
        }
    }
}
