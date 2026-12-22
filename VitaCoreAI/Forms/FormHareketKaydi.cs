using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;
using VitaCoreAI.Shared.Services;

namespace VitaCoreAI.Forms
{
    // Her işlem aynı profil ve tarih ile sınırlıdır.
    public sealed class FormHareketKaydi : XtraForm
    {
        private readonly int _kullaniciId;
        private readonly DateTime _tarih;
        private readonly System.Windows.Forms.ComboBox cmbTur = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private readonly System.Windows.Forms.ComboBox cmbTempo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, DisplayMember = nameof(AktiviteTanimi.Yogunluk) };
        private readonly TextBox txtDiger = new() { Dock = DockStyle.Fill, MaxLength = 100, Enabled = false };
        private readonly NumericUpDown numSure = new() { Minimum = 1, Maximum = 300, Value = 30, Dock = DockStyle.Fill };
        private readonly NumericUpDown numAdim = new() { Minimum = 0, Maximum = 100000, ThousandsSeparator = true, Dock = DockStyle.Fill };
        private readonly NumericUpDown numSu = new() { Minimum = 1, Maximum = 5000, Value = 250, Increment = 50, Dock = DockStyle.Fill };
        private readonly GridControl grid = new() { Dock = DockStyle.Fill };
        private readonly GridView view = new();
        private readonly Label lblDurum = new() { Dock = DockStyle.Fill, ForeColor = Color.DarkSlateGray, TextAlign = ContentAlignment.MiddleLeft };

        public FormHareketKaydi(int kullaniciId, DateTime tarih)
        {
            _kullaniciId = kullaniciId;
            _tarih = tarih.Date;
            Text = "VitaCore AI | Hareket, adım ve su";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(950, 650);
            MinimumSize = new Size(860, 600);
            Font = new Font("Segoe UI", 10f);
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 5 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 242));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            Controls.Add(root);
            root.Controls.Add(new Label { Text = $"Kayıt günü: {_tarih:dd.MM.yyyy}", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 15f, FontStyle.Bold) }, 0, 0);

            var kolonlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            kolonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            kolonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            root.Controls.Add(kolonlar, 0, 1);

            var egzersiz = new GroupBox { Text = "Egzersiz ekle", Dock = DockStyle.Fill, Padding = new Padding(10) };
            kolonlar.Controls.Add(egzersiz, 0, 0);
            var sol = AlanTablosu(5);
            egzersiz.Controls.Add(sol);
            AlanEkle(sol, 0, "Aktivite türü", cmbTur);
            AlanEkle(sol, 1, "Tempo / yoğunluk", cmbTempo);
            AlanEkle(sol, 2, "Diğer aktivite adı", txtDiger);
            AlanEkle(sol, 3, "Süre (dakika)", numSure);
            var btnEgzersiz = Buton("Egzersiz kaydet", () => Kaydet(EgzersizEkle));
            sol.Controls.Add(btnEgzersiz, 1, 4);
            cmbTur.Items.AddRange(AktiviteHesaplayici.Turler.Select(t => t.Tur).Distinct().Cast<object>().ToArray());
            cmbTur.SelectedIndexChanged += (_, _) => TempoDoldur();

            var diger = new GroupBox { Text = "Su ve günlük adım", Dock = DockStyle.Fill, Padding = new Padding(10) };
            kolonlar.Controls.Add(diger, 1, 0);
            var sag = AlanTablosu(5);
            diger.Controls.Add(sag);
            AlanEkle(sag, 0, "Günlük toplam adım", numAdim);
            sag.Controls.Add(Buton("Adım güncelle", () => Kaydet(AdimGuncelle)), 1, 1);
            AlanEkle(sag, 2, "Su (ml)", numSu);
            sag.Controls.Add(Buton("Su kaydet", () => Kaydet(SuEkle)), 1, 3);
            var not = new Label { Text = "Adımdan tek başına enerji hesaplanmaz.", Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
            sag.Controls.Add(not, 0, 4); sag.SetColumnSpan(not, 2);

            var baslik = new Label { Text = "Seçili günün geçmişi • Brüt enerji tahmini, ölçüm değildir", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(baslik, 0, 2);
            grid.MainView = view;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.EnableAppearanceEvenRow = true;
            root.Controls.Add(grid, 0, 3);

            var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            alt.Controls.Add(lblDurum, 0, 0);
            alt.Controls.Add(Buton("Seçili kaydı sil", Sil), 1, 0);
            alt.Controls.Add(Buton("Kapat", Close), 2, 0);
            root.Controls.Add(alt, 0, 4);
            try { Yenile(); }
            catch (Exception) { lblDurum.Text = "Kayıtlar okunamadı. Veritabanını kontrol edin."; }
        }

        private static TableLayoutPanel AlanTablosu(int satir)
        {
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = satir, Padding = new Padding(3) };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            for (int i = 0; i < satir; i++) p.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / satir));
            return p;
        }
        private static void AlanEkle(TableLayoutPanel p, int satir, string ad, Control alan)
        {
            p.Controls.Add(new Label { Text = ad, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, satir);
            alan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            p.Controls.Add(alan, 1, satir);
        }
        private static SimpleButton Buton(string ad, Action tikla)
        {
            var b = new SimpleButton { Text = ad, Dock = DockStyle.Fill, Margin = new Padding(4, 5, 4, 5) };
            b.Click += (_, _) => tikla(); return b;
        }
        private void TempoDoldur()
        {
            cmbTempo.Items.Clear();
            string tur = cmbTur.SelectedItem as string ?? "";
            cmbTempo.Items.AddRange(AktiviteHesaplayici.Turler.Where(t => t.Tur == tur).Cast<object>().ToArray());
            txtDiger.Enabled = tur == "Diğer";
            if (!txtDiger.Enabled) txtDiger.Clear();
            cmbTempo.SelectedIndex = -1;
        }
        private void Kaydet(Action<AppDbContext> islem)
        {
            try
            {
                using var db = new AppDbContext();
                if (db.Kullanicilar.Find(_kullaniciId) == null) throw new InvalidOperationException("Profil bulunamadı.");
                islem(db);
                db.SaveChanges();
                Yenile();
                lblDurum.Text = "Kayıt güncellendi.";
            }
            catch (ArgumentException ex) { XtraMessageBox.Show(ex.Message, "Alanları kontrol edin"); }
            catch (Exception) { XtraMessageBox.Show("İşlem tamamlanamadı. Kayıtları kontrol edin.", "Kayıt hatası"); }
        }
        private void EgzersizEkle(AppDbContext db)
        {
            if (cmbTempo.SelectedItem is not AktiviteTanimi tanim) throw new ArgumentException("Aktivite ve temposunu seçin.");
            if (tanim.Kod == "diger" && string.IsNullOrWhiteSpace(txtDiger.Text)) throw new ArgumentException("Aktivite adını yazın.");
            var k = db.Kullanicilar.Find(_kullaniciId)!;
            int dakika = (int)numSure.Value;
            db.AktiviteVeSuKayitlari.Add(new AktiviteVeSuKaydi
            {
                KullaniciId = _kullaniciId, Tarih = _tarih, EgzersizAdi = tanim.Kod == "diger" ? txtDiger.Text.Trim() : tanim.Tur,
                SureDakika = dakika, AktiviteKodu = tanim.Kod, Yogunluk = tanim.Yogunluk, Met = tanim.Met,
                TahminiEnerjiKcal = AktiviteHesaplayici.EnerjiTahmini(tanim, k.Yas, k.KiloKg, dakika)
            });
        }
        private void AdimGuncelle(AppDbContext db)
        {
            var eski = db.AktiviteVeSuKayitlari.Where(a => a.KullaniciId == _kullaniciId && a.Tarih.Date == _tarih && a.AdimSayisi != null).OrderByDescending(a => a.Id).ToList();
            var kayit = eski.FirstOrDefault();
            if (kayit == null)
            {
                kayit = new AktiviteVeSuKaydi { KullaniciId = _kullaniciId, Tarih = _tarih, EgzersizAdi = "Günlük adım" };
                db.AktiviteVeSuKayitlari.Add(kayit);
            }
            kayit.AdimSayisi = (int)numAdim.Value;
            if (eski.Count > 1) db.AktiviteVeSuKayitlari.RemoveRange(eski.Skip(1));
        }
        private void SuEkle(AppDbContext db)
        {
            db.AktiviteVeSuKayitlari.Add(new AktiviteVeSuKaydi { KullaniciId = _kullaniciId, Tarih = _tarih, EgzersizAdi = "Su", IcilenSuMl = (double)numSu.Value });
        }
        private void Yenile()
        {
            using var db = new AppDbContext();
            var list = db.AktiviteVeSuKayitlari.Where(a => a.KullaniciId == _kullaniciId && a.Tarih.Date == _tarih).OrderByDescending(a => a.Id).ToList();
            numAdim.Value = Math.Clamp(list.FirstOrDefault(a => a.AdimSayisi.HasValue)?.AdimSayisi ?? 0, 0, 100000);
            grid.DataSource = list.Select(a => new
            {
                a.Id,
                Kayıt = a.AdimSayisi.HasValue ? "Günlük adım" : a.IcilenSuMl > 0 ? "Su" : a.EgzersizAdi,
                Tempo = a.Yogunluk ?? "—",
                Süre = a.SureDakika > 0 ? $"{a.SureDakika} dk" : "—",
                Miktar = a.AdimSayisi.HasValue ? $"{a.AdimSayisi:N0} adım" : a.IcilenSuMl > 0 ? $"{a.IcilenSuMl:0.#} ml" : "—",
                Enerji = a.TahminiEnerjiKcal.HasValue ? $"{a.TahminiEnerjiKcal:0.#} kcal (yaklaşık)" : "—"
            }).ToList();
            view.PopulateColumns();
            if (view.Columns["Id"] != null) view.Columns["Id"].Visible = false;
            if (view.Columns["Enerji"] != null) view.Columns["Enerji"].Caption = "Yaklaşık brüt enerji";
            view.BestFitColumns();
            lblDurum.Text = $"{list.Count} kayıt • Eski veya referanssız aktivitelerin tahmini yoktur.";
        }
        private void Sil()
        {
            var id = view.GetFocusedRowCellValue("Id");
            if (id == null) return;
            if (XtraMessageBox.Show("Seçili kayıt silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Kaydet(db =>
            {
                int kayitId = Convert.ToInt32(id);
                var a = db.AktiviteVeSuKayitlari.FirstOrDefault(x => x.Id == kayitId && x.KullaniciId == _kullaniciId && x.Tarih.Date == _tarih);
                if (a != null) db.AktiviteVeSuKayitlari.Remove(a);
            });
        }
    }
}

