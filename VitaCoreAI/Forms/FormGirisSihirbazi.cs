using DevExpress.Utils.Animation;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;
using VitaCoreAI.Services;
using VitaCoreAI.Shared.Services;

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

        private LookUpEdit lkpKayitliKullanicilar = new();

        private TextEdit txtAdSoyad = new();
        private ComboBoxEdit cmbCinsiyet = new();
        private SpinEdit spnYas = new();
        private SpinEdit spnBoy = new();
        private SpinEdit spnKilo = new();
        private ComboBoxEdit cmbHareket = new();
        private ComboBoxEdit cmbSpor = new();

        private string _secilenHedef = "Kilo Koruma";
        private PanelControl pnlHedefVerme = new();
        private PanelControl pnlHedefKoruma = new();
        private PanelControl pnlHedefAlma = new();
        private LabelControl lblHesapOzet = new();

        private readonly BeslenmeAnalizServisi _analizServisi = new();

        public FormGirisSihirbazi()
        {
            Text = "🌿 VitaCore AI | Kişisel Sağlık & Beslenme Ekosistemine Hoş Geldiniz";
            Size = new Size(980, 660);
            MinimumSize = new Size(910, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            ArayuzuOlustur();
            SplashBaslat();
        }

        private void ArayuzuOlustur()
        {
            navFrame.Dock = DockStyle.Fill;
            navFrame.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.True;
            navFrame.TransitionType = Transitions.Push; // Akıcı sağdan sola kayma efekti
            Controls.Add(navFrame);

            Sayfa1_LogoHazirla();
            Sayfa2_KullaniciSecimiHazirla();
            Sayfa3_FizikselBilgilerHazirla();
            Sayfa4_HedefVeHesaplamaHazirla();

            navFrame.Pages.AddRange(new[] { pageLogo, pageSecim, pageBilgiler, pageHedef });
            navFrame.SelectedPage = pageLogo;
        }

        private PanelControl OrtalanmisKapsayiciOlustur(Control sayfa, Color ustRenk, Color altRenk)
        {
            var disPanel = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder
            };

            disPanel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(disPanel.ClientRectangle, ustRenk, altRenk, 135f);
                e.Graphics.FillRectangle(brush, disPanel.ClientRectangle);
            };

            var icKutu = new PanelControl
            {
                Size = new Size(880, 570),
                BackColor = Color.Transparent,
                BorderStyle = BorderStyles.NoBorder
            };

            disPanel.Controls.Add(icKutu);
            disPanel.Resize += (s, e) =>
            {
                icKutu.Location = new Point(
                    Math.Max(0, (disPanel.Width - icKutu.Width) / 2),
                    Math.Max(0, (disPanel.Height - icKutu.Height) / 2)
                );
                disPanel.Invalidate();
            };

            sayfa.Controls.Add(disPanel);
            return icKutu;
        }

        // 1. SAYFA: RENKLİ & GEOMETRİK DESENLİ LOGO AÇILIŞ EKRANI
        private void Sayfa1_LogoHazirla()
        {
            var pnl = new PanelControl { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder };
            pnl.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Canlı Gece Mavisi - İndigo Gradyan Arka Plan
                using var bgBrush = new LinearGradientBrush(pnl.ClientRectangle,
                    Color.FromArgb(15, 23, 42), Color.FromArgb(67, 56, 202), 45f);
                g.FillRectangle(bgBrush, pnl.ClientRectangle);

                int cx = pnl.Width / 2;
                int cy = pnl.Height / 2 - 55;

                // Renkli geometrik enerji halkaları
                Color[] halkaRenkleri = {
                    Color.FromArgb(55, 16, 185, 129),
                    Color.FromArgb(45, 56, 189, 248),
                    Color.FromArgb(35, 236, 72, 153),
                    Color.FromArgb(25, 245, 158, 11)
                };

                for (int i = 0; i < 4; i++)
                {
                    int r = 150 + (i * 52);
                    using var penDesen = new Pen(halkaRenkleri[i], 2.5f);
                    g.DrawEllipse(penDesen, cx - r / 2, cy - r / 2, r, r);
                }

                // Merkez Zümrüt - Turkuaz Gradyan Logo Amblemi
                using var logoBrush = new LinearGradientBrush(new Rectangle(cx - 58, cy - 58, 116, 116),
                    Color.FromArgb(16, 185, 129), Color.FromArgb(14, 165, 233), 135f);
                g.FillEllipse(logoBrush, cx - 58, cy - 58, 116, 116);

                // İç Nabız & Yaşam Çizgisi Sembolü
                using var beyazKalem = new Pen(Color.White, 5.5f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                Point[] sembol = {
                    new Point(cx - 28, cy - 10),
                    new Point(cx - 9, cy + 22),
                    new Point(cx + 8, cy - 18),
                    new Point(cx + 22, cy + 8),
                    new Point(cx + 34, cy - 8)
                };
                g.DrawLines(beyazKalem, sembol);
            };

            var lblMarka = new LabelControl
            {
                Text = "🌿 VITACORE AI",
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(460, 48),
                Appearance =
                {
                    Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            };
            var lblSlogan = new LabelControl
            {
                Text = "✨ Yapay Zeka Destekli Kişisel Sağlık & Beslenme Ekosistemi",
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(560, 28),
                Appearance =
                {
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(165, 243, 252),
                    BackColor = Color.Transparent,
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            };

            progressSplash.Size = new Size(380, 14);
            progressSplash.Properties.ShowTitle = false;

            pnl.Resize += (s, e) =>
            {
                int cx = pnl.Width / 2;
                int cy = pnl.Height / 2 - 55;
                lblMarka.Location = new Point(cx - 230, cy + 78);
                lblSlogan.Location = new Point(cx - 280, cy + 130);
                progressSplash.Location = new Point(cx - 190, cy + 175);
                pnl.Invalidate();
            };

            pnl.Controls.AddRange(new Control[] { lblMarka, lblSlogan, progressSplash });
            pageLogo.Controls.Add(pnl);
        }

        private void SplashBaslat()
        {
            splashTimer.Interval = 28;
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
            var kutu = OrtalanmisKapsayiciOlustur(pageSecim, Color.FromArgb(238, 242, 255), Color.FromArgb(236, 254, 255));

            kutu.Controls.Add(new LabelControl
            {
                Text = "🌟 VitaCore AI'ya Hoş Geldiniz",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(140, 35),
                Size = new Size(600, 42),
                Appearance =
                {
                    Font = new Font("Segoe UI", 21f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 27, 75),
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            });
            kutu.Controls.Add(new LabelControl
            {
                Text = "Sağlıklı yaşam yolculuğunuza başlamak için profil durumunuzu seçin",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(140, 82),
                Size = new Size(600, 26),
                Appearance =
                {
                    Font = new Font("Segoe UI", 10.5f),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            });

            // Sol Kart: Kayıtlı Kullanıcı (Okyanus Mavisi Temalı)
            var kartKayitli = new PanelControl { Location = new Point(85, 140), Size = new Size(340, 340), BackColor = Color.White };
            var ustSeritSol = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.FromArgb(14, 165, 233) };
            kartKayitli.Controls.Add(ustSeritSol);

            kartKayitli.Controls.Add(new LabelControl
            {
                Text = "👤 Kayıtlı Kullanıcıyım",
                Location = new Point(25, 28),
                Appearance = { Font = new Font("Segoe UI", 13.5f, FontStyle.Bold), ForeColor = Color.FromArgb(2, 132, 199) }
            });
            kartKayitli.Controls.Add(new LabelControl
            {
                Text = "Mevcut profilinizi seçerek günlük\nbeslenme, su ve kalori takibinize\nkaldığınız yerden devam edin.",
                Location = new Point(25, 66),
                Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(100, 116, 139) }
            });

            lkpKayitliKullanicilar.Location = new Point(25, 150);
            lkpKayitliKullanicilar.Size = new Size(290, 38);
            lkpKayitliKullanicilar.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            lkpKayitliKullanicilar.Properties.DisplayMember = "AdSoyad";
            lkpKayitliKullanicilar.Properties.ValueMember = "Id";
            lkpKayitliKullanicilar.Properties.NullText = "Profil seçiniz...";
            lkpKayitliKullanicilar.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            lkpKayitliKullanicilar.Properties.ShowFooter = false;
            lkpKayitliKullanicilar.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            lkpKayitliKullanicilar.Properties.PopupFormMinSize = new Size(340, 140);
            lkpKayitliKullanicilar.Properties.Columns.Clear();
            lkpKayitliKullanicilar.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Ad Soyad", 150));
            lkpKayitliKullanicilar.Properties.Columns.Add(new LookUpColumnInfo("Hedef", "Hedef", 110));

            kartKayitli.Controls.Add(lkpKayitliKullanicilar);

            var btnGirisYap = new SimpleButton
            {
                Text = "🚀 Seçili Profille Giriş Yap",
                Location = new Point(25, 255),
                Size = new Size(290, 46),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White }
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
                if (SecilenKullanici == null)
                {
                    XtraMessageBox.Show("Profil bulunamadı. Liste yenilendi.", "Uyarı");
                    KayitliKullanicilariYukle();
                    return;
                }
                if (!AktiviteProfili.Gecerli(SecilenKullanici.GunlukHareket, SecilenKullanici.EgzersizSikligi))
                {
                    XtraMessageBox.Show("Günlük enerji tahmini için hareket ve egzersiz bilgilerinizi tamamlayın.", "Profil güncelleme");
                    using var profil = new FormProfil(id);
                    if (profil.ShowDialog(this) != DialogResult.OK) { SecilenKullanici = null; return; }
                    db.Entry(SecilenKullanici).Reload();
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            kartKayitli.Controls.Add(btnGirisYap);

            // Sağ Kart: Yeni Kullanıcı (Zümrüt Yeşili Temalı)
            var kartYeni = new PanelControl { Location = new Point(455, 140), Size = new Size(340, 340), BackColor = Color.White };
            var ustSeritSag = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.FromArgb(16, 185, 129) };
            kartYeni.Controls.Add(ustSeritSag);

            kartYeni.Controls.Add(new LabelControl
            {
                Text = "✨ Yeni Kullanıcıyım",
                Location = new Point(25, 28),
                Appearance = { Font = new Font("Segoe UI", 13.5f, FontStyle.Bold), ForeColor = Color.FromArgb(5, 150, 105) }
            });
            kartYeni.Controls.Add(new LabelControl
            {
                Text = "Boy, kilo, yaş ve hareket düzeyinizi girin.\nTahmini günlük enerji ihtiyacınızı\nve beslenme referanslarını görün.",
                Location = new Point(25, 66),
                Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(100, 116, 139) }
            });

            var btnYeniBasla = new SimpleButton
            {
                Text = "🌿 Yeni Profil Oluştur →",
                Location = new Point(25, 255),
                Size = new Size(290, 46),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnYeniBasla.Appearance.Options.UseBackColor = true;
            btnYeniBasla.Appearance.Options.UseForeColor = true;
            btnYeniBasla.Click += (s, e) => navFrame.SelectedPage = pageBilgiler;
            kartYeni.Controls.Add(btnYeniBasla);

            kutu.Controls.AddRange(new Control[] { kartKayitli, kartYeni });
        }

        private void KayitliKullanicilariYukle()
        {
            using var db = new AppDbContext();
            var liste = db.Kullanicilar.OrderByDescending(k => k.Id).ToList();
            lkpKayitliKullanicilar.Properties.DataSource = liste;
            lkpKayitliKullanicilar.EditValue = null;
        }

        // 3. SAYFA: FİZİKSEL BİLGİLER
        private void Sayfa3_FizikselBilgilerHazirla()
        {
            var kutu = OrtalanmisKapsayiciOlustur(pageBilgiler, Color.FromArgb(245, 243, 255), Color.FromArgb(238, 242, 255));

            kutu.Controls.Add(new LabelControl
            {
                Text = "📋 Adım 1 / 2 : Fiziksel Bilgileriniz",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(140, 28),
                Size = new Size(600, 38),
                Appearance =
                {
                    Font = new Font("Segoe UI", 19f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(49, 46, 129),
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            });
            kutu.Controls.Add(new LabelControl
            {
                Text = "Günlük hareket ve egzersiz dahil yetişkin profil bilgilerini girin",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(140, 70),
                Size = new Size(600, 24),
                Appearance =
                {
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            });

            var formKart = new PanelControl { Location = new Point(180, 110), Size = new Size(520, 355), BackColor = Color.White };
            var ustSerit = new Panel { Dock = DockStyle.Top, Height = 7, BackColor = Color.FromArgb(99, 102, 241) };
            formKart.Controls.Add(ustSerit);
            kutu.Controls.Add(formKart);

            int y = 32;
            FormSatiriEkle(formKart, "👤 Adınız Soyadınız:", txtAdSoyad, ref y);
            txtAdSoyad.Properties.NullValuePrompt = "Örn: Ayşe Yılmaz";

            cmbCinsiyet.Properties.Items.AddRange(new[] { "Kadın", "Erkek" });
            cmbCinsiyet.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbCinsiyet.SelectedIndex = 0;
            FormSatiriEkle(formKart, "⚧️ Cinsiyet:", cmbCinsiyet, ref y);

            spnYas.Properties.MinValue = 18; spnYas.Properties.MaxValue = 100; spnYas.Value = 21;
            FormSatiriEkle(formKart, "🎂 Yaş:", spnYas, ref y);

            spnBoy.Properties.MinValue = 100; spnBoy.Properties.MaxValue = 230; spnBoy.Value = 168;
            FormSatiriEkle(formKart, "📏 Boy (cm):", spnBoy, ref y);

            spnKilo.Properties.MinValue = 30; spnKilo.Properties.MaxValue = 250; spnKilo.Value = 60;
            FormSatiriEkle(formKart, "⚖️ Kilo (kg):", spnKilo, ref y);
            cmbHareket.Properties.Items.AddRange(AktiviteProfili.Gunluk);
            cmbHareket.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbHareket.Properties.NullText = "Seçiniz";
            cmbHareket.SelectedIndex = -1;
            FormSatiriEkle(formKart, "Günlük hareket:", cmbHareket, ref y);
            cmbSpor.Properties.Items.AddRange(AktiviteProfili.Spor);
            cmbSpor.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSpor.Properties.NullText = "Seçiniz";
            cmbSpor.SelectedIndex = -1;
            FormSatiriEkle(formKart, "Egzersiz sıklığı:", cmbSpor, ref y);

            var btnGeri = new SimpleButton
            {
                Text = "← Geri Dön",
                Location = new Point(180, 485),
                Size = new Size(130, 44),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold) }
            };
            btnGeri.Click += (s, e) => navFrame.SelectedPage = pageSecim;
            kutu.Controls.Add(btnGeri);

            var btnIleri = new SimpleButton
            {
                Text = "🎯 Hedef Seçimine Geç →",
                Location = new Point(460, 485),
                Size = new Size(240, 44),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White }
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
                if (!AktiviteProfili.Gecerli(cmbHareket.SelectedIndex, cmbSpor.SelectedIndex))
                {
                    XtraMessageBox.Show("Günlük hareket ve egzersiz sıklığını seçiniz.", "Uyarı"); return;
                }
                try { HedefOnizlemeGuncelle(); navFrame.SelectedPage = pageHedef; }
                catch (ArgumentException ex) { XtraMessageBox.Show(ex.Message, "Uyarı"); }
            };
            kutu.Controls.Add(btnIleri);
        }

        private void FormSatiriEkle(Control parent, string etiket, BaseEdit kontrol, ref int y)
        {
            parent.Controls.Add(new LabelControl
            {
                Text = etiket,
                Location = new Point(35, y + 6),
                Appearance = { Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) }
            });
            kontrol.Location = new Point(225, y);
            kontrol.Size = new Size(255, 32);
            kontrol.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            parent.Controls.Add(kontrol);
            y += 43;
        }

        // 4. SAYFA: RENKLİ HEDEF SEÇİMİ & KİŞİYE ÖZEL BESLENME PLANI
        private void Sayfa4_HedefVeHesaplamaHazirla()
        {
            var kutu = OrtalanmisKapsayiciOlustur(pageHedef, Color.FromArgb(236, 253, 245), Color.FromArgb(238, 242, 255));

            kutu.Controls.Add(new LabelControl
            {
                Text = "🎯 Adım 2 / 2 : Sağlık Hedefinizi Seçin",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(140, 22),
                Size = new Size(600, 38),
                Appearance =
                {
                    Font = new Font("Segoe UI", 19f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center }
                }
            });

            pnlHedefVerme = HedefKartiOlustur("🔥 Kilo Vermek İstiyorum", "Kişisel niyet kaydı;\nuzmanla planlanabilir", "Kilo Verme", 75, Color.FromArgb(244, 63, 94));
            pnlHedefKoruma = HedefKartiOlustur("⚖️ Kilomu Korumak İstiyorum", "Bakım enerjisi tahmini\nve beslenme kaydı", "Kilo Koruma", 325, Color.FromArgb(14, 165, 233));
            pnlHedefAlma = HedefKartiOlustur("💪 Kilo / Kas Almak İstiyorum", "Kişisel niyet kaydı;\nuzmanla planlanabilir", "Kilo Alma", 575, Color.FromArgb(16, 185, 129));

            kutu.Controls.AddRange(new Control[] { pnlHedefVerme, pnlHedefKoruma, pnlHedefAlma });

            var sonucKart = new PanelControl { Location = new Point(75, 258), Size = new Size(730, 200), BackColor = Color.White };
            var sonucSerit = new Panel { Dock = DockStyle.Left, Width = 8, BackColor = Color.FromArgb(79, 70, 229) };
            sonucKart.Controls.Add(sonucSerit);

            sonucKart.Controls.Add(new LabelControl
            {
                Text = "Tahmini günlük referanslar (tıbbi öneri değildir)",
                Location = new Point(24, 16),
                Appearance = { Font = new Font("Segoe UI", 11.2f, FontStyle.Bold), ForeColor = Color.FromArgb(79, 70, 229) }
            });

            lblHesapOzet.Location = new Point(26, 50);
            lblHesapOzet.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblHesapOzet.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
            sonucKart.Controls.Add(lblHesapOzet);
            kutu.Controls.Add(sonucKart);

            var btnGeri = new SimpleButton
            {
                Text = "← Bilgileri Düzenle",
                Location = new Point(75, 480),
                Size = new Size(165, 46),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold) }
            };
            btnGeri.Click += (s, e) => navFrame.SelectedPage = pageBilgiler;
            kutu.Controls.Add(btnGeri);

            var btnTamamla = new SimpleButton
            {
                Text = "🚀 Profilimi Kaydet ve Uygulamayı Başlat",
                Location = new Point(455, 480),
                Size = new Size(350, 46),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnTamamla.Appearance.Options.UseBackColor = true;
            btnTamamla.Appearance.Options.UseForeColor = true;
            btnTamamla.Click += BtnTamamla_Click;
            kutu.Controls.Add(btnTamamla);
        }

        private PanelControl HedefKartiOlustur(string baslik, string aciklama, string hedefKodu, int x, Color vurguRenk)
        {
            var kart = new PanelControl { Location = new Point(x, 80), Size = new Size(230, 158), BackColor = Color.White, Cursor = Cursors.Hand };
            var ustSerit = new Panel { Dock = DockStyle.Top, Height = 7, BackColor = vurguRenk };
            kart.Controls.Add(ustSerit);

            var lblB = new LabelControl
            {
                Text = baslik,
                Location = new Point(15, 22),
                Appearance = { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = vurguRenk }
            };
            var lblA = new LabelControl
            {
                Text = aciklama,
                Location = new Point(15, 58),
                Appearance = { Font = new Font("Segoe UI", 9.2f), ForeColor = Color.FromArgb(71, 85, 105) }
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
            pnlHedefVerme.BackColor = _secilenHedef == "Kilo Verme" ? Color.FromArgb(255, 241, 242) : Color.White;
            pnlHedefKoruma.BackColor = _secilenHedef == "Kilo Koruma" ? Color.FromArgb(224, 242, 254) : Color.White;
            pnlHedefAlma.BackColor = _secilenHedef == "Kilo Alma" ? Color.FromArgb(209, 250, 229) : Color.White;

            var gecici = new Kullanici
            {
                Yas = (int)spnYas.Value,
                Cinsiyet = cmbCinsiyet.Text,
                BoyCm = (double)spnBoy.Value,
                KiloKg = (double)spnKilo.Value,
                Hedef = _secilenHedef,
                GunlukHareket = cmbHareket.SelectedIndex,
                EgzersizSikligi = cmbSpor.SelectedIndex
            };
            _analizServisi.TumHedefleriHesaplaVeAta(gecici);

            lblHesapOzet.Text =
                $"Tahmini bakım enerjisi :  {gecici.GunlukKaloriHedefi} kcal        ⚖️ Vücut Kitle İndeksi (BMI) :  {gecici.BmiHesapla()}        💧 Günlük Su :  {gecici.GunlukSuHedefiMl} ml\n\n" +
                $"🥩 Protein :  {gecici.GunlukProteinHedefi} g        🌾 Karbonhidrat :  {gecici.GunlukKarbonhidratHedefi} g        🥑 Yağ :  {gecici.GunlukYagHedefi} g\n\n" +
                $"Lif: {gecici.GunlukLifHedefi} g • Aktivite katsayısı: {AktiviteProfili.Katsayi(gecici.GunlukHareket, gecici.EgzersizSikligi):0.0}";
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
                    Hedef = _secilenHedef,
                GunlukHareket = cmbHareket.SelectedIndex,
                EgzersizSikligi = cmbSpor.SelectedIndex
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