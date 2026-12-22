using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Forms
{
    public partial class FormBesinler : XtraForm
    {
        private GridControl gridBesinler = new();
        private GridView gridViewBesinler = new();
        private TextEdit txtAd = new();
        private ComboBoxEdit cmbKategori = new();
        private SpinEdit spnKalori = new();
        private SpinEdit spnProtein = new();
        private TextEdit txtLif = new();
        private SpinEdit spnKarb = new();
        private SpinEdit spnYag = new();

        public FormBesinler()
        {
            Text = "Besin Kataloğu Yönetimi (100g Değerleri)";
            Size = new Size(1000, 650);
            MinimumSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterParent;

            ArayuzuOlustur();
            ListeyiYenile();
        }

        private void ArayuzuOlustur()
        {
            var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 125, Padding = new Padding(12) };
            Controls.Add(ustPanel);

            // Sol tarafta DevExpress GridControl
            gridBesinler.Dock = DockStyle.Fill;
            gridBesinler.MainView = gridViewBesinler;
            gridViewBesinler.OptionsBehavior.Editable = false;
            gridViewBesinler.OptionsView.ShowGroupPanel = false;
            gridViewBesinler.OptionsView.ShowAutoFilterRow = true;
            gridViewBesinler.OptionsView.EnableAppearanceEvenRow = true;
            gridViewBesinler.FocusedRowChanged += (s, e) => { if (gridViewBesinler.GetFocusedRow() is Besin b) { txtAd.Text = b.Ad; cmbKategori.Text = b.Kategori; spnKalori.Value = (decimal)b.Kalori100g; spnProtein.Value = (decimal)b.Protein100g; spnKarb.Value = (decimal)b.Karbonhidrat100g; spnYag.Value = (decimal)b.Yag100g; txtLif.Text = b.Lif100g?.ToString("0.##") ?? ""; } };
            Controls.Add(gridBesinler);
            gridBesinler.BringToFront();

            // Üst Ekleme/Silme Kontrolleri
            ustPanel.Controls.Add(new LabelControl { Text = "Besin Adı:", Location = new Point(15, 15) });
            txtAd.Location = new Point(15, 35); txtAd.Size = new Size(180, 24);
            ustPanel.Controls.Add(txtAd);

            ustPanel.Controls.Add(new LabelControl { Text = "Kategori:", Location = new Point(205, 15) });
            cmbKategori.Properties.Items.AddRange(new[] { "Kahvaltılık", "Ana Yemek", "Çorba", "Tahıl", "Meyve", "Salata", "Süt Ürünleri", "Kuruyemiş" });
            cmbKategori.Location = new Point(205, 35); cmbKategori.Size = new Size(130, 24);
            ustPanel.Controls.Add(cmbKategori);

            ustPanel.Controls.Add(new LabelControl { Text = "Kalori (100g):", Location = new Point(345, 15) });
            spnKalori.Properties.MaxValue = 2000; spnKalori.Location = new Point(345, 35); spnKalori.Size = new Size(85, 24);
            ustPanel.Controls.Add(spnKalori);

            ustPanel.Controls.Add(new LabelControl { Text = "Protein (g):", Location = new Point(440, 15) });
            spnProtein.Properties.MaxValue = 100; spnProtein.Location = new Point(440, 35); spnProtein.Size = new Size(75, 24);
            ustPanel.Controls.Add(spnProtein);

            ustPanel.Controls.Add(new LabelControl { Text = "Karb (g):", Location = new Point(525, 15) });
            spnKarb.Properties.MaxValue = 100; spnKarb.Location = new Point(525, 35); spnKarb.Size = new Size(75, 24);
            ustPanel.Controls.Add(spnKarb);

            ustPanel.Controls.Add(new LabelControl { Text = "Yağ (g):", Location = new Point(610, 15) });
            spnYag.Properties.MaxValue = 100; spnYag.Location = new Point(610, 35); spnYag.Size = new Size(75, 24);
            ustPanel.Controls.Add(spnYag);

            ustPanel.Controls.Add(new LabelControl { Text = "Lif (g/100g, boş = bilinmiyor):", Location = new Point(345, 67) });
            txtLif.Location = new Point(345, 90); txtLif.Size = new Size(170, 24); ustPanel.Controls.Add(txtLif);
            var btnEkle = new SimpleButton { Text = "Yeni Besin Ekle", Location = new Point(700, 32), Size = new Size(150, 30) };
            btnEkle.Click += BtnEkle_Click;
            ustPanel.Controls.Add(btnEkle);

            var btnSil = new SimpleButton { Text = "Seçili Besini Sil", Location = new Point(700, 72), Size = new Size(150, 30) };
            btnSil.Click += BtnSil_Click;
            ustPanel.Controls.Add(btnSil);
            var btnGuncelle = new SimpleButton { Text = "Seçili Besini Güncelle", Location = new Point(15, 72), Size = new Size(180, 30) };
            btnGuncelle.Click += (s, e) => {
                if (gridViewBesinler.GetFocusedRow() is not Besin b || string.IsNullOrWhiteSpace(txtAd.Text)) return;
                if (spnProtein.Value + spnKarb.Value + spnYag.Value > 100 || spnKalori.Value < 0 || spnProtein.Value < 0 || spnKarb.Value < 0 || spnYag.Value < 0) { XtraMessageBox.Show("100 g için geçerli besin değerleri giriniz."); return; }
                if (!LifOku(out var lif)) return;
                try {
                    using var db = new AppDbContext();
                    string ad = txtAd.Text.Trim();
                    if (db.Besinler.AsEnumerable().Any(x => x.Id != b.Id && string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase)))
                    { XtraMessageBox.Show("Bu isimde başka bir besin zaten var."); return; }
                    b.Ad = ad; b.Kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text;
                    b.Kalori100g = (double)spnKalori.Value; b.Protein100g = (double)spnProtein.Value; b.Karbonhidrat100g = (double)spnKarb.Value; b.Yag100g = (double)spnYag.Value; b.Lif100g = lif;
                    new Repository<Besin>(db).Guncelle(b); ListeyiYenile();
                } catch (Exception) { XtraMessageBox.Show("Besin güncellenemedi."); }
            };
            ustPanel.Controls.Add(btnGuncelle);
            var btnCsv = new SimpleButton { Text = "CSV dışa aktar", Location = new Point(205, 72), Size = new Size(130, 30) };
            btnCsv.Click += (s, e) => { using var dialog = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "besinler.csv" }; if (dialog.ShowDialog() == DialogResult.OK) { try { gridViewBesinler.ExportToCsv(dialog.FileName); } catch (Exception) { XtraMessageBox.Show("Dosya kaydedilemedi."); } } };
            ustPanel.Controls.Add(btnCsv);
        }

        private void ListeyiYenile()
        {
            using var db = new AppDbContext();
            var repo = new Repository<Besin>(db);
            gridBesinler.DataSource = repo.TumunuGetir();
            if (gridViewBesinler.Columns["OgunKayitlari"] != null)
                gridViewBesinler.Columns["OgunKayitlari"].Visible = false;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                XtraMessageBox.Show("Lütfen besin adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!LifOku(out var lif)) return;
            if (spnKalori.Value < 0 || spnProtein.Value < 0 || spnKarb.Value < 0 || spnYag.Value < 0 || spnProtein.Value + spnKarb.Value + spnYag.Value > 100)
            { XtraMessageBox.Show("100 g için geçerli besin değerleri giriniz."); return; }
            try
            {
            using var db = new AppDbContext();
            var repo = new Repository<Besin>(db);
            if (db.Besinler.AsEnumerable().Any(b => string.Equals(b.Ad, txtAd.Text.Trim(), StringComparison.CurrentCultureIgnoreCase))) { XtraMessageBox.Show("Bu besin zaten mevcut."); return; }
            repo.Ekle(new Besin
            {
                Ad = txtAd.Text.Trim(),
                Kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text,
                Kalori100g = (double)spnKalori.Value,
                Protein100g = (double)spnProtein.Value,
                Karbonhidrat100g = (double)spnKarb.Value,
                Yag100g = (double)spnYag.Value,
                Lif100g = lif
            });

            txtAd.Text = "";
            ListeyiYenile();
            XtraMessageBox.Show("Besin kataloğa eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception) { XtraMessageBox.Show("Besin kaydedilemedi. Veritabanını kontrol edin."); }
        }

        private bool LifOku(out double? lif)
        {
            lif = null;
            if (string.IsNullOrWhiteSpace(txtLif.Text)) return true;
            if (double.TryParse(txtLif.Text, out double deger) && double.IsFinite(deger) && deger >= 0 && deger <= 100) { lif = deger; return true; }
            XtraMessageBox.Show("Lif değeri 0–100 arasında olmalı veya boş bırakılmalıdır."); return false;
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (gridViewBesinler.GetFocusedRow() is not Besin secili) return;

            if (XtraMessageBox.Show("Seçili besin silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using var db = new AppDbContext();
                var repo = new Repository<Besin>(db);
                repo.Sil(secili.Id);
                ListeyiYenile();
            }
            catch
            {
                XtraMessageBox.Show("Bu besin geçmiş öğün kayıtlarında kullanıldığı için silinemez.", "Kısıtlama", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}