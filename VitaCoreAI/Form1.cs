using DevExpress.Utils;
using DevExpress.Utils.Animation;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;
using VitaCoreAI.Forms;
using VitaCoreAI.Services;

namespace VitaCoreAI
{
    public partial class Form1 : XtraForm
    {
        private readonly int _aktifKullaniciId;
        private readonly BeslenmeAnalizServisi _analizServisi = new();
        private readonly IYapayZekaServisi _aiServisi = new GeminiYapayZekaServisi();
        private readonly TransitionManager _transitionManager = new();

        private DateEdit dtSeciliTarih = new();
        private LabelControl lblKaloriDeger = new();
        private LabelControl lblKaloriAlt = new();
        private LabelControl lblSuDeger = new();
        private LabelControl lblSuAlt = new();
        private LabelControl lblAktiviteDeger = new();
        private LabelControl lblAktiviteAlt = new();
        private LabelControl lblBmiDeger = new();
        private LabelControl lblBmiAlt = new();

        private TextEdit txtAiOgun = new();
        private SimpleButton btnAiOgunEkle = new();

        private LookUpEdit lkpBesin = new();
        private ComboBoxEdit cmbOgunTipi = new();
        private SpinEdit spnGramaj = new();

        private GridControl gridOgunler = new();
        private GridView gridViewOgunler = new();
        private DateTime? _raporVeriTarihi;
        private readonly TableLayoutPanel hedefPanel = new();
        private readonly Dictionary<string, (LabelControl Deger, ProgressBarControl Cubuk, LabelControl Durum)> hedefSatirlari = new();
        private PanelControl anaAlan = new();

        public Form1(int kullaniciId = 1)
        {
            _aktifKullaniciId = kullaniciId;
            InitializeComponent();

            Text = "🌿 VitaCore AI | Kişisel Sağlık, Beslenme & Yaşam Koçu";
            Size = new Size(1420, 860);
            MinimumSize = new Size(1240, 760);
            StartPosition = FormStartPosition.CenterScreen;

            // Standart Windows Pencere Çerçevesi: Küçült, Tam Ekran Yap ve Kapat düğmeleri aktif
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            EfektleriYapilandir();
            ModernArayuzuKur();
            BesinListesiniDoldur();
            VerileriYenile(efektli: false);
        }

        private void EfektleriYapilandir()
        {
            var gecis = new Transition
            {
                Control = anaAlan,
                TransitionType = new FadeTransition()
            };
            _transitionManager.Transitions.Add(gecis);
        }

        private Kullanici AktifKullaniciyiGetir(AppDbContext db)
        {
            return db.Kullanicilar.Find(_aktifKullaniciId) ?? throw new InvalidOperationException("Aktif profil bulunamadı.");
        }

        internal static void OrnekBesinleriZenginlestir()
        {
            using var db = new AppDbContext();
            var temelBesinler = new List<Besin>
            {
                new() { Ad = "Haşlanmış Yumurta", Kategori = "Kahvaltılık", Kalori100g = 155, Protein100g = 13.0, Karbonhidrat100g = 1.1, Yag100g = 11.0 },
                new() { Ad = "Omlet (Sade)", Kategori = "Kahvaltılık", Kalori100g = 154, Protein100g = 10.6, Karbonhidrat100g = 0.7, Yag100g = 11.7 },
                new() { Ad = "Beyaz Peynir (Tam Yağlı)", Kategori = "Kahvaltılık", Kalori100g = 289, Protein100g = 17.5, Karbonhidrat100g = 1.5, Yag100g = 23.0 },
                new() { Ad = "Lor Peyniri", Kategori = "Kahvaltılık", Kalori100g = 98, Protein100g = 11.1, Karbonhidrat100g = 3.4, Yag100g = 4.3 },
                new() { Ad = "Kaşar Peyniri", Kategori = "Kahvaltılık", Kalori100g = 353, Protein100g = 27.0, Karbonhidrat100g = 1.4, Yag100g = 26.6 },
                new() { Ad = "Siyah Zeytin", Kategori = "Kahvaltılık", Kalori100g = 115, Protein100g = 0.8, Karbonhidrat100g = 6.3, Yag100g = 10.7 },
                new() { Ad = "Yeşil Zeytin", Kategori = "Kahvaltılık", Kalori100g = 145, Protein100g = 1.0, Karbonhidrat100g = 3.8, Yag100g = 15.3 },
                new() { Ad = "Tam Buğday Ekmeği", Kategori = "Tahıl", Kalori100g = 247, Protein100g = 13.0, Karbonhidrat100g = 41.0, Yag100g = 3.4 },
                new() { Ad = "Yulaf Ezmesi", Kategori = "Tahıl", Kalori100g = 389, Protein100g = 16.9, Karbonhidrat100g = 66.3, Yag100g = 6.9 },
                new() { Ad = "Izgara Tavuk Göğsü", Kategori = "Ana Yemek", Kalori100g = 165, Protein100g = 31.0, Karbonhidrat100g = 0.0, Yag100g = 3.6 },
                new() { Ad = "Izgara Köfte", Kategori = "Ana Yemek", Kalori100g = 250, Protein100g = 19.5, Karbonhidrat100g = 4.2, Yag100g = 17.0 },
                new() { Ad = "Fırın Somon", Kategori = "Ana Yemek", Kalori100g = 208, Protein100g = 20.4, Karbonhidrat100g = 0.0, Yag100g = 13.4 },
                new() { Ad = "Ton Balığı (Süzülmüş)", Kategori = "Ana Yemek", Kalori100g = 116, Protein100g = 25.5, Karbonhidrat100g = 0.0, Yag100g = 0.8 },
                new() { Ad = "Kuru Fasulye (Pişmiş)", Kategori = "Bakliyat", Kalori100g = 127, Protein100g = 8.7, Karbonhidrat100g = 22.8, Yag100g = 0.5 },
                new() { Ad = "Nohut (Haşlanmış)", Kategori = "Bakliyat", Kalori100g = 164, Protein100g = 8.9, Karbonhidrat100g = 27.4, Yag100g = 2.6 },
                new() { Ad = "Yeşil Mercimek (Pişmiş)", Kategori = "Bakliyat", Kalori100g = 116, Protein100g = 9.0, Karbonhidrat100g = 20.1, Yag100g = 0.4 },
                new() { Ad = "Mercimek Çorbası", Kategori = "Çorba", Kalori100g = 75, Protein100g = 4.2, Karbonhidrat100g = 11.5, Yag100g = 1.4 },
                new() { Ad = "Ezogelin Çorbası", Kategori = "Çorba", Kalori100g = 82, Protein100g = 3.8, Karbonhidrat100g = 12.8, Yag100g = 1.8 },
                new() { Ad = "Tarhana Çorbası", Kategori = "Çorba", Kalori100g = 90, Protein100g = 3.5, Karbonhidrat100g = 14.0, Yag100g = 2.1 },
                new() { Ad = "Bulgur Pilavı", Kategori = "Tahıl", Kalori100g = 83, Protein100g = 3.1, Karbonhidrat100g = 18.6, Yag100g = 0.2 },
                new() { Ad = "Pirinç Pilavı (Tereyağlı)", Kategori = "Tahıl", Kalori100g = 145, Protein100g = 2.7, Karbonhidrat100g = 25.4, Yag100g = 3.5 },
                new() { Ad = "Makarna (Haşlanmış)", Kategori = "Tahıl", Kalori100g = 131, Protein100g = 5.0, Karbonhidrat100g = 25.0, Yag100g = 1.1 },
                new() { Ad = "Yoğurt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 61, Protein100g = 3.5, Karbonhidrat100g = 4.7, Yag100g = 3.3 },
                new() { Ad = "Süzme Yoğurt", Kategori = "Süt Ürünleri", Kalori100g = 97, Protein100g = 9.0, Karbonhidrat100g = 3.6, Yag100g = 5.0 },
                new() { Ad = "Ayran", Kategori = "İçecek", Kalori100g = 37, Protein100g = 1.8, Karbonhidrat100g = 2.6, Yag100g = 2.0 },
                new() { Ad = "Süt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 46, Protein100g = 3.3, Karbonhidrat100g = 4.8, Yag100g = 1.5 },
                new() { Ad = "Mevsim Salata (Zeytinyağlı)", Kategori = "Sebze", Kalori100g = 45, Protein100g = 1.1, Karbonhidrat100g = 4.5, Yag100g = 2.6 },
                new() { Ad = "Zeytinyağlı Taze Fasulye", Kategori = "Sebze", Kalori100g = 68, Protein100g = 1.8, Karbonhidrat100g = 7.2, Yag100g = 3.6 },
                new() { Ad = "Haşlanmış Brokoli", Kategori = "Sebze", Kalori100g = 35, Protein100g = 2.4, Karbonhidrat100g = 7.2, Yag100g = 0.4 },
                new() { Ad = "Muz", Kategori = "Meyve", Kalori100g = 89, Protein100g = 1.1, Karbonhidrat100g = 22.8, Yag100g = 0.3 },
                new() { Ad = "Elma", Kategori = "Meyve", Kalori100g = 52, Protein100g = 0.3, Karbonhidrat100g = 13.8, Yag100g = 0.2 },
                new() { Ad = "Portakal", Kategori = "Meyve", Kalori100g = 47, Protein100g = 0.9, Karbonhidrat100g = 11.8, Yag100g = 0.1 },
                new() { Ad = "Çilek", Kategori = "Meyve", Kalori100g = 32, Protein100g = 0.7, Karbonhidrat100g = 7.7, Yag100g = 0.3 },
                new() { Ad = "Çiğ Badem", Kategori = "Kuruyemiş", Kalori100g = 579, Protein100g = 21.2, Karbonhidrat100g = 21.6, Yag100g = 49.9 },
                new() { Ad = "Ceviz İçi", Kategori = "Kuruyemiş", Kalori100g = 654, Protein100g = 15.2, Karbonhidrat100g = 13.7, Yag100g = 65.2 },
                new() { Ad = "Avokado", Kategori = "Meyve", Kalori100g = 160, Protein100g = 2.0, Karbonhidrat100g = 8.5, Yag100g = 14.7 }
            };

            var mevcutAdlar = db.Besinler.Select(b => b.Ad.ToLower()).ToHashSet();
            bool eklendi = false;

            foreach (var b in temelBesinler)
            {
                if (!mevcutAdlar.Contains(b.Ad.ToLower()))
                {
                    b.Lif100g = VitaCoreAI.Shared.Services.LifReferansi.Bul(b.Ad);
                    db.Besinler.Add(b);
                    eklendi = true;
                }
            }

            if (eklendi) db.SaveChanges();
        }

        private void ModernArayuzuKur()
        {
            Controls.Clear();
            // Beyaz yerine yumuşak pastel lavanta-buz mavisi arka plan
            BackColor = Color.FromArgb(239, 246, 244);

            // 1. SOL PANEL (ÇAKIŞMAYI ÖNLEYEN TEMİZ YERLEŞİM)
            var solKapsayici = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 255,
                BorderStyle = BorderStyles.NoBorder,
                BackColor = Color.FromArgb(16, 49, 48)
            };
            Controls.Add(solKapsayici);

            // Üstte bağımsız gradyan marka kartı (AccordionControl ile asla çakışmaz)
            var markaPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 92,
                BorderStyle = BorderStyles.NoBorder
            };
            markaPanel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(markaPanel.ClientRectangle,
                    Color.FromArgb(13, 65, 60), Color.FromArgb(15, 118, 110), 35f);
                e.Graphics.FillRectangle(brush, markaPanel.ClientRectangle);
            };
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "🌿 VITACORE AI",
                Location = new Point(22, 18),
                Appearance = { Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(52, 211, 153), BackColor = Color.Transparent }
            });
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "✨ Akıllı Beslenme Ekosistemi",
                Location = new Point(24, 52),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(224, 231, 255), BackColor = Color.Transparent }
            });
            solKapsayici.Controls.Add(markaPanel);

            // Altında standart AccordionControl (HamburgerMenu yerine temiz liste görünümü)
            var solMenu = new AccordionControl
            {
                Dock = DockStyle.Fill,
                ViewType = AccordionControlViewType.Standard,
                BackColor = Color.FromArgb(16, 49, 48),
                ForeColor = Color.White,
                AllowItemSelection = true,
                ShowGroupExpandButtons = false
            };
            solKapsayici.Controls.Add(solMenu);
            solMenu.BringToFront();

            var grupMenu = new AccordionControlElement
            {
                Text = "  🚀 YÖNETİM PANELİ",
                Style = ElementStyle.Group,
                Expanded = true
            };
            grupMenu.Appearance.Normal.ForeColor = Color.FromArgb(167, 243, 208);
            grupMenu.Appearance.Normal.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var itemDashboard = MenuElemaniOlustur("📊  Günlük Özet & Öğünler", (s, e) => VerileriYenile(efektli: true));
            var itemKamera = MenuElemaniOlustur("📸  Kamera ile Yemek Tanı", (s, e) => KameraAnalizAc());
            var itemAiAsistan = MenuElemaniOlustur("🤖  AI Diyetisyen & Tarifler", (s, e) =>
            {
                using var frm = new FormAiAsistan(dtSeciliTarih.DateTime.Date, _aktifKullaniciId);
                frm.ShowDialog();
            });
            var itemBesinler = MenuElemaniOlustur("🥗  Besin Kataloğu (CRUD)", (s, e) =>
            {
                using var frm = new FormBesinler();
                frm.ShowDialog();
                BesinListesiniDoldur();
                VerileriYenile(efektli: true);
            });
            var itemProfil = MenuElemaniOlustur("🎯  Profil & Kalori Hedefi", (s, e) =>
            {
                using var frm = new FormProfil(_aktifKullaniciId);
                if (frm.ShowDialog() == DialogResult.OK) VerileriYenile(efektli: true);
            });
            var itemDuzenle = MenuElemaniOlustur("Seçili Öğünü Düzenle", (s, e) => SeciliOgunuDuzenle());
            var itemExcel = MenuElemaniOlustur("📥  Excel Raporu Al (.xlsx)", (s, e) =>
            {
                using var sfd = new SaveFileDialog { Filter = "Excel Dosyası (*.xlsx)|*.xlsx", FileName = $"VitaCore_Rapor_{dtSeciliTarih.DateTime:yyyyMMdd}.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridOgunler.ExportToXlsx(sfd.FileName);
                    XtraMessageBox.Show("Günlük rapor Excel olarak kaydedildi! 🎉", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });

            var itemPdf = MenuElemaniOlustur("PDF Raporu Al (.pdf)", (s, e) => GunlukPdfRaporuAl());
            grupMenu.Elements.AddRange(new[] { itemDashboard, itemKamera, itemAiAsistan, itemBesinler, itemProfil, itemDuzenle, itemExcel, itemPdf });
            solMenu.Elements.Add(grupMenu);

            // 2. ANA İÇERİK ALANI (AÇIK LAVANTA / BUZ MAVİSİ TONU)
            anaAlan.Dock = DockStyle.Fill;
            anaAlan.BorderStyle = BorderStyles.NoBorder;
            anaAlan.BackColor = Color.FromArgb(239, 246, 244);
            anaAlan.Padding = new Padding(18);
            Controls.Add(anaAlan);
            anaAlan.BringToFront();

            // Gradyan Üst Karşılama Şeridi
            var ustBanner = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 62,
                BorderStyle = BorderStyles.NoBorder
            };
            ustBanner.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(ustBanner.ClientRectangle,
                    Color.FromArgb(5, 150, 105), Color.FromArgb(13, 148, 136), 0f);
                e.Graphics.FillRectangle(brush, ustBanner.ClientRectangle);
            };
            anaAlan.Controls.Add(ustBanner);

            ustBanner.Controls.Add(new LabelControl
            {
                Text = "🌞 Günlük Beslenme, Makro ve Aktivite Takibi",
                Location = new Point(18, 16),
                Appearance = { Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent }
            });

            var tarihKutu = new PanelControl { Dock = DockStyle.Right, Width = 270, BorderStyle = BorderStyles.NoBorder, BackColor = Color.Transparent };
            tarihKutu.Controls.Add(new LabelControl
            {
                Text = "📅 Tarih:",
                Location = new Point(10, 19),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent }
            });
            dtSeciliTarih.DateTime = DateTime.Today;
            dtSeciliTarih.Location = new Point(82, 14);
            dtSeciliTarih.Size = new Size(172, 32);
            dtSeciliTarih.Properties.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dtSeciliTarih.EditValueChanged += (s, e) => VerileriYenile(efektli: true);
            tarihKutu.Controls.Add(dtSeciliTarih);
            ustBanner.Controls.Add(tarihKutu);

            // 3. CANLI PASTEL KPI KARTLARI
            var kpiTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 112,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 10)
            };
            for (int i = 0; i < 4; i++) kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            anaAlan.Controls.Add(kpiTablo);
            kpiTablo.BringToFront();

            kpiTablo.Controls.Add(ModernKpiKarti("🔥 ALINAN KALORİ", lblKaloriDeger, lblKaloriAlt,
                Color.FromArgb(5, 150, 105), Color.FromArgb(209, 250, 229)), 0, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("💧 SU TÜKETİMİ", lblSuDeger, lblSuAlt,
                Color.FromArgb(2, 132, 199), Color.FromArgb(224, 242, 254)), 1, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("🥑 MAKRO & LİF HEDEFİ", lblAktiviteDeger, lblAktiviteAlt,
                Color.FromArgb(217, 119, 6), Color.FromArgb(254, 243, 199)), 2, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("⚖️ VÜCUT KİTLE İNDEKSİ", lblBmiDeger, lblBmiAlt,
                Color.FromArgb(124, 58, 237), Color.FromArgb(237, 233, 254)), 3, 0);

            // 4. AÇIK LİLA / PASTEL İNDİGO HIZLI ÖĞÜN GİRİŞ KARTI (BEYAZ YERİNE RENKLİ TON)
            var islemKarti = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 152,
                BackColor = Color.FromArgb(232, 247, 240),
                BorderStyle = BorderStyles.Simple,
                Padding = new Padding(15)
            };
            anaAlan.Controls.Add(islemKarti);
            islemKarti.BringToFront();

            islemKarti.Controls.Add(new LabelControl
            {
                Text = "✨ Yapay Zeka ile Hızlı Öğün Ekle (Ne yediğinizi yazın veya kamerayla tabağı okutun):",
                Location = new Point(16, 12),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 118, 110) }
            });

            txtAiOgun.Location = new Point(16, 38);
            txtAiOgun.Size = new Size(680, 32);
            txtAiOgun.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            txtAiOgun.Properties.Appearance.BackColor = Color.FromArgb(248, 252, 250);
            txtAiOgun.Properties.NullValuePrompt = "Örn: Öğle yemeğinde 150g ızgara tavuk göğsü, 4 kaşık bulgur pilavı ve 1 kase yoğurt yedim...";
            islemKarti.Controls.Add(txtAiOgun);

            btnAiOgunEkle.Text = "🤖 AI ile Analiz Et & Ekle";
            btnAiOgunEkle.Location = new Point(706, 37);
            btnAiOgunEkle.Size = new Size(205, 34);
            btnAiOgunEkle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnAiOgunEkle.Appearance.BackColor = Color.FromArgb(5, 150, 105);
            btnAiOgunEkle.Appearance.ForeColor = Color.White;
            btnAiOgunEkle.Appearance.Options.UseBackColor = true;
            btnAiOgunEkle.Appearance.Options.UseForeColor = true;
            btnAiOgunEkle.Click += BtnAiOgunEkle_Click;
            islemKarti.Controls.Add(btnAiOgunEkle);

            var btnKameraAc = new SimpleButton
            {
                Text = "📸 Kamera / Foto Tanı",
                Location = new Point(920, 37),
                Size = new Size(185, 34),
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), BackColor = Color.FromArgb(219, 39, 119), ForeColor = Color.White }
            };
            btnKameraAc.Appearance.Options.UseBackColor = true;
            btnKameraAc.Appearance.Options.UseForeColor = true;
            btnKameraAc.Click += (s, e) => KameraAnalizAc();
            islemKarti.Controls.Add(btnKameraAc);

            lkpBesin.Location = new Point(16, 92);
            lkpBesin.Size = new Size(225, 30);
            lkpBesin.Properties.DisplayMember = "Ad";
            lkpBesin.Properties.ValueMember = "Id";
            lkpBesin.Properties.NullText = "🥗 Katalogdan besin seç...";
            lkpBesin.Properties.PopupFormMinSize = new Size(420, 260);
            lkpBesin.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            lkpBesin.Properties.Columns.Clear();
            lkpBesin.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Besin Adı", 180));
            lkpBesin.Properties.Columns.Add(new LookUpColumnInfo("Kategori", "Kategori", 110));
            lkpBesin.Properties.Columns.Add(new LookUpColumnInfo("Kalori100g", "100g kcal", 80));
            islemKarti.Controls.Add(lkpBesin);

            cmbOgunTipi.Properties.Items.AddRange(new[] { "Sabah", "Öğle", "Akşam", "Ara Öğün" });
            cmbOgunTipi.SelectedIndex = 0;
            cmbOgunTipi.Location = new Point(249, 92);
            cmbOgunTipi.Size = new Size(98, 30);
            islemKarti.Controls.Add(cmbOgunTipi);

            spnGramaj.Properties.MinValue = 5; spnGramaj.Properties.MaxValue = 2000; spnGramaj.Value = 100;
            spnGramaj.Location = new Point(354, 92);
            spnGramaj.Size = new Size(72, 30);
            islemKarti.Controls.Add(spnGramaj);

            var btnManuelEkle = new SimpleButton
            {
                Text = "➕ Öğün Ekle",
                Location = new Point(433, 91),
                Size = new Size(108, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnManuelEkle.Appearance.Options.UseBackColor = true;
            btnManuelEkle.Appearance.Options.UseForeColor = true;
            btnManuelEkle.Click += BtnManuelOgun_Click;
            islemKarti.Controls.Add(btnManuelEkle);

            var btnSu = new SimpleButton
            {
                Text = "💧 +250 ml Su",
                Location = new Point(548, 91),
                Size = new Size(112, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(13, 148, 136), ForeColor = Color.White }
            };
            btnSu.Appearance.Options.UseBackColor = true;
            btnSu.Appearance.Options.UseForeColor = true;
            btnSu.Click += BtnSuEkle_Click;
            islemKarti.Controls.Add(btnSu);

            var btnEgzersiz = new SimpleButton
            {
                Text = "Hareket, adım ve su",
                Location = new Point(668, 91),
                Size = new Size(305, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White }
            };
            btnEgzersiz.Appearance.Options.UseBackColor = true;
            btnEgzersiz.Appearance.Options.UseForeColor = true;
            btnEgzersiz.Click += BtnEgzersizEkle_Click;
            islemKarti.Controls.Add(btnEgzersiz);

            var btnSil = new SimpleButton
            {
                Text = "🗑️ Sil",
                Location = new Point(980, 91),
                Size = new Size(125, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(244, 63, 94), ForeColor = Color.White }
            };
            btnSil.Appearance.Options.UseBackColor = true;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Click += BtnOgunSil_Click;
            islemKarti.Controls.Add(btnSil);

            // 5. ALT BÖLÜM: PASTEL TONLU GRIDCONTROL + DOUGHNUT CHART
            var altTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };
            altTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            altTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            anaAlan.Controls.Add(altTablo);
            altTablo.BringToFront();

            gridOgunler.Dock = DockStyle.Fill;
            gridOgunler.MainView = gridViewOgunler;
            gridViewOgunler.OptionsBehavior.Editable = false;
            gridViewOgunler.OptionsView.ShowGroupPanel = false;
            gridViewOgunler.OptionsView.ColumnAutoWidth = false;
            gridViewOgunler.OptionsView.EnableAppearanceEvenRow = true;
            gridViewOgunler.OptionsView.EnableAppearanceOddRow = true;
            gridViewOgunler.RowHeight = 35;
            gridViewOgunler.DoubleClick += (s, e) => SeciliOgunuDuzenle();
            gridViewOgunler.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridViewOgunler.Appearance.HeaderPanel.ForeColor = Color.FromArgb(19, 78, 74);
            gridViewOgunler.Appearance.OddRow.BackColor = Color.FromArgb(246, 248, 255);
            gridViewOgunler.Appearance.EvenRow.BackColor = Color.FromArgb(236, 242, 255);
            gridViewOgunler.Appearance.Empty.BackColor = Color.FromArgb(244, 246, 255);
            gridViewOgunler.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
            altTablo.Controls.Add(gridOgunler, 0, 0);

            hedefPanel.Dock = DockStyle.Fill;
            hedefPanel.BackColor = Color.White;
            hedefPanel.Padding = new Padding(12);
            hedefPanel.ColumnCount = 1;
            hedefPanel.RowCount = 7;
            hedefPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            hedefPanel.Controls.Add(new LabelControl { Text = "Günlük tahmini referans değerler", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12, FontStyle.Bold) }, 0, 0);
            string[] adlar = { "Kalori", "Protein", "Karbonhidrat", "Yağ", "Lif", "Su" };
            for (int i = 0; i < adlar.Length; i++)
            {
                hedefPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6));
                var satir = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = new Padding(0, 2, 0, 2) };
                satir.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
                satir.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
                satir.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
                var deger = new LabelControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                var cubuk = new ProgressBarControl { Dock = DockStyle.Fill };
                cubuk.Properties.Minimum = 0; cubuk.Properties.Maximum = 100;
                var durum = new LabelControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8) };
                satir.Controls.Add(deger, 0, 0); satir.Controls.Add(cubuk, 0, 1); satir.Controls.Add(durum, 0, 2);
                hedefSatirlari.Add(adlar[i], (deger, cubuk, durum));
                hedefPanel.Controls.Add(satir, 0, i + 1);
            }
            altTablo.Controls.Add(hedefPanel, 1, 0);
        }

        private AccordionControlElement MenuElemaniOlustur(string baslik, EventHandler tiklama)
        {
            var el = new AccordionControlElement
            {
                Text = "  " + baslik,
                Style = ElementStyle.Item
            };
            el.Appearance.Normal.Font = new Font("Segoe UI", 10f);
            el.Appearance.Normal.ForeColor = Color.WhiteSmoke;
            el.Appearance.Hovered.BackColor = Color.FromArgb(25, 82, 75);
            el.Appearance.Hovered.ForeColor = Color.FromArgb(125, 211, 252);
            el.Click += tiklama;
            return el;
        }

        private PanelControl ModernKpiKarti(string baslik, LabelControl anaDeger, LabelControl altYazi, Color vurguRenk, Color pastelArkaPlan)
        {
            var kart = new PanelControl
            {
                Dock = DockStyle.Fill,
                BackColor = pastelArkaPlan,
                Margin = new Padding(4),
                BorderStyle = BorderStyles.Simple,
                Cursor = Cursors.Hand
            };

            var serit = new Panel { Dock = DockStyle.Left, Width = 7, BackColor = vurguRenk };
            kart.Controls.Add(serit);

            var lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(16, 10),
                Appearance = { Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = vurguRenk }
            };
            kart.Controls.Add(lblBaslik);

            anaDeger.Location = new Point(16, 32);
            anaDeger.Appearance.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            anaDeger.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
            kart.Controls.Add(anaDeger);

            altYazi.Location = new Point(16, 65);
            altYazi.Appearance.Font = new Font("Segoe UI", 8.3f, FontStyle.Bold);
            altYazi.Appearance.ForeColor = Color.FromArgb(51, 65, 85);
            kart.Controls.Add(altYazi);

            EventHandler giris = (s, e) => kart.BackColor = Color.FromArgb(248, 250, 255);
            EventHandler cikis = (s, e) => kart.BackColor = pastelArkaPlan;
            kart.MouseEnter += giris; kart.MouseLeave += cikis;
            lblBaslik.MouseEnter += giris; lblBaslik.MouseLeave += cikis;
            anaDeger.MouseEnter += giris; anaDeger.MouseLeave += cikis;
            altYazi.MouseEnter += giris; altYazi.MouseLeave += cikis;

            return kart;
        }

        private void BesinListesiniDoldur()
        {
            using var db = new AppDbContext();
            lkpBesin.Properties.DataSource = db.Besinler.OrderBy(b => b.Ad).ToList();
        }

        private void VerileriYenile(bool efektli = true)
        {
            // Başarısız bir tarih sorgusundan kalan eski tablo PDF olarak çıkarılmamalı.
            _raporVeriTarihi = null;
            if (efektli && IsHandleCreated)
            {
                _transitionManager.StartTransition(anaAlan);
            }

            try
            {
                using var db = new AppDbContext();
                var kullanici = AktifKullaniciyiGetir(db);
                DateTime tarih = dtSeciliTarih.DateTime.Date;

                var ogunler = _analizServisi.TariheGoreOgunleriGetir(db, kullanici.Id, tarih);
                var aktiviteler = db.AktiviteVeSuKayitlari
                    .Where(a => a.KullaniciId == kullanici.Id && a.Tarih.Date == tarih)
                    .ToList();

                var makrolar = _analizServisi.GunlukMakrolariHesapla(ogunler);
                double toplamSu = aktiviteler.Sum(a => a.IcilenSuMl);
                var adim = aktiviteler.OrderByDescending(a => a.Id).FirstOrDefault(a => a.AdimSayisi.HasValue)?.AdimSayisi;
                int dakika = aktiviteler.Sum(a => a.SureDakika);
                lblKaloriDeger.Text = $"{makrolar.Kalori:0.#} kcal";
                lblKaloriAlt.Text = $"{(adim.HasValue ? $"{adim:N0} adım" : "Adım kaydı yok")} | {dakika} dk hareket";

                lblSuDeger.Text = $"{toplamSu} / {kullanici.GunlukSuHedefiMl} ml";
                lblSuAlt.Text = $"💦 Kalan Su İhtiyacı: {Math.Max(0, kullanici.GunlukSuHedefiMl - toplamSu)} ml";

                lblAktiviteDeger.Text = $"P:{kullanici.GunlukProteinHedefi}g | K:{kullanici.GunlukKarbonhidratHedefi}g";
                lblAktiviteAlt.Text = $"🥑 Yağ: {kullanici.GunlukYagHedefi}g | 🌾 Lif: {kullanici.GunlukLifHedefi}g";

                lblBmiDeger.Text = $"{kullanici.BmiHesapla()} BMI";
                lblBmiAlt.Text = $"👤 {kullanici.AdSoyad} | Aktivite: {VitaCoreAI.Shared.Services.AktiviteProfili.Katsayi(kullanici.GunlukHareket, kullanici.EgzersizSikligi):0.0}";

                gridOgunler.DataSource = ogunler.Select(o => new
                {
                    o.Id,
                    Öğün = o.OgunTipi switch
                    {
                        "Sabah" => "🌅 Sabah",
                        "Öğle" => "☀️ Öğle",
                        "Akşam" => "🌙 Akşam",
                        _ => "🍎 " + o.OgunTipi
                    },
                    Besin = o.KayitBesinAdi ?? o.Besin?.Ad ?? "-",
                    Kategori = o.KayitKategori ?? o.Besin?.Kategori ?? "-",
                    Gramaj = $"{o.Gramaj} g",
                    Kalori = $"🔥 {o.ToplamKalori} kcal",
                    Protein = o.ProteinHesapla() is double protein ? $"{protein:0.#} g" : "Bilinmiyor",
                    Karb = o.KarbonhidratHesapla() is double karb ? $"{karb:0.#} g" : "Bilinmiyor",
                    Lif = o.LifHesapla() is double lif ? $"{lif:0.#} g" : "Bilinmiyor",
                    Yağ = o.YagHesapla() is double yag ? $"{yag:0.#} g" : "Bilinmiyor",
                    Kaynak = o.KayitDegerKaynak?.StartsWith("Eski", StringComparison.Ordinal) == true ? "Eski kayıt" : "Kayıt anı"
                }).ToList();

                if (gridViewOgunler.Columns["Id"] != null)
                    gridViewOgunler.Columns["Id"].Visible = false;

                gridViewOgunler.BestFitColumns();
                gridViewOgunler.Columns["Besin"].Width = Math.Max(190, gridViewOgunler.Columns["Besin"].Width);
                gridViewOgunler.Columns["Kategori"].Width = Math.Max(110, gridViewOgunler.Columns["Kategori"].Width);

                var lifSonuc = _analizServisi.GunlukLifHesapla(ogunler);
                HedefiGuncelle("Kalori", makrolar.Kalori, kullanici.GunlukKaloriHedefi, "kcal");
                HedefiGuncelle("Protein", makrolar.Protein, kullanici.GunlukProteinHedefi, "g", ogunler.Count(o => o.ProteinHesapla() == null));
                HedefiGuncelle("Karbonhidrat", makrolar.Karb, kullanici.GunlukKarbonhidratHedefi, "g", ogunler.Count(o => o.KarbonhidratHesapla() == null));
                HedefiGuncelle("Yağ", makrolar.Yag, kullanici.GunlukYagHedefi, "g", ogunler.Count(o => o.YagHesapla() == null));
                HedefiGuncelle("Lif", lifSonuc.BilinenLif, kullanici.GunlukLifHedefi, "g", lifSonuc.EksikKayit);
                HedefiGuncelle("Su", toplamSu, kullanici.GunlukSuHedefiMl, "ml");
                _raporVeriTarihi = tarih;
            }
            catch (Exception) { XtraMessageBox.Show("Günlük kayıtlar okunamadı. Veritabanını kontrol edin."); }
            finally
            {
                if (efektli && IsHandleCreated)
                {
                    _transitionManager.EndTransition();
                }
            }
        }

        // DevExpress'in mevcut GridControl yazdırma altyapısı kullanılır.
        // PDF, aktif profilin seçili gününe ait görüntülenen öğün tablosudur.
        private void GunlukPdfRaporuAl()
        {
            try
            {
                DateTime tarih = dtSeciliTarih.DateTime.Date;
                VerileriYenile(efektli: false);
                if (_raporVeriTarihi != tarih)
                {
                    XtraMessageBox.Show("Seçili günün kayıtları yenilenemedi. PDF oluşturulmadı.",
                        "PDF raporu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var dialog = new SaveFileDialog
                {
                    Title = "Günlük öğün raporunu PDF olarak kaydet",
                    Filter = "PDF Dosyası (*.pdf)|*.pdf",
                    DefaultExt = "pdf",
                    AddExtension = true,
                    OverwritePrompt = true,
                    CheckPathExists = true,
                    FileName = $"VitaCore_Ogun_Raporu_{tarih:yyyyMMdd}.pdf"
                };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                byte[] pdf;
                bool eskiAutoWidth = gridViewOgunler.OptionsPrint.AutoWidth;
                bool eskiPrintHeader = gridViewOgunler.OptionsPrint.PrintHeader;
                try
                {
                    gridViewOgunler.OptionsPrint.AutoWidth = true;
                    gridViewOgunler.OptionsPrint.PrintHeader = true;
                    // Önce bellekte üret: eksik yazdırma bağımlılığı veya hata, hedef dosyayı bozmasın.
                    using var akis = new System.IO.MemoryStream();
                    gridOgunler.ExportToPdf(akis);
                    pdf = akis.ToArray();
                }
                finally
                {
                    gridViewOgunler.OptionsPrint.AutoWidth = eskiAutoWidth;
                    gridViewOgunler.OptionsPrint.PrintHeader = eskiPrintHeader;
                }

                if (pdf.Length < 5 || System.Text.Encoding.ASCII.GetString(pdf, 0, 5) != "%PDF-")
                    throw new InvalidOperationException("Geçerli bir PDF dosyası üretilemedi. Yazdırma bileşenini kontrol edin.");

                // Dosya yalnızca kullanıcı kayıt konumunu seçtiğinde yazılır.
                System.IO.File.WriteAllBytes(dialog.FileName, pdf);
                XtraMessageBox.Show("Seçili günün öğün tablosu PDF olarak kaydedildi.",
                    "PDF raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                XtraMessageBox.Show("PDF oluşturulamadı. DevExpress yazdırma bileşenlerini ve dosya konumunu kontrol edin.",
                    "PDF raporu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HedefiGuncelle(string ad, double alinan, double hedef, string birim, int eksik = 0)
        {
            var satir = hedefSatirlari[ad];
            double yuzde = hedef > 0 ? alinan / hedef * 100 : 0;
            satir.Deger.Text = $"{ad}: {(eksik > 0 ? "≥ " : "")}{alinan:0.#} / {hedef:0.#} {birim}";
            satir.Cubuk.Position = (int)Math.Clamp(Math.Round(yuzde), 0, 100);
            satir.Durum.Appearance.ForeColor = eksik > 0 ? Color.DarkGoldenrod : Color.FromArgb(19, 78, 74);
            satir.Durum.Text = ad == "Kalori" ? "Yaklaşık bakım enerjisi referansı; kota değil" : hedef <= 0 ? "Hedef tanımlanmamış" : eksik > 0 ? $"%{yuzde:0} en az • {eksik} kayıt eksik; kalan belirsiz" :
                $"%{yuzde:0} • " + (alinan > hedef ? $"Referanstan fark: {alinan-hedef:0.#} {birim}" : alinan == hedef ? "Referans ile aynı" : $"Referansa fark: {hedef-alinan:0.#} {birim}");
        }

        private void BtnManuelOgun_Click(object? sender, EventArgs e)
        {
            try
            {
                if (lkpBesin.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen listeden bir besin seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = new AppDbContext();
                var kullanici = AktifKullaniciyiGetir(db);
                int besinId = Convert.ToInt32(lkpBesin.EditValue);
                var besin = db.Besinler.Find(besinId);
                if (besin == null) return;

                var kayit = new OgunKaydi
                {
                    KullaniciId = kullanici.Id,
                    BesinId = besin.Id,
                    Besin = besin,
                    OgunTipi = cmbOgunTipi.Text,
                    Gramaj = (double)spnGramaj.Value,
                    Tarih = dtSeciliTarih.DateTime.Date
                };
                kayit.KaloriHesapla();
                kayit.Besin = null;

                db.OgunKayitlari.Add(kayit);
                db.SaveChanges();
                VerileriYenile(efektli: true);
            }
            catch (Exception) { XtraMessageBox.Show("İşlem tamamlanamadı. Veritabanını ve kayıtları kontrol edin.", "Kayıt hatası"); }
        }

        private void BtnOgunSil_Click(object? sender, EventArgs e)
        {
            try
            {
                var idObj = gridViewOgunler.GetFocusedRowCellValue("Id");
                if (idObj == null) return;
                if (XtraMessageBox.Show("Seçili öğün silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                int id = Convert.ToInt32(idObj);
                using var db = new AppDbContext();
                var repo = new Repository<OgunKaydi>(db);
                if (!db.OgunKayitlari.Any(o => o.Id == id && o.KullaniciId == _aktifKullaniciId)) return;
                repo.Sil(id);
                VerileriYenile(efektli: true);
            }
            catch (Exception) { XtraMessageBox.Show("İşlem tamamlanamadı. Veritabanını ve kayıtları kontrol edin.", "Kayıt hatası"); }
        }

        private void BtnSuEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                var kullanici = AktifKullaniciyiGetir(db);
                db.AktiviteVeSuKayitlari.Add(new AktiviteVeSuKaydi
                {
                    KullaniciId = kullanici.Id,
                    Tarih = dtSeciliTarih.DateTime.Date,
                    IcilenSuMl = 250,
                    EgzersizAdi = "Su Tüketimi",
                    SureDakika = 0
                });
                db.SaveChanges();
                VerileriYenile(efektli: true);
            }
            catch (Exception) { XtraMessageBox.Show("İşlem tamamlanamadı. Veritabanını ve kayıtları kontrol edin.", "Kayıt hatası"); }
        }

        private void BtnEgzersizEkle_Click(object? sender, EventArgs e)
        {
            using var frm = new FormHareketKaydi(_aktifKullaniciId, dtSeciliTarih.DateTime.Date);
            frm.ShowDialog(this);
            VerileriYenile(efektli: true);
        }

        private void AiOgunleriKaydet(List<AyristirilmisOgunDto> liste, string kategori, DateTime tarih)
        {
            if (liste.Any(x => x == null || string.IsNullOrWhiteSpace(x.BesinAdi) || !double.IsFinite(x.Gramaj) || x.Gramaj <= 0 || x.Gramaj > 5000 ||
                new[] { x.Kalori, x.Protein, x.Karbonhidrat, x.Yag }.Any(v => !double.IsFinite(v) || v < 0)))
                throw new ArgumentException("AI geçersiz besin veya porsiyon döndürdü. Lütfen manuel kayıt yapınız.");
            using var db = new AppDbContext();
            using var tx = db.Database.BeginTransaction();
            foreach (var item in liste)
            {
                string ad = item.BesinAdi.Trim();
                var besin = db.Besinler.FirstOrDefault(b => b.Ad.ToLower() == ad.ToLower());
                double oran = 100 / item.Gramaj;
                double? lif = item.Lif is double l && double.IsFinite(l) && l >= 0 && l <= item.Gramaj ? Math.Round(l * oran, 1) : null;
                if (besin == null)
                {
                    if (item.Protein + item.Karbonhidrat + item.Yag > item.Gramaj * 1.05 || item.Kalori * oran > 1000)
                        throw new ArgumentException("AI besin değerleri tutarsız; kayıt yapılmadı.");
                    besin = new Besin { Ad = ad, Kategori = kategori, Kalori100g = Math.Round(item.Kalori * oran, 1),
                        Protein100g = Math.Round(item.Protein * oran, 1), Karbonhidrat100g = Math.Round(item.Karbonhidrat * oran, 1),
                        Yag100g = Math.Round(item.Yag * oran, 1), Lif100g = VitaCoreAI.Shared.Services.LifReferansi.Bul(ad) ?? lif };
                    db.Besinler.Add(besin); db.SaveChanges();
                }
                // Existing catalog values take precedence, avoiding conflicting kcal/macro totals.
                var kayit = new OgunKaydi { KullaniciId = _aktifKullaniciId, BesinId = besin.Id,
                    OgunTipi = new[] {"Sabah","Öğle","Akşam","Ara Öğün"}.Contains(item.OgunTipi) ? item.OgunTipi : "Ara Öğün",
                    Gramaj = item.Gramaj, Tarih = tarih };
                kayit.BesinDegerleriniSakla(besin);
                kayit.KaloriHesapla();
                db.OgunKayitlari.Add(kayit);
            }
            db.SaveChanges(); tx.Commit();
        }

        private void SeciliOgunuDuzenle()
        {
            var idObj = gridViewOgunler.GetFocusedRowCellValue("Id");
            if (idObj == null) { XtraMessageBox.Show("Önce bir öğün seçiniz."); return; }
            try
            {
                int id = Convert.ToInt32(idObj);
                using var db = new AppDbContext();
                var kayit = db.OgunKayitlari.FirstOrDefault(o => o.Id == id && o.KullaniciId == _aktifKullaniciId);
                if (kayit == null) return;
                var besin = db.Besinler.Find(kayit.BesinId);
                if (besin == null) return;
                using var dialog = new XtraForm { Text = "Öğün düzenle: " + besin.Ad, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(360, 210) };
                var miktar = new SpinEdit { Location = new Point(22, 42), Width = 310 };
                miktar.Properties.MinValue = 1; miktar.Properties.MaxValue = 5000; miktar.Value = (decimal)kayit.Gramaj;
                var tip = new ComboBoxEdit { Location = new Point(22, 103), Width = 310 };
                tip.Properties.Items.AddRange(new[] {"Sabah","Öğle","Akşam","Ara Öğün"}); tip.Properties.TextEditStyle = TextEditStyles.DisableTextEditor; tip.Text = kayit.OgunTipi;
                var kaydet = new SimpleButton { Text = "Kaydet", Location = new Point(22, 155), Width = 310, Height = 35, DialogResult = DialogResult.OK };
                dialog.Controls.AddRange(new Control[] { new LabelControl { Text = "Gramaj (g)", Location = new Point(22, 17) }, miktar, new LabelControl { Text = "Öğün tipi", Location = new Point(22, 80) }, tip, kaydet });
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                kayit.Gramaj = (double)miktar.Value; kayit.OgunTipi = tip.Text;
                kayit.KaloriHesapla();
                db.SaveChanges(); VerileriYenile();
            }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Öğün düzenlenemedi"); }
        }

        private void KameraAnalizAc()
        {
            using var frm = new FormKameraAnaliz();
            if (frm.ShowDialog() == DialogResult.OK && frm.TespitEdilenOgunler.Any())
            {
                try
                {
                    AiOgunleriKaydet(frm.TespitEdilenOgunler, "AI Kamera", dtSeciliTarih.DateTime.Date);
                }
                catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Kayıt hatası"); return; }
                BesinListesiniDoldur();
                VerileriYenile(efektli: true);
                XtraMessageBox.Show($"{frm.TespitEdilenOgunler.Count} adet besin kameradan tanınıp öğünlerinize eklendi! 📸✨",
                    "AI Vision Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnAiOgunEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAiOgun.Text))
            {
                XtraMessageBox.Show("Lütfen yediğiniz öğünü doğal bir cümleyle yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnAiOgunEkle.Enabled = false;
                btnAiOgunEkle.Text = "⏳ AI Analiz Ediyor...";

                DateTime tarih = dtSeciliTarih.DateTime.Date;
                List<AyristirilmisOgunDto> sonuclar = await _aiServisi.DogalDildenOgunAyristirAsync(txtAiOgun.Text.Trim());

                if (!sonuclar.Any())
                {
                    XtraMessageBox.Show("Metinden besin ayrıştırılamadı, lütfen daha açık yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string onizleme = string.Join("\n", sonuclar.Select(x => $"{x.BesinAdi}: {x.Gramaj:0.#} g (tahmini)"));
                if (XtraMessageBox.Show(onizleme + "\n\nBu tahmini kayıtlar eklensin mi?", "AI sonuç onayı", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                AiOgunleriKaydet(sonuclar, "AI Eklenen", tarih);
                txtAiOgun.Text = "";
                BesinListesiniDoldur();
                VerileriYenile(efektli: true);
                XtraMessageBox.Show($"{sonuclar.Count} adet besin yapay zeka tarafından ayrıştırılıp öğünlerinize eklendi! 🎉",
                    "AI Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"AI İşlem Hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAiOgunEkle.Enabled = true;
                btnAiOgunEkle.Text = "🤖 AI ile Analiz Et & Ekle";
            }
        }
    }
}
