using DevExpress.Utils;
using DevExpress.Utils.Animation;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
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
    public partial class Form1 : RibbonForm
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

        private TextEdit txtEgzersiz = new();
        private SpinEdit spnEgzersizDk = new();

        private GridControl gridOgunler = new();
        private GridView gridViewOgunler = new();
        private ChartControl chartMakro = new();
        private PanelControl anaAlan = new();

        public Form1(int kullaniciId = 1)
        {
            _aktifKullaniciId = kullaniciId;
            InitializeComponent();
            Text = "🌿 VitaCore AI | Kişisel Sağlık, Beslenme & Yaşam Koçu";
            Size = new Size(1400, 850);
            MinimumSize = new Size(1220, 750);
            StartPosition = FormStartPosition.CenterScreen;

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
            return db.Kullanicilar.Find(_aktifKullaniciId) ?? db.Kullanicilar.First();
        }

        private void ModernArayuzuKur()
        {
            Controls.Clear();
            BackColor = Color.FromArgb(241, 245, 252);

            // 1. SOL RENKLİ & EMOJİLİ NAVİGASYON MENÜSÜ
            var solMenu = new AccordionControl
            {
                Dock = DockStyle.Left,
                Width = 250,
                ViewType = AccordionControlViewType.HamburgerMenu,
                BackColor = Color.FromArgb(20, 27, 45),
                ForeColor = Color.White,
                AllowItemSelection = true
            };
            Controls.Add(solMenu);

            // Gradyan Marka Başlığı
            var markaPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 82,
                BorderStyle = BorderStyles.NoBorder
            };
            markaPanel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(markaPanel.ClientRectangle,
                    Color.FromArgb(15, 23, 42), Color.FromArgb(49, 46, 129), 35f);
                e.Graphics.FillRectangle(brush, markaPanel.ClientRectangle);
            };
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "🌿 VITACORE AI",
                Location = new Point(20, 16),
                Appearance = { Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = Color.FromArgb(52, 211, 153), BackColor = Color.Transparent }
            });
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "✨ Akıllı Beslenme Ekosistemi",
                Location = new Point(22, 48),
                Appearance = { Font = new Font("Segoe UI", 8.8f), ForeColor = Color.FromArgb(199, 210, 254), BackColor = Color.Transparent }
            });
            solMenu.Controls.Add(markaPanel);

            var grupMenu = new AccordionControlElement { Text = "🚀 YÖNETİM PANELİ", Style = ElementStyle.Group, Expanded = true };
            grupMenu.Appearance.Normal.ForeColor = Color.FromArgb(148, 163, 184);
            grupMenu.Appearance.Normal.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            var itemDashboard = MenuElemaniOlustur("📊  Günlük Özet & Öğünler", (s, e) => VerileriYenile(efektli: true));
            var itemKamera = MenuElemaniOlustur("📸  Kamera ile Yemek Tanı", (s, e) => KameraAnalizAc());
            var itemAiAsistan = MenuElemaniOlustur("🤖  AI Diyetisyen & Tarifler", (s, e) =>
            {
                using var frm = new FormAiAsistan(dtSeciliTarih.DateTime.Date);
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
                using var frm = new FormProfil();
                if (frm.ShowDialog() == DialogResult.OK) VerileriYenile(efektli: true);
            });
            var itemExcel = MenuElemaniOlustur("📥  Excel Raporu Al (.xlsx)", (s, e) =>
            {
                using var sfd = new SaveFileDialog { Filter = "Excel Dosyası (*.xlsx)|*.xlsx", FileName = $"VitaCore_Rapor_{dtSeciliTarih.DateTime:yyyyMMdd}.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridOgunler.ExportToXlsx(sfd.FileName);
                    XtraMessageBox.Show("Günlük rapor Excel olarak kaydedildi! 🎉", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });

            grupMenu.Elements.AddRange(new[] { itemDashboard, itemKamera, itemAiAsistan, itemBesinler, itemProfil, itemExcel });
            solMenu.Elements.Add(grupMenu);

            // 2. ANA İÇERİK ALANI
            anaAlan.Dock = DockStyle.Fill;
            anaAlan.BorderStyle = BorderStyles.NoBorder;
            anaAlan.BackColor = Color.FromArgb(241, 245, 252);
            anaAlan.Padding = new Padding(20);
            Controls.Add(anaAlan);
            anaAlan.BringToFront();

            // Renkli Gradyan Üst Karşılama Şeridi
            var ustBanner = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 64,
                BorderStyle = BorderStyles.NoBorder
            };
            ustBanner.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(ustBanner.ClientRectangle,
                    Color.FromArgb(79, 70, 229), Color.FromArgb(14, 165, 233), 0f);
                e.Graphics.FillRectangle(brush, ustBanner.ClientRectangle);
            };
            anaAlan.Controls.Add(ustBanner);

            ustBanner.Controls.Add(new LabelControl
            {
                Text = "🌞 Günlük Beslenme, Makro ve Aktivite Takibi",
                Location = new Point(18, 17),
                Appearance = { Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent }
            });

            var tarihKutu = new PanelControl { Dock = DockStyle.Right, Width = 265, BorderStyle = BorderStyles.NoBorder, BackColor = Color.Transparent };
            tarihKutu.Controls.Add(new LabelControl
            {
                Text = "📅 Tarih:",
                Location = new Point(8, 20),
                Appearance = { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent }
            });
            dtSeciliTarih.DateTime = DateTime.Today;
            dtSeciliTarih.Location = new Point(78, 15);
            dtSeciliTarih.Size = new Size(172, 32);
            dtSeciliTarih.Properties.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dtSeciliTarih.EditValueChanged += (s, e) => VerileriYenile(efektli: true);
            tarihKutu.Controls.Add(dtSeciliTarih);
            ustBanner.Controls.Add(tarihKutu);

            // 3. RENKLİ PASTEL & GRADIENT VURGULU KPI KARTLARI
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
                Color.FromArgb(16, 185, 129), Color.FromArgb(236, 253, 245)), 0, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("💧 SU TÜKETİMİ", lblSuDeger, lblSuAlt,
                Color.FromArgb(14, 165, 233), Color.FromArgb(240, 249, 255)), 1, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("🥑 MAKRO & LİF HEDEFİ", lblAktiviteDeger, lblAktiviteAlt,
                Color.FromArgb(245, 158, 11), Color.FromArgb(255, 251, 235)), 2, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("⚖️ VÜCUT KİTLE İNDEKSİ", lblBmiDeger, lblBmiAlt,
                Color.FromArgb(139, 92, 246), Color.FromArgb(245, 243, 255)), 3, 0);

            // 4. AI AKILLI ÖĞÜN GİRİŞİ + KAMERA + RENKLİ BUTONLAR
            var islemKarti = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 152,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            anaAlan.Controls.Add(islemKarti);
            islemKarti.BringToFront();

            islemKarti.Controls.Add(new LabelControl
            {
                Text = "✨ Yapay Zeka ile Hızlı Öğün Ekle (Ne yediğinizi yazın veya kamerayla tabağı okutun):",
                Location = new Point(16, 12),
                Appearance = { Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), ForeColor = Color.FromArgb(79, 70, 229) }
            });

            txtAiOgun.Location = new Point(16, 38);
            txtAiOgun.Size = new Size(680, 32);
            txtAiOgun.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            txtAiOgun.Properties.NullValuePrompt = "Örn: Öğle yemeğinde 150g ızgara tavuk göğsü, 4 kaşık bulgur pilavı ve 1 kase yoğurt yedim...";
            islemKarti.Controls.Add(txtAiOgun);

            btnAiOgunEkle.Text = "🤖 AI ile Analiz Et & Ekle";
            btnAiOgunEkle.Location = new Point(706, 37);
            btnAiOgunEkle.Size = new Size(205, 34);
            btnAiOgunEkle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnAiOgunEkle.Appearance.BackColor = Color.FromArgb(79, 70, 229);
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
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), BackColor = Color.FromArgb(236, 72, 153), ForeColor = Color.White }
            };
            btnKameraAc.Appearance.Options.UseBackColor = true;
            btnKameraAc.Appearance.Options.UseForeColor = true;
            btnKameraAc.Click += (s, e) => KameraAnalizAc();
            islemKarti.Controls.Add(btnKameraAc);

            lkpBesin.Location = new Point(16, 92);
            lkpBesin.Size = new Size(210, 30);
            lkpBesin.Properties.DisplayMember = "Ad";
            lkpBesin.Properties.ValueMember = "Id";
            lkpBesin.Properties.NullText = "🥗 Katalogdan besin seç...";
            islemKarti.Controls.Add(lkpBesin);

            cmbOgunTipi.Properties.Items.AddRange(new[] { "Sabah", "Öğle", "Akşam", "Ara Öğün" });
            cmbOgunTipi.SelectedIndex = 0;
            cmbOgunTipi.Location = new Point(234, 92);
            cmbOgunTipi.Size = new Size(100, 30);
            islemKarti.Controls.Add(cmbOgunTipi);

            spnGramaj.Properties.MinValue = 5; spnGramaj.Properties.MaxValue = 2000; spnGramaj.Value = 100;
            spnGramaj.Location = new Point(342, 92);
            spnGramaj.Size = new Size(75, 30);
            islemKarti.Controls.Add(spnGramaj);

            var btnManuelEkle = new SimpleButton
            {
                Text = "➕ Öğün Ekle",
                Location = new Point(425, 91),
                Size = new Size(110, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White }
            };
            btnManuelEkle.Appearance.Options.UseBackColor = true;
            btnManuelEkle.Appearance.Options.UseForeColor = true;
            btnManuelEkle.Click += BtnManuelOgun_Click;
            islemKarti.Controls.Add(btnManuelEkle);

            var btnSu = new SimpleButton
            {
                Text = "💧 +250 ml Su",
                Location = new Point(545, 91),
                Size = new Size(115, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White }
            };
            btnSu.Appearance.Options.UseBackColor = true;
            btnSu.Appearance.Options.UseForeColor = true;
            btnSu.Click += BtnSuEkle_Click;
            islemKarti.Controls.Add(btnSu);

            txtEgzersiz.Text = "Tempolu Yürüyüş";
            txtEgzersiz.Location = new Point(670, 92);
            txtEgzersiz.Size = new Size(125, 30);
            islemKarti.Controls.Add(txtEgzersiz);

            spnEgzersizDk.Properties.MinValue = 5; spnEgzersizDk.Properties.MaxValue = 300; spnEgzersizDk.Value = 30;
            spnEgzersizDk.Location = new Point(802, 92);
            spnEgzersizDk.Size = new Size(65, 30);
            islemKarti.Controls.Add(spnEgzersizDk);

            var btnEgzersiz = new SimpleButton
            {
                Text = "🏃‍♀️ Egzersiz",
                Location = new Point(875, 91),
                Size = new Size(100, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White }
            };
            btnEgzersiz.Appearance.Options.UseBackColor = true;
            btnEgzersiz.Appearance.Options.UseForeColor = true;
            btnEgzersiz.Click += BtnEgzersizEkle_Click;
            islemKarti.Controls.Add(btnEgzersiz);

            var btnSil = new SimpleButton
            {
                Text = "🗑️ Sil",
                Location = new Point(983, 91),
                Size = new Size(122, 32),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.FromArgb(244, 63, 94), ForeColor = Color.White }
            };
            btnSil.Appearance.Options.UseBackColor = true;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Click += BtnOgunSil_Click;
            islemKarti.Controls.Add(btnSil);

            // 5. ALT BÖLÜM: RENKLİ GRIDCONTROL + CANLI DOUGHNUT CHART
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
            gridViewOgunler.OptionsView.EnableAppearanceEvenRow = true;
            gridViewOgunler.RowHeight = 34;
            gridViewOgunler.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridViewOgunler.Appearance.HeaderPanel.ForeColor = Color.FromArgb(49, 46, 129);
            gridViewOgunler.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 255);
            gridViewOgunler.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
            altTablo.Controls.Add(gridOgunler, 0, 0);

            chartMakro.Dock = DockStyle.Fill;
            chartMakro.BackColor = Color.White;
            chartMakro.PaletteName = "Pastel Kit";
            chartMakro.Legend.Visibility = DefaultBoolean.True;
            chartMakro.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartMakro.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartMakro.Titles.Add(new ChartTitle
            {
                Text = "🍩 Günlük Makro Besin Dağılımı",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                TextColor = Color.FromArgb(30, 41, 59)
            });
            altTablo.Controls.Add(chartMakro, 1, 0);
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
            el.Appearance.Hovered.BackColor = Color.FromArgb(55, 65, 110);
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
            altYazi.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
            kart.Controls.Add(altYazi);

            // Hover (Üzerine gelince renk canlanma) efekti
            EventHandler giris = (s, e) => kart.BackColor = Color.White;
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
                double yakilanKalori = aktiviteler.Sum(a => a.KaloriHesapla());
                double kalanKalori = kullanici.GunlukKaloriHedefi - makrolar.Kalori;

                lblKaloriDeger.Text = $"{makrolar.Kalori} / {kullanici.GunlukKaloriHedefi} kcal";
                lblKaloriAlt.Text = $"✨ Kalan: {kalanKalori} kcal | 🔥 Yakılan: {yakilanKalori} kcal";

                lblSuDeger.Text = $"{toplamSu} / {kullanici.GunlukSuHedefiMl} ml";
                lblSuAlt.Text = $"💦 Kalan Su İhtiyacı: {Math.Max(0, kullanici.GunlukSuHedefiMl - toplamSu)} ml";

                lblAktiviteDeger.Text = $"P:{kullanici.GunlukProteinHedefi}g | K:{kullanici.GunlukKarbonhidratHedefi}g";
                lblAktiviteAlt.Text = $"🥑 Yağ: {kullanici.GunlukYagHedefi}g | 🌾 Lif: {kullanici.GunlukLifHedefi}g";

                lblBmiDeger.Text = $"{kullanici.BmiHesapla()} BMI";
                lblBmiAlt.Text = $"👤 {kullanici.AdSoyad} ({kullanici.Hedef})";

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
                    Besin = o.Besin?.Ad ?? "-",
                    Kategori = o.Besin?.Kategori ?? "-",
                    Gramaj = $"{o.Gramaj} g",
                    Kalori = $"🔥 {o.ToplamKalori} kcal",
                    Protein = o.Besin != null ? $"{Math.Round(o.Besin.Protein100g * o.Gramaj / 100.0, 1)} g" : "0 g",
                    Karb = o.Besin != null ? $"{Math.Round(o.Besin.Karbonhidrat100g * o.Gramaj / 100.0, 1)} g" : "0 g",
                    Yağ = o.Besin != null ? $"{Math.Round(o.Besin.Yag100g * o.Gramaj / 100.0, 1)} g" : "0 g"
                }).ToList();

                if (gridViewOgunler.Columns["Id"] != null)
                    gridViewOgunler.Columns["Id"].Visible = false;

                GrafigiGuncelle(makrolar.Protein, makrolar.Karb, makrolar.Yag);
            }
            finally
            {
                if (efektli && IsHandleCreated)
                {
                    _transitionManager.EndTransition();
                }
            }
        }

        private void GrafigiGuncelle(double protein, double karb, double yag)
        {
            chartMakro.Series.Clear();
            var seri = new Series("Makrolar", ViewType.Doughnut);

            var pProtein = new SeriesPoint("🥩 Protein", protein > 0 ? protein : 1) { Color = Color.FromArgb(16, 185, 129) };
            var pKarb = new SeriesPoint("🌾 Karbonhidrat", karb > 0 ? karb : 1) { Color = Color.FromArgb(59, 130, 246) };
            var pYag = new SeriesPoint("🥑 Yağ", yag > 0 ? yag : 1) { Color = Color.FromArgb(245, 158, 11) };

            seri.Points.AddRange(new[] { pProtein, pKarb, pYag });
            seri.Label.TextPattern = "{A}: {VP:P0}";

            if (seri.View is DoughnutSeriesView view)
            {
                view.HoleRadiusPercent = 55;
            }

            chartMakro.Series.Add(seri);
        }

        private void BtnManuelOgun_Click(object? sender, EventArgs e)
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

        private void BtnOgunSil_Click(object? sender, EventArgs e)
        {
            var idObj = gridViewOgunler.GetFocusedRowCellValue("Id");
            if (idObj == null) return;

            int id = Convert.ToInt32(idObj);
            using var db = new AppDbContext();
            var repo = new Repository<OgunKaydi>(db);
            repo.Sil(id);
            VerileriYenile(efektli: true);
        }

        private void BtnSuEkle_Click(object? sender, EventArgs e)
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

        private void BtnEgzersizEkle_Click(object? sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var kullanici = AktifKullaniciyiGetir(db);
            db.AktiviteVeSuKayitlari.Add(new AktiviteVeSuKaydi
            {
                KullaniciId = kullanici.Id,
                Tarih = dtSeciliTarih.DateTime.Date,
                IcilenSuMl = 0,
                EgzersizAdi = string.IsNullOrWhiteSpace(txtEgzersiz.Text) ? "Egzersiz" : txtEgzersiz.Text.Trim(),
                SureDakika = (int)spnEgzersizDk.Value,
                DakikaBasiKalori = 6.5
            });
            db.SaveChanges();
            VerileriYenile(efektli: true);
            XtraMessageBox.Show("Egzersiz kaydı başarıyla eklendi! 🏃‍♀️🔥", "Harika!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void KameraAnalizAc()
        {
            using var frm = new FormKameraAnaliz();
            if (frm.ShowDialog() == DialogResult.OK && frm.TespitEdilenOgunler.Any())
            {
                using var db = new AppDbContext();
                var kullanici = AktifKullaniciyiGetir(db);

                foreach (var item in frm.TespitEdilenOgunler)
                {
                    var mevcutBesin = db.Besinler.FirstOrDefault(b => b.Ad.ToLower() == item.BesinAdi.ToLower());
                    if (mevcutBesin == null)
                    {
                        double oran = item.Gramaj > 0 ? (100.0 / item.Gramaj) : 1.0;
                        mevcutBesin = new Besin
                        {
                            Ad = item.BesinAdi,
                            Kategori = "AI Kamera",
                            Kalori100g = Math.Round(item.Kalori * oran, 1),
                            Protein100g = Math.Round(item.Protein * oran, 1),
                            Karbonhidrat100g = Math.Round(item.Karbonhidrat * oran, 1),
                            Yag100g = Math.Round(item.Yag * oran, 1)
                        };
                        db.Besinler.Add(mevcutBesin);
                        db.SaveChanges();
                    }

                    db.OgunKayitlari.Add(new OgunKaydi
                    {
                        KullaniciId = kullanici.Id,
                        BesinId = mevcutBesin.Id,
                        OgunTipi = item.OgunTipi,
                        Gramaj = item.Gramaj,
                        ToplamKalori = item.Kalori,
                        Tarih = dtSeciliTarih.DateTime.Date
                    });
                }

                db.SaveChanges();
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

                List<AyristirilmisOgunDto> sonuclar = await _aiServisi.DogalDildenOgunAyristirAsync(txtAiOgun.Text.Trim());

                if (!sonuclar.Any())
                {
                    XtraMessageBox.Show("Metinden besin ayrıştırılamadı, lütfen daha açık yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var db = new AppDbContext();
                var kullanici = AktifKullaniciyiGetir(db);

                foreach (var item in sonuclar)
                {
                    var mevcutBesin = db.Besinler.FirstOrDefault(b => b.Ad.ToLower() == item.BesinAdi.ToLower());
                    if (mevcutBesin == null)
                    {
                        double oran = item.Gramaj > 0 ? (100.0 / item.Gramaj) : 1.0;
                        mevcutBesin = new Besin
                        {
                            Ad = item.BesinAdi,
                            Kategori = "AI Eklenen",
                            Kalori100g = Math.Round(item.Kalori * oran, 1),
                            Protein100g = Math.Round(item.Protein * oran, 1),
                            Karbonhidrat100g = Math.Round(item.Karbonhidrat * oran, 1),
                            Yag100g = Math.Round(item.Yag * oran, 1)
                        };
                        db.Besinler.Add(mevcutBesin);
                        db.SaveChanges();
                    }

                    db.OgunKayitlari.Add(new OgunKaydi
                    {
                        KullaniciId = kullanici.Id,
                        BesinId = mevcutBesin.Id,
                        OgunTipi = item.OgunTipi,
                        Gramaj = item.Gramaj,
                        ToplamKalori = item.Kalori,
                        Tarih = dtSeciliTarih.DateTime.Date
                    });
                }

                db.SaveChanges();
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