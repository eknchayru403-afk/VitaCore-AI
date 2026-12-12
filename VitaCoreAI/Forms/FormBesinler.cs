using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;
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
        private SpinEdit spnKarb = new();
        private SpinEdit spnYag = new();

        public FormBesinler()
        {
            Text = "Besin Kataloğu Yönetimi (100g Değerleri)";
            Size = new Size(880, 540);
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

            var btnEkle = new SimpleButton { Text = "Yeni Besin Ekle", Location = new Point(700, 32), Size = new Size(150, 30) };
            btnEkle.Click += BtnEkle_Click;
            ustPanel.Controls.Add(btnEkle);

            var btnSil = new SimpleButton { Text = "Seçili Besini Sil", Location = new Point(700, 72), Size = new Size(150, 30) };
            btnSil.Click += BtnSil_Click;
            ustPanel.Controls.Add(btnSil);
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

            using var db = new AppDbContext();
            var repo = new Repository<Besin>(db);
            repo.Ekle(new Besin
            {
                Ad = txtAd.Text.Trim(),
                Kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text,
                Kalori100g = (double)spnKalori.Value,
                Protein100g = (double)spnProtein.Value,
                Karbonhidrat100g = (double)spnKarb.Value,
                Yag100g = (double)spnYag.Value
            });

            txtAd.Text = "";
            ListeyiYenile();
            XtraMessageBox.Show("Besin kataloğa eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (gridViewBesinler.GetFocusedRow() is not Besin secili) return;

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