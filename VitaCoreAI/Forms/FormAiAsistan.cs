using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Services;

namespace VitaCoreAI.Forms
{
    public partial class FormAiAsistan : XtraForm
    {
        private readonly IYapayZekaServisi _aiServisi = new GeminiYapayZekaServisi();
        private readonly BeslenmeAnalizServisi _analizServisi = new BeslenmeAnalizServisi();
        private MemoEdit memoSonuc = new();
        private TextEdit txtMalzemeler = new();
        private SimpleButton btnAnaliz = new();
        private SimpleButton btnTarif = new();
        private readonly DateTime _seciliTarih;

        private readonly int _kullaniciId;

        public FormAiAsistan(DateTime seciliTarih, int kullaniciId)
        {
            _kullaniciId = kullaniciId;
            _seciliTarih = seciliTarih;
            Text = "VitaCore AI - Akıllı Diyetisyen ve Tarif Asistanı (Gemini)";
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterParent;

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 135, Padding = new Padding(15) };
            Controls.Add(ustPanel);

            btnAnaliz.Text = "Bugünkü Beslenme Durumumu Analiz Et (AI Diyetisyen)";
            btnAnaliz.Location = new Point(15, 15);
            btnAnaliz.Size = new Size(710, 38);
            btnAnaliz.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAnaliz.Click += BtnAnaliz_Click;
            ustPanel.Controls.Add(btnAnaliz);

            ustPanel.Controls.Add(new LabelControl
            {
                Text = "Elimdeki Malzemeler (Virgülle yazın):",
                Location = new Point(15, 65),
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }
            });

            txtMalzemeler.Location = new Point(15, 88);
            txtMalzemeler.Size = new Size(490, 28);
            txtMalzemeler.Properties.NullValuePrompt = "Örn: tavuk göğsü, kabak, yoğurt, zeytinyağı...";
            ustPanel.Controls.Add(txtMalzemeler);

            btnTarif.Text = "Kalan Kaloriye Göre Tarif Öner";
            btnTarif.Location = new Point(515, 86);
            btnTarif.Size = new Size(210, 30);
            btnTarif.Click += BtnTarif_Click;
            ustPanel.Controls.Add(btnTarif);

            memoSonuc.Dock = DockStyle.Fill;
            memoSonuc.Properties.ReadOnly = true;
            memoSonuc.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
            memoSonuc.Text = "Merhaba! Yukarıdaki butonları kullanarak günlük beslenme analizini alabilir veya elindeki malzemelere göre fit tarif oluşturabilirsin.";
            Controls.Add(memoSonuc);
            memoSonuc.BringToFront();
        }

        private async void BtnAnaliz_Click(object? sender, EventArgs e)
        {
            try
            {
                btnAnaliz.Enabled = false;
                memoSonuc.Text = "Gemini AI günlük beslenme verilerini ve hedeflerini analiz ediyor, lütfen bekleyin...";

                using var db = new AppDbContext();
                var kullanici = db.Kullanicilar.Find(_kullaniciId) ?? throw new InvalidOperationException("Profil bulunamadı.");
                var ogunler = _analizServisi.TariheGoreOgunleriGetir(db, kullanici.Id, _seciliTarih);
                double toplamSu = db.AktiviteVeSuKayitlari
                    .Where(a => a.KullaniciId == kullanici.Id && a.Tarih.Date == _seciliTarih.Date)
                    .Sum(a => a.IcilenSuMl);

                string yanit = await _aiServisi.GunlukDiyetisyenAnaliziYapAsync(kullanici, ogunler, toplamSu);
                memoSonuc.Text = yanit;
            }
            catch (Exception ex)
            {
                memoSonuc.Text = $"Hata oluştu:\n{ex.Message}";
            }
            finally
            {
                btnAnaliz.Enabled = true;
            }
        }

        private async void BtnTarif_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMalzemeler.Text))
            {
                XtraMessageBox.Show("Lütfen elinizdeki malzemeleri yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnTarif.Enabled = false;
                memoSonuc.Text = "Gemini AI kalan kalori hakkına uygun sağlıklı tarif hazırlıyor...";

                using var db = new AppDbContext();
                var kullanici = db.Kullanicilar.Find(_kullaniciId) ?? throw new InvalidOperationException("Profil bulunamadı.");
                var ogunler = _analizServisi.TariheGoreOgunleriGetir(db, kullanici.Id, _seciliTarih);
                double alinan = ogunler.Sum(o => o.ToplamKalori);
                double kalan = Math.Max(200, kullanici.GunlukKaloriHedefi - alinan);

                string tarif = await _aiServisi.MalzemelerleTarifOnerAsync(txtMalzemeler.Text.Trim(), kalan);
                memoSonuc.Text = tarif;
            }
            catch (Exception ex)
            {
                memoSonuc.Text = $"Hata oluştu:\n{ex.Message}";
            }
            finally
            {
                btnTarif.Enabled = true;
            }
        }
    }
}