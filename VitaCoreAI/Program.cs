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

            try
            {
                VeritabaniKonumu.Hazirla();
                using var db = new AppDbContext();
                bool yeniVeritabani = db.Database.EnsureCreated();
                VeritabaniGuncelleyici.LifKolonunuHazirla(db);
                if (yeniVeritabani) Form1.OrnekBesinleriZenginlestir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı açılamadı. Kayıtlarınızı silmeyin.\n" + ex.Message, "VitaCore AI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var sihirbaz = new FormGirisSihirbazi();
            if (sihirbaz.ShowDialog() == DialogResult.OK && sihirbaz.SecilenKullanici != null)
            {
                Application.Run(new Form1(sihirbaz.SecilenKullanici.Id));
            }
        }
    }
}