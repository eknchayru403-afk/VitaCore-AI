using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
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
                using var cmd = connection.CreateCommand();
                cmd.CommandText = "PRAGMA table_info(Besinler)";
                bool varMi = false;
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) if (string.Equals(reader.GetString(1), "Lif100g", StringComparison.OrdinalIgnoreCase)) varMi = true;
                if (!varMi) { cmd.CommandText = "ALTER TABLE Besinler ADD COLUMN Lif100g REAL NULL"; cmd.ExecuteNonQuery(); }
            }
            finally { if (!acik) connection.Close(); }
        }
    }
}
