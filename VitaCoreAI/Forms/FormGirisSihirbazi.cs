using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;
using VitaCoreAI.Services;

namespace VitaCoreAI.Forms
{
    public partial class FormGirisSihirbazi : XtraForm
    {
        public Kullanici? SecilenKullanici { get; private set; }

        private NavigationFrame navFrame = new();
        private NavigationPage pageLogo = new();
        private NavigationPage pageSecim = new();
        private NavigationPage pageBilgiler = new();
        private NavigationPage pageHedef = new();

        private System.Windows.Forms.Timer splashTimer = new();
        private int yuklemeYuzdesi = 0;
        private ProgressBarControl progressSplash = new();

        // Kayıtlı Kullanıcı Kontrolleri
        private LookUpEdit lkpKayitliKullanicilar = new();

        // Yeni Kullanıcı Fiziksel Bilgi Kontrolleri
        private TextEdit txtAdSoyad = new();
        private ComboBoxEdit cmbCinsiyet = new();
        private SpinEdit spnYas = new();
        private SpinEdit spnBoy = new();
        private SpinEdit spnKilo = new();

        // Hedef Seçimi ve Canlı Hesaplama Kontrolleri
        private string _secilenHedef = "Kilo Koruma";
        private PanelControl pnlHedefVerme = new();
        private PanelControl pnlHedefKoruma = new();
        private PanelControl pnlHedefAlma = new();
        private LabelControl lblHesapOzet = new();

        private readonly BeslenmeAnalizServisi _analizServisi = new();

        public FormGirisSihirbazi()
        {
            Text = "VitaCore AI - Hoş Geldiniz";
            Size = new Size(880, 580);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;

            ArayuzuOlustur();
            SplashBaslat();
        }

        private void ArayuzuOlustur()
        {
            var btnKapat = new SimpleButton
            {
                Text = "✕",
                Size = new Size(36, 36),
                Location = new Point(Width - 44, 8),
                Appearance = { Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.Gray }
            };
            btnKapat.Click += (s, e) => Application.Exit();
            Controls.Add(btnKapat);
            btnKapat.BringToFront();

            navFrame.Dock = DockStyle.Fill;
            navFrame.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.True;
            navFrame.TransitionType = DevExpress.Utils.Animation.Transitions.SlideFade;
            Controls.Add(navFrame);

            Sayfa1_LogoHazirla();
            Sayfa2_KullaniciSecimiHazirla();
            Sayfa3_FizikselBilgilerHazirla();
            Sayfa4_HedefVeHesaplamaHazirla();

            navFrame.Pages.AddRange(new[] { pageLogo, pageSecim, pageBilgiler, pageHedef });
            navFrame.SelectedPage = pageLogo;
        }

        // 1. SAYFA: DESENLİ RENKLİ LOGO AÇILIŞ EKRANI
        private void Sayfa1_LogoHazirla()
        {
            var pnl = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            pnl.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using var bgBrush = new LinearGradientBrush(pnl.ClientRectangle,
                    Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 138), 45f);
                g.FillRectangle(bgBrush, pnl.ClientRectangle);

                using var penDesen = new Pen(Color.FromArgb(40, 56, 189, 248), 2);
                for (int r = 140; r <= 340; r += 45)
                {
                    g.DrawEllipse(penDesen, (pnl.Width - r) / 2, (pnl.Height - r) / 2 - 45, r, r);
                }

                int cx = pnl.Width / 2;
                int cy = pnl.Height / 2 - 45;
                using var logoBrush = new LinearGradientBrush(new Rectangle(cx - 55, cy - 55, 110, 110),
                    Color.FromArgb(16, 185, 129), Color.FromArgb(56, 189, 248), 135f);
                g.FillEllipse(logoBrush, cx - 55, cy - 55, 110, 110);

                using var beyazKalem = new Pen(Color.White, 5) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                Point[] sembol = {
                    new Point(cx - 26, cy - 12),
                    new Point(cx - 8, cy + 20),
                    new Point(cx + 8, cy - 16),
                    new Point(cx + 22, cy + 6),
                    new Point(cx + 32, cy - 8)
                };
                g.DrawLines(beyazKalem, sembol);
            };

            var lblMarka = new LabelControl
            {
                Text = "VITACORE AI",
                Location = new Point(315, 345),
                Appearance = { Font = new Font("Segoe UI", 26f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent }
            };
            var lblSlogan = new LabelControl
            {
                Text = "Yapay Zeka Destekli Kişisel Sağlık & Beslenme Ekosistemi",
                Location = new Point(235, 395),
                Appearance = { Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(148, 163, 184), BackColor = Color.Transparent }
            };

            progressSplash.Location = new Point(260, 445);
            progressSplash.Size = new Size(360, 14);
            progressSplash.Properties.ShowTitle = false;

            pnl.Controls.AddRange(new Control[] { lblMarka, lblSlogan, progressSplash });
            pageLogo.Controls.Add(pnl);
        }

        private void SplashBaslat()
        {
            splashTimer.Interval = 30;
            splashTimer.Tick += (s, e) =>
            {
                yuklemeYuzdesi += 2;
                progressSplash.Position = yuklemeYuzdesi;
                if (yuklemeYuzdesi >= 100)
                {
                    splashTimer.Stop();
                    KayitliKullanicilariYukle();
                    navFrame.SelectedPage = pageSecim;
                }
            };
            splashTimer.Start();
        }

        // 2. SAYFA: KAYITLI MI YENİ KULLANICI MI?
        private void Sayfa2_KullaniciSecimiHazirla()
        {
            var pnl = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 252), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

            pnl.Controls.Add(new LabelControl
            {
                Text = "VitaCore AI'ya Hoş Geldiniz",
                Location = new Point(275, 55),
                Appearance = { Font = new Font("Segoe UI", 20f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) }
            });
            pnl.Controls.Add(new LabelControl
            {
                Text = "Devam etmek için profil durumunuzu seçiniz",
                Location = new Point(305, 98),
                Appearance = { Font = new Font("Segoe UI", 10.5f), ForeColor = Color.FromArgb(100, 116, 139) }
            });

            var kartKayitli = new PanelControl { Location = new Point(90, 155), Size = new Size(330, 310), BackColor = Color.White };
            kartKayitli.Controls.Add(new LabelControl
            {
                Text = "👤 Kayıtlı Kullanıcıyım",
                Location = new Point(25, 25),
                Appearance = { Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Color.FromArgb(14, 165, 233) }
            });
            kartKayitli.Controls.Add(new LabelControl
            {
                Text = "Mevcut profilinizi seçerek günlük\nbeslenme takibinize devam edin.",
                Location = new Point(25, 62),
                Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = Color.Gray }
            });

            lkpKayitliKullanicilar.Location = new Point(25, 130);
            lkpKayitliKullanicilar.Size = new Size(280, 34);
            lkpKayitliKullanicilar.Properties.DisplayMember = "AdSoyad";
            lkpKayitliKullanicilar.Properties.ValueMember = "Id";
            lkpKayitliKullanicilar.Properties.NullText = "Profil seçiniz...";
            kartKayitli.Controls.Add(lkpKayitliKullanicilar);

            var btnGirisYap = new SimpleButton
            {
                Text = "Seçili Profille Giriş Yap →",
                Location = new Point(25, 225),
                Size = new Size(280, 44),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White }
            };
            btnGirisYap.Appearance.Options.UseBackColor = true;
            btnGirisYap.Appearance.Options.UseForeColor = true;
            btnGirisYap.Click += (s, e) =>
            {
                if (lkpKayitliKullanicilar.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen listeden bir kullanıcı seçin veya yeni profil oluşturun.", "Uyarı");
                    return;
                }
                int id = Convert.ToInt32(lkpKayitliKullanicilar.EditValue);
                using var db = new AppDbContext();
                SecilenKullanici = db.Kullanicilar.Find(id);
                DialogResult = DialogResult.OK;
                Close();
            };
            kartKayitli.Controls.Add(btnGirisYap);

            var kartYeni = new PanelControl { Location = new Point(460, 155), Size = new Size(330, 310), BackColor = Color.White };
            kartYeni.Controls.Add(new LabelControl
            {
                Text = "✨ Yeni Kullanıcıyım",
                Location = new Point(25, 25),
                Appearance = { Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129) }
            });
            kartYeni.Controls.Add(new LabelControl
            {
                Text = "Boy, kilo, yaş ve hedeflerinizi girin;\nyapay zeka günlük kalori, protein,\nkarbonhidrat, yağ, lif ve su ihtiyacınızı\nkişiye özel hesaplasın.",
                Location = new Point(25, 62),
                Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = Color.Gray }
            });

            var btnYeniBasla = new SimpleButton
            {
                Text = "Yeni Profil Oluştur →",
                Location = new Point(25, 225),
                Size = new Size(280, 44),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnYeniBasla.Appearance.Options.UseBackColor = true;
            btnYeniBasla.Appearance.Options.UseForeColor = true;
            btnYeniBasla.Click += (s, e) => navFrame.SelectedPage = pageBilgiler;
            kartYeni.Controls.Add(btnYeniBasla);

            pnl.Controls.AddRange(new Control[] { kartKayitli, kartYeni });
            pageSecim.Controls.Add(pnl);
        }

        private void KayitliKullanicilariYukle()
        {
            using var db = new AppDbContext();
            var liste = db.Kullanicilar.ToList();
            lkpKayitliKullanicilar.Properties.DataSource = liste;
            if (liste.Any()) lkpKayitliKullanicilar.EditValue = liste.First().Id;
        }

        // 3. SAYFA: FİZİKSEL BİLGİLER (BOY, KİLO, YAŞ, CİNSİYET)
        private void Sayfa3_FizikselBilgilerHazirla()
        {
            var pnl = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 252), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

            pnl.Controls.Add(new LabelControl
            {
                Text = "Adım 1 / 2 : Fiziksel Bilgileriniz",
                Location = new Point(240, 45),
                Appearance = { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) }
            });
            pnl.Controls.Add(new LabelControl
            {
                Text = "Metabolizma hızınızı doğru hesaplayabilmemiz için bilgilerinizi girin",
                Location = new Point(235, 85),
                Appearance = { Font = new Font("Segoe UI", 10f), ForeColor = Color.Gray }
            });

            var formKart = new PanelControl { Location = new Point(190, 125), Size = new Size(500, 340), BackColor = Color.White };
            pnl.Controls.Add(formKart);

            int y = 28;
            FormSatiriEkle(formKart, "Adınız Soyadınız:", txtAdSoyad, ref y);
            txtAdSoyad.Properties.NullValuePrompt = "Örn: Ayşe Yılmaz";

            cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
            cmbCinsiyet.SelectedIndex = 0;
            FormSatiriEkle(formKart, "Cinsiyet:", cmbCinsiyet, ref y);

            spnYas.Properties.MinValue = 12; spnYas.Properties.MaxValue = 100; spnYas.Value = 21;
            FormSatiriEkle(formKart, "Yaş:", spnYas, ref y);

            spnBoy.Properties.MinValue = 100; spnBoy.Properties.MaxValue = 230; spnBoy.Value = 168;
            FormSatiriEkle(formKart, "Boy (cm):", spnBoy, ref y);

            spnKilo.Properties.MinValue = 30; spnKilo.Properties.MaxValue = 250; spnKilo.Value = 60;
            FormSatiriEkle(formKart, "Kilo (kg):", spnKilo, ref y);

            var btnGeri = new SimpleButton { Text = "← Geri", Location = new Point(190, 480), Size = new Size(120, 40) };
            btnGeri.Click += (s, e) => navFrame.SelectedPage = pageSecim;
            pnl.Controls.Add(btnGeri);

            var btnIleri = new SimpleButton
            {
                Text = "Hedef Seçimine Geç →",
                Location = new Point(470, 480),
                Size = new Size(220, 40),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White }
            };
            btnIleri.Appearance.Options.UseBackColor = true;
            btnIleri.Appearance.Options.UseForeColor = true;
            btnIleri.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                {
                    XtraMessageBox.Show("Lütfen adınızı ve soyadınızı giriniz.", "Uyarı");
                    return;
                }
                HedefOnizlemeGuncelle();
                navFrame.SelectedPage = pageHedef;
            };
            pnl.Controls.Add(btnIleri);

            pageBilgiler.Controls.Add(pnl);
        }

        private void FormSatiriEkle(Control parent, string etiket, BaseEdit kontrol, ref int y)
        {
            parent.Controls.Add(new LabelControl
            {
                Text = etiket,
                Location = new Point(35, y + 5),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) }
            });
            kontrol.Location = new Point(210, y);
            kontrol.Size = new Size(250, 30);
            kontrol.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            parent.Controls.Add(kontrol);
            y += 54;
        }

        // 4. SAYFA: HEDEF SEÇİMİ & KİŞİYE ÖZEL KALORİ/MAKRO/LİF/SU HESAPLAMA
        private void Sayfa4_HedefVeHesaplamaHazirla()
        {
            var pnl = new PanelControl { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 252), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

            pnl.Controls.Add(new LabelControl
            {
                Text = "Adım 2 / 2 : Sağlık Hedefinizi Seçin",
                Location = new Point(235, 32),
                Appearance = { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) }
            });

            pnlHedefVerme = HedefKartiOlustur("🔥 Kilo Vermek İstiyorum", "Yağ yakımı odaklı dengeli\nkalori açığı ve yüksek protein", "Kilo Verme", 75);
            pnlHedefKoruma = HedefKartiOlustur("⚖️ Kilomu Korumak İstiyorum", "Mevcut formunuzu koruyan\ndengeli makro dağılımı", "Kilo Koruma", 325);
            pnlHedefAlma = HedefKartiOlustur("💪 Kilo / Kas Almak İstiyorum", "Sağlıklı hacim kazanımı için\nkalori fazlası ve yüksek protein", "Kilo Alma", 575);

            pnl.Controls.AddRange(new Control[] { pnlHedefVerme, pnlHedefKoruma, pnlHedefAlma });

            var sonucKart = new PanelControl { Location = new Point(75, 265), Size = new Size(730, 195), BackColor = Color.White };
            sonucKart.Controls.Add(new LabelControl
            {
                Text = "📊 Sizin İçin Kişiselleştirilmiş Günlük Beslenme ve Su İhtiyaçlarınız:",
                Location = new Point(20, 14),
                Appearance = { Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(79, 70, 229) }
            });

            lblHesapOzet.Location = new Point(22, 46);
            lblHesapOzet.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblHesapOzet.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
            sonucKart.Controls.Add(lblHesapOzet);
            pnl.Controls.Add(sonucKart);

            var btnGeri = new SimpleButton { Text = "← Bilgileri Düzenle", Location = new Point(75, 480), Size = new Size(160, 44) };
            btnGeri.Click += (s, e) => navFrame.SelectedPage = pageBilgiler;
            pnl.Controls.Add(btnGeri);

            var btnTamamla = new SimpleButton
            {
                Text = "Profilimi Kaydet ve Uygulamayı Başlat 🚀",
                Location = new Point(465, 480),
                Size = new Size(340, 44),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnTamamla.Appearance.Options.UseBackColor = true;
            btnTamamla.Appearance.Options.UseForeColor = true;
            btnTamamla.Click += BtnTamamla_Click;
            pnl.Controls.Add(btnTamamla);

            pageHedef.Controls.Add(pnl);
        }

        private PanelControl HedefKartiOlustur(string baslik, string aciklama, string hedefKodu, int x)
        {
            var kart = new PanelControl { Location = new Point(x, 88), Size = new Size(230, 155), BackColor = Color.White, Cursor = Cursors.Hand };
            var lblB = new LabelControl
            {
                Text = baslik,
                Location = new Point(15, 18),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) }
            };
            var lblA = new LabelControl
            {
                Text = aciklama,
                Location = new Point(15, 54),
                Appearance = { Font = new Font("Segoe UI", 9f), ForeColor = Color.Gray }
            };

            EventHandler secimOlayi = (s, e) =>
            {
                _secilenHedef = hedefKodu;
                HedefOnizlemeGuncelle();
            };

            kart.Click += secimOlayi;
            lblB.Click += secimOlayi;
            lblA.Click += secimOlayi;

            kart.Controls.AddRange(new Control[] { lblB, lblA });
            return kart;
        }

        private void HedefOnizlemeGuncelle()
        {
            pnlHedefVerme.BackColor = _secilenHedef == "Kilo Verme" ? Color.FromArgb(224, 242, 254) : Color.White;
            pnlHedefKoruma.BackColor = _secilenHedef == "Kilo Koruma" ? Color.FromArgb(224, 242, 254) : Color.White;
            pnlHedefAlma.BackColor = _secilenHedef == "Kilo Alma" ? Color.FromArgb(224, 242, 254) : Color.White;

            var gecici = new Kullanici
            {
                Yas = (int)spnYas.Value,
                Cinsiyet = cmbCinsiyet.Text,
                BoyCm = (double)spnBoy.Value,
                KiloKg = (double)spnKilo.Value,
                Hedef = _secilenHedef
            };
            _analizServisi.TumHedefleriHesaplaVeAta(gecici);

            lblHesapOzet.Text =
                $"• Günlük Kalori Hedefi :  {gecici.GunlukKaloriHedefi} kcal        • Vücut Kitle İndeksi (BMI) :  {gecici.BmiHesapla()}\n\n" +
                $"• Protein :  {gecici.GunlukProteinHedefi} g        • Karbonhidrat :  {gecici.GunlukKarbonhidratHedefi} g        • Yağ :  {gecici.GunlukYagHedefi} g\n\n" +
                $"• Günlük Lif İhtiyacı :  {gecici.GunlukLifHedefi} g        • Günlük Su İhtiyacı :  {gecici.GunlukSuHedefiMl} ml";
        }

        private void BtnTamamla_Click(object? sender, EventArgs e)
        {
            try
            {
                var yeniKullanici = new Kullanici
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Yas = (int)spnYas.Value,
                    Cinsiyet = cmbCinsiyet.Text,
                    BoyCm = (double)spnBoy.Value,
                    KiloKg = (double)spnKilo.Value,
                    Hedef = _secilenHedef
                };
                _analizServisi.TumHedefleriHesaplaVeAta(yeniKullanici);

                using var db = new AppDbContext();
                db.Kullanicilar.Add(yeniKullanici);
                db.SaveChanges();

                SecilenKullanici = yeniKullanici;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}