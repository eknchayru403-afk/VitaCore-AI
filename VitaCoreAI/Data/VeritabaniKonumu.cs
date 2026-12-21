using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace VitaCoreAI.Data
{
    public static class VeritabaniKonumu
    {
        public static string DosyaYolu => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VitaCoreAI", "vitacore.db");

        public static void Hazirla()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            string eski = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vitacore.db");
            if (!File.Exists(DosyaYolu) && File.Exists(eski))
                EskiVeritabaniAktar(eski);
        }

        // SQLite backup API includes committed WAL data; never overwrite an existing database.
        public static void EskiVeritabaniAktar(string kaynak)
        {
            if (File.Exists(DosyaYolu)) throw new IOException("Hedef veritabanı zaten mevcut.");
            string gecici = DosyaYolu + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var src = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = kaynak, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString()))
                using (var dst = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = gecici, Pooling = false }.ToString()))
                {
                    src.Open(); dst.Open(); src.BackupDatabase(dst);
                }
                File.Move(gecici, DosyaYolu);
            }
            finally { if (File.Exists(gecici)) File.Delete(gecici); }
        }
    }
}
