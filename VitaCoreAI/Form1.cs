using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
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

        public Form1(int kullaniciId = 1)
        {
            _aktifKullaniciId = kullaniciId;
            InitializeComponent();
            Text = "VitaCore AI | Akıllı Beslenme ve Sağlıklı Yaşam Yönetim Platformu";
            Size = new Size(1380, 840);
            MinimumSize = new Size(1200, 740);
            StartPosition = FormStartPosition.CenterScreen;

            ModernArayuzuKur();
            BesinListesiniDoldur();
            VerileriYenile();
        }

        private Kullanici AktifKullaniciyiGetir(AppDbContext db)
        {
            return db.Kullanicilar.Find(_aktifKullaniciId) ?? db.Kullanicilar.First();
        }

        private void ModernArayuzuKur()
        {
            Controls.Clear();
            BackColor = Color.FromArgb(244, 246, 250);

            // 1. SOL MODERN NAVİGASYON MENÜSÜ
            var solMenu = new AccordionControl
            {
                Dock = DockStyle.Left,
                Width = 235,
                ViewType = AccordionControlViewType.HamburgerMenu,
                BackColor = Color.FromArgb(24, 32, 48),
                ForeColor = Color.White,
                AllowItemSelection = true
            };
            Controls.Add(solMenu);

            var markaPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 72,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                BackColor = Color.FromArgb(18, 25, 38)
            };
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "VITACORE AI",
                Location = new Point(22, 16),
                Appearance = { Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(56, 189, 248) }
            });
            markaPanel.Controls.Add(new LabelControl
            {
                Text = "Sağlıklı Yaşam Asistanı",
                Location = new Point(23, 44),
                Appearance = { Font = new Font("Segoe UI", 8.5f), ForeColor = Color.LightSteelBlue }
            });
            solMenu.Controls.Add(markaPanel);

            var grupMenu = new AccordionControlElement { Text = "YÖNETİM PANELİ", Style = ElementStyle.Group, Expanded = true };
            grupMenu.Appearance.Normal.ForeColor = Color.LightGray;
            grupMenu.Appearance.Normal.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            var itemDashboard = MenuElemaniOlustur("Günlük Özet & Öğünler", (s, e) => VerileriYenile());
            var itemAiAsistan = MenuElemaniOlustur("AI Diyetisyen & Tarifler", (s, e) =>
            {
                using var frm = new FormAiAsistan(dtSeciliTarih.DateTime.Date);
                frm.ShowDialog();
            });
            var itemBesinler = MenuElemaniOlustur("Besin Kataloğu (CRUD)", (s, e) =>
            {
                using var frm = new FormBesinler();
                frm.ShowDialog();
                BesinListesiniDoldur();
                VerileriYenile();
            });
            var itemProfil = MenuElemaniOlustur("Profil & Kalori Hedefi", (s, e) =>
            {
                using var frm = new FormProfil();
                if (frm.ShowDialog() == DialogResult.OK) VerileriYenile();
            });
            var itemExcel = MenuElemaniOlustur("Excel Raporu Al (.xlsx)", (s, e) =>
            {
                using var sfd = new SaveFileDialog { Filter = "Excel Dosyası (*.xlsx)|*.xlsx", FileName = $"VitaCore_Rapor_{dtSeciliTarih.DateTime:yyyyMMdd}.xlsx" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridOgunler.ExportToXlsx(sfd.FileName);
                    XtraMessageBox.Show("Günlük rapor Excel olarak kaydedildi.", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });

            grupMenu.Elements.AddRange(new[] { itemDashboard, itemAiAsistan, itemBesinler, itemProfil, itemExcel });
            solMenu.Elements.Add(grupMenu);

            // 2. ANA İÇERİK ALANI
            var anaAlan = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                BackColor = Color.FromArgb(244, 246, 250),
                Padding = new Padding(18)
            };
            Controls.Add(anaAlan);
            anaAlan.BringToFront();

            // Üst Başlık ve Tarih Seçici
            var ustHeader = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 52,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                BackColor = Color.Transparent
            };
            anaAlan.Controls.Add(ustHeader);

            ustHeader.Controls.Add(new LabelControl
            {
                Text = "Günlük Beslenme ve Sağlık Özeti",
                Location = new Point(0, 8),
                Appearance = { Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) }
            });

            var tarihKutu = new PanelControl { Dock = DockStyle.Right, Width = 240, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.Transparent };
            tarihKutu.Controls.Add(new LabelControl
            {
                Text = "Tarih:",
                Location = new Point(10, 14),
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) }
            });
            dtSeciliTarih.DateTime = DateTime.Today;
            dtSeciliTarih.Location = new Point(58, 9);
            dtSeciliTarih.Size = new Size(175, 30);
            dtSeciliTarih.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            dtSeciliTarih.EditValueChanged += (s, e) => VerileriYenile();
            tarihKutu.Controls.Add(dtSeciliTarih);
            ustHeader.Controls.Add(tarihKutu);

            // 3. KPI ÖZET KARTLARI
            var kpiTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 105,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 8, 0, 8)
            };
            for (int i = 0; i < 4; i++) kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            anaAlan.Controls.Add(kpiTablo);
            kpiTablo.BringToFront();

            kpiTablo.Controls.Add(ModernKpiKarti("ALINAN KALORİ", lblKaloriDeger, lblKaloriAlt, Color.FromArgb(16, 185, 129)), 0, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("SU TÜKETİMİ", lblSuDeger, lblSuAlt, Color.FromArgb(14, 165, 233)), 1, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("KİŞİSEL MAKRO & LİF HEDEFİ", lblAktiviteDeger, lblAktiviteAlt, Color.FromArgb(245, 158, 11)), 2, 0);
            kpiTablo.Controls.Add(ModernKpiKarti("VÜCUT KİTLE İNDEKSİ", lblBmiDeger, lblBmiAlt, Color.FromArgb(99, 102, 241)), 3, 0);

            // 4. AI AKILLI ÖĞÜN GİRİŞİ + MANUEL KAYIT KARTI
            var islemKarti = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 148,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            anaAlan.Controls.Add(islemKarti);
            islemKarti.BringToFront();

            islemKarti.Controls.Add(new LabelControl
            {
                Text = "✨ Yapay Zeka ile Hızlı Öğün Ekle (Ne yediğinizi doğal dille yazın):",
                Location = new Point(16, 12),
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(79, 70, 229) }
            });

            txtAiOgun.Location = new Point(16, 36);
            txtAiOgun.Size = new Size(840, 32);
            txtAiOgun.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            txtAiOgun.Properties.NullValuePrompt = "Örn: Öğle yemeğinde 150g ızgara tavuk göğsü, 4 kaşık bulgur pilavı ve 1 kase yoğurt yedim...";
            islemKarti.Controls.Add(txtAiOgun);

            btnAiOgunEkle.Text = "AI ile Analiz Et & Ekle";
            btnAiOgunEkle.Location = new Point(868, 35);
            btnAiOgunEkle.Size = new Size(210, 34);
            btnAiOgunEkle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnAiOgunEkle.Appearance.BackColor = Color.FromArgb(79, 70, 229);
            btnAiOgunEkle.Appearance.ForeColor = Color.White;
            btnAiOgunEkle.Appearance.Options.UseBackColor = true;
            btnAiOgunEkle.Appearance.Options.UseForeColor = true;
            btnAiOgunEkle.Click += BtnAiOgunEkle_Click;
            islemKarti.Controls.Add(btnAiOgunEkle);

            lkpBesin.Location = new Point(16, 88);
            lkpBesin.Size = new Size(210, 30);
            lkpBesin.Properties.DisplayMember = "Ad";
            lkpBesin.Properties.ValueMember = "Id";
            lkpBesin.Properties.NullText = "Katalogdan besin seç...";
            islemKarti.Controls.Add(lkpBesin);

            cmbOgunTipi.Properties.Items.AddRange(new[] { "Sabah", "Öğle", "Akşam", "Ara Öğün" });
            cmbOgunTipi.SelectedIndex = 0;
            cmbOgunTipi.Location = new Point(234, 88);
            cmbOgunTipi.Size = new Size(100, 30);
            islemKarti.Controls.Add(cmbOgunTipi);

            spnGramaj.Properties.MinValue = 5; spnGramaj.Properties.MaxValue = 2000; spnGramaj.Value = 100;
            spnGramaj.Location = new Point(342, 88);
            spnGramaj.Size = new Size(75, 30);
            islemKarti.Controls.Add(spnGramaj);

            var btnManuelEkle = new SimpleButton { Text = "+ Öğün Ekle", Location = new Point(425, 87), Size = new Size(105, 32) };
            btnManuelEkle.Click += BtnManuelOgun_Click;
            islemKarti.Controls.Add(btnManuelEkle);

            var btnSu = new SimpleButton { Text = "+250 ml Su", Location = new Point(545, 87), Size = new Size(105, 32) };
            btnSu.Appearance.ForeColor = Color.FromArgb(2, 132, 199);
            btnSu.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSu.Appearance.Options.UseForeColor = true;
            btnSu.Click += BtnSuEkle_Click;
            islemKarti.Controls.Add(btnSu);

            txtEgzersiz.Text = "Yürüyüş";
            txtEgzersiz.Location = new Point(665, 88);
            txtEgzersiz.Size = new Size(130, 30);
            islemKarti.Controls.Add(txtEgzersiz);

            spnEgzersizDk.Properties.MinValue = 5; spnEgzersizDk.Properties.MaxValue = 300; spnEgzersizDk.Value = 30;
            spnEgzersizDk.Location = new Point(802, 88);
            spnEgzersizDk.Size = new Size(65, 30);
            islemKarti.Controls.Add(spnEgzersizDk);

            var btnEgzersiz = new SimpleButton { Text = "+ Egzersiz", Location = new Point(875, 87), Size = new Size(95, 32) };
            btnEgzersiz.Click += BtnEgzersizEkle_Click;
            islemKarti.Controls.Add(btnEgzersiz);

            var btnSil = new SimpleButton { Text = "Seçili Öğünü Sil", Location = new Point(978, 87), Size = new Size(115, 32) };
            btnSil.Appearance.ForeColor = Color.Crimson;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Click += BtnOgunSil_Click;
            islemKarti.Controls.Add(btnSil);

            // 5. ALT BÖLÜM: GRIDCONTROL + MODERN DOUGHNUT CHART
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
            gridViewOgunler.RowHeight = 32;
            gridViewOgunler.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridViewOgunler.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
            altTablo.Controls.Add(gridOgunler, 0, 0);

            chartMakro.Dock = DockStyle.Fill;
            chartMakro.BackColor = Color.White;
            chartMakro.Legend.Visibility = DefaultBoolean.True;
            chartMakro.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartMakro.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            chartMakro.Titles.Add(new ChartTitle
            {
                Text = "Makro Besin Dağılımı",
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
            el.Appearance.Hovered.BackColor = Color.FromArgb(51, 65, 85);
            el.Appearance.Hovered.ForeColor = Color.White;
            el.Click += tiklama;
            return el;
        }

        private PanelControl ModernKpiKarti(string baslik, LabelControl anaDeger, LabelControl altYazi, Color vurguRenk)
        {
            var kart = new PanelControl
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(4),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
            };

            var serit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = vurguRenk };
            kart.Controls.Add(serit);

            var lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(16, 10),
                Appearance = { Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139) }
            };
            kart.Controls.Add(lblBaslik);

            anaDeger.Location = new Point(16, 30);
            anaDeger.Appearance.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            anaDeger.Appearance.ForeColor = Color.FromArgb(15, 23, 42);
            kart.Controls.Add(anaDeger);

            altYazi.Location = new Point(16, 62);
            altYazi.Appearance.Font = new Font("Segoe UI", 8.2f);
            altYazi.Appearance.ForeColor = vurguRenk;
            kart.Controls.Add(altYazi);

            return kart;
        }

        private void BesinListesiniDoldur()
        {
            using var db = new AppDbContext();
            lkpBesin.Properties.DataSource = db.Besinler.OrderBy(b => b.Ad).ToList();
        }

        private void VerileriYenile()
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
            lblKaloriAlt.Text = $"Kalan: {kalanKalori} kcal | Yakılan: {yakilanKalori} kcal";

            lblSuDeger.Text = $"{toplamSu} / {kullanici.GunlukSuHedefiMl} ml";
            lblSuAlt.Text = $"Kalan Su: {Math.Max(0, kullanici.GunlukSuHedefiMl - toplamSu)} ml";

            lblAktiviteDeger.Text = $"P:{kullanici.GunlukProteinHedefi}g | K:{kullanici.GunlukKarbonhidratHedefi}g";
            lblAktiviteAlt.Text = $"Yağ: {kullanici.GunlukYagHedefi}g | Lif İhtiyacı: {kullanici.GunlukLifHedefi}g";

            lblBmiDeger.Text = $"{kullanici.BmiHesapla()} BMI";
            lblBmiAlt.Text = $"{kullanici.AdSoyad} ({kullanici.Hedef})";

            gridOgunler.DataSource = ogunler.Select(o => new
            {
                o.Id,
                Öğün = o.OgunTipi,
                Besin = o.Besin?.Ad ?? "-",
                Kategori = o.Besin?.Kategori ?? "-",
                Gramaj = $"{o.Gramaj} g",
                Kalori = $"{o.ToplamKalori} kcal",
                Protein = o.Besin != null ? $"{Math.Round(o.Besin.Protein100g * o.Gramaj / 100.0, 1)} g" : "0 g",
                Karb = o.Besin != null ? $"{Math.Round(o.Besin.Karbonhidrat100g * o.Gramaj / 100.0, 1)} g" : "0 g",
                Yağ = o.Besin != null ? $"{Math.Round(o.Besin.Yag100g * o.Gramaj / 100.0, 1)} g" : "0 g"
            }).ToList();

            if (gridViewOgunler.Columns["Id"] != null)
                gridViewOgunler.Columns["Id"].Visible = false;

            GrafigiGuncelle(makrolar.Protein, makrolar.Karb, makrolar.Yag);
        }

        private void GrafigiGuncelle(double protein, double karb, double yag)
        {
            chartMakro.Series.Clear();
            var seri = new Series("Makrolar", ViewType.Doughnut);
            seri.Points.Add(new SeriesPoint("Protein", protein > 0 ? protein : 1));
            seri.Points.Add(new SeriesPoint("Karbonhidrat", karb > 0 ? karb : 1));
            seri.Points.Add(new SeriesPoint("Yağ", yag > 0 ? yag : 1));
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
            VerileriYenile();
        }

        private void BtnOgunSil_Click(object? sender, EventArgs e)
        {
            var idObj = gridViewOgunler.GetFocusedRowCellValue("Id");
            if (idObj == null) return;

            int id = Convert.ToInt32(idObj);
            using var db = new AppDbContext();
            var repo = new Repository<OgunKaydi>(db);
            repo.Sil(id);
            VerileriYenile();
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
            VerileriYenile();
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
            VerileriYenile();
            XtraMessageBox.Show("Egzersiz kaydı eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                btnAiOgunEkle.Text = "AI Analiz Ediyor...";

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
                VerileriYenile();
                XtraMessageBox.Show($"{sonuclar.Count} adet besin yapay zeka tarafından ayrıştırılıp öğünlerinize eklendi!",
                    "AI Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"AI İşlem Hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAiOgunEkle.Enabled = true;
                btnAiOgunEkle.Text = "AI ile Analiz Et & Ekle";
            }
        }
    }
}