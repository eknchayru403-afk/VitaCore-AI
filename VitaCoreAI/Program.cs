using DevExpress.LookAndFeel;
using System;
using System.IO;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Forms;

namespace VitaCoreAI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            UserLookAndFeel.Default.SetSkinStyle("WXI");

            // Yeni kolonlar (Protein/Lif hedefleri) eklendiği için eski db varsa sıfırdan temiz şemayla oluştur
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
                VeritabaniGuncelleyici.LifKolonunuHazirla(db);
            }

            using var sihirbaz = new FormGirisSihirbazi();
            if (sihirbaz.ShowDialog() == DialogResult.OK && sihirbaz.SecilenKullanici != null)
            {
                Application.Run(new Form1(sihirbaz.SecilenKullanici.Id));
            }
        }
    }
}