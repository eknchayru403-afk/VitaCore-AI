using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;
using VitaCoreAI.Services;
using VitaCoreAI.Shared.Services;

namespace VitaCoreAI.Forms
{
    public partial class FormProfil : XtraForm
    {
        private TextEdit txtAdSoyad = new();
        private SpinEdit spnYas = new();
        private ComboBoxEdit cmbCinsiyet = new();
        private SpinEdit spnBoy = new();
        private SpinEdit spnKilo = new();
        private ComboBoxEdit cmbHedef = new();
        private ComboBoxEdit cmbHareket = new();
        private ComboBoxEdit cmbSpor = new();
        private SpinEdit spnSuHedefi = new();
        private LabelControl lblBmiSonuc = new();
        private readonly BeslenmeAnalizServisi _analizServisi = new();

        private readonly int _kullaniciId;

        public FormProfil(int kullaniciId)
        {
            _kullaniciId = kullaniciId;
            Text = "Profil ve Sağlıklı Yaşam Hedefleri";
            Size = new Size(630, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            ArayuzuOlustur();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(20) };
            Controls.Add(panel);

            int y = 20;
            EkleSatir(panel, "Ad Soyad:", txtAdSoyad, ref y);

            spnYas.Properties.MinValue = 18; spnYas.Properties.MaxValue = 100; spnYas.Properties.IsFloatValue = false;
            EkleSatir(panel, "Yaş:", spnYas, ref y);

            cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
            cmbCinsiyet.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            EkleSatir(panel, "Cinsiyet:", cmbCinsiyet, ref y);

            spnBoy.Properties.MinValue = 100; spnBoy.Properties.MaxValue = 250;
            EkleSatir(panel, "Boy (cm):", spnBoy, ref y);

            spnKilo.Properties.MinValue = 30; spnKilo.Properties.MaxValue = 350;
            EkleSatir(panel, "Kilo (kg):", spnKilo, ref y);

            cmbHedef.Properties.Items.AddRange(new[] { "Kilo Verme", "Kilo Koruma", "Kilo Alma" });
            cmbHedef.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            EkleSatir(panel, "Hedef:", cmbHedef, ref y);
            cmbHareket.Properties.Items.AddRange(AktiviteProfili.Gunluk);
            cmbHareket.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbHareket.Properties.NullText = "Seçiniz";
            EkleSatir(panel, "Günlük hareket:", cmbHareket, ref y);
            cmbSpor.Properties.Items.AddRange(AktiviteProfili.Spor);
            cmbSpor.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbSpor.Properties.NullText = "Seçiniz";
            EkleSatir(panel, "Egzersiz sıklığı:", cmbSpor, ref y);

            spnSuHedefi.Properties.MinValue = 500; spnSuHedefi.Properties.MaxValue = 6000; spnSuHedefi.Properties.Increment = 250;
            EkleSatir(panel, "Günlük Su Hedefi (ml):", spnSuHedefi, ref y);

            lblBmiSonuc.Location = new Point(25, y + 5);
            lblBmiSonuc.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBmiSonuc.Appearance.ForeColor = Color.Teal;
            panel.Controls.Add(lblBmiSonuc);

            var btnKaydet = new SimpleButton
            {
                Text = "Hedefi Hesapla ve Kaydet",
                Location = new Point(25, y + 40),
                Size = new Size(390, 40),
                Appearance = { Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.SeaGreen, ForeColor = Color.White }
            };
            btnKaydet.Click += BtnKaydet_Click;
            panel.Controls.Add(btnKaydet);
        }

        private void EkleSatir(Control parent, string etiket, Control kontrol, ref int y)
        {
            var lbl = new LabelControl { Text = etiket, Location = new Point(25, y + 4), Appearance = { Font = new Font("Segoe UI", 9.5f) } };
            kontrol.Location = new Point(195, y);
            kontrol.Size = new Size(355, 26);
            parent.Controls.Add(lbl);
            parent.Controls.Add(kontrol);
            y += 42;
        }

        private void VerileriYukle()
        {
            using var db = new AppDbContext();
            var k = db.Kullanicilar.Find(_kullaniciId);
            if (k == null) return;

            txtAdSoyad.Text = k.AdSoyad;
            spnYas.Value = k.Yas;
            cmbCinsiyet.Text = k.Cinsiyet;
            spnBoy.Value = (decimal)k.BoyCm;
            spnKilo.Value = (decimal)k.KiloKg;
            cmbHedef.Text = k.Hedef;
            cmbHareket.SelectedIndex = k.GunlukHareket ?? -1;
            cmbSpor.SelectedIndex = k.EgzersizSikligi ?? -1;
            spnSuHedefi.Value = (decimal)k.GunlukSuHedefiMl;
            lblBmiSonuc.Text = $"Mevcut BMI: {k.BmiHesapla()} | Tahmini Bakım Enerjisi: {k.GunlukKaloriHedefi} kcal";
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                var k = db.Kullanicilar.Find(_kullaniciId) ?? throw new InvalidOperationException("Profil bulunamadı.");
                k.AdSoyad = txtAdSoyad.Text.Trim();
                k.Yas = (int)spnYas.Value;
                k.Cinsiyet = cmbCinsiyet.Text;
                k.BoyCm = (double)spnBoy.Value;
                k.KiloKg = (double)spnKilo.Value;
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || !AktiviteProfili.Gecerli(cmbHareket.SelectedIndex, cmbSpor.SelectedIndex))
                    throw new ArgumentException("Ad ve hareket/egzersiz bilgilerini eksiksiz giriniz.");
                k.Hedef = cmbHedef.Text;
                k.GunlukHareket = cmbHareket.SelectedIndex;
                k.EgzersizSikligi = cmbSpor.SelectedIndex;
                _analizServisi.TumHedefleriHesaplaVeAta(k);
                k.GunlukSuHedefiMl = (double)spnSuHedefi.Value;

                db.SaveChanges();
                XtraMessageBox.Show($"Profil güncellendi!\nYeni BMI: {k.BmiHesapla()}\nHesaplanan Tahmini Bakım Enerjisi: {k.GunlukKaloriHedefi} kcal",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}