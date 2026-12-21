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
                foreach (var (tablo, kolon, tur) in new[] { ("Besinler", "Lif100g", "REAL"), ("Kullanicilar", "GunlukHareket", "INTEGER"), ("Kullanicilar", "EgzersizSikligi", "INTEGER") })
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
            foreach (var b in db.Besinler.Where(b => b.Lif100g == null).ToList())
                b.Lif100g = LifReferansi.Bul(b.Ad);
            db.SaveChanges();
        }
    }
}
