using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using VitaCoreAI.Services;

namespace VitaCoreAI.Forms
{
    public partial class FormKameraAnaliz : XtraForm
    {
        public List<AyristirilmisOgunDto> TespitEdilenOgunler { get; private set; } = new();

        private readonly IYapayZekaServisi _aiServisi = new GeminiYapayZekaServisi();
        private PictureEdit picKamera = new();
        private GridControl gridSonuclar = new();
        private GridView gridViewSonuclar = new();
        private LabelControl lblDurum = new();

        private SimpleButton btnKameraAcKapat = new();
        private SimpleButton btnFotoCek = new();
        private SimpleButton btnDosyadanSec = new();
        private SimpleButton btnAnalizEt = new();
        private SimpleButton btnKaydet = new();

        private VideoCapture? _capture;
        private System.Windows.Forms.Timer _kameraTimer = new();
        private Bitmap? _aktifGoruntu;
        private bool _kameraAcik = false;

        public FormKameraAnaliz()
        {
            Text = "VitaCore AI Vision - Kamera & Görsel Yemek Analizi";
            Size = new System.Drawing.Size(1060, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            ArayuzuOlustur();
            FormClosing += (s, e) => KamerayiDurdur();
        }

        private void ArayuzuOlustur()
        {
            BackColor = Color.FromArgb(244, 246, 250);

            // SOL PANEL: KAMERA VE GÖRÜNTÜ ÖNİZLEME
            var solKart = new PanelControl
            {
                Location = new System.Drawing.Point(16, 16),
                Size = new System.Drawing.Size(500, 550),
                BackColor = Color.White
            };
            Controls.Add(solKart);

            solKart.Controls.Add(new LabelControl
            {
                Text = "📸 Canlı Kamera / Yemek Fotoğrafı",
                Location = new System.Drawing.Point(16, 14),
                Appearance = { Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) }
            });

            picKamera.Location = new System.Drawing.Point(16, 46);
            picKamera.Size = new System.Drawing.Size(468, 350);
            picKamera.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            picKamera.Properties.NullText = "Kamerayı başlatın veya bilgisayarınızdan bir yemek fotoğrafı seçin.";
            solKart.Controls.Add(picKamera);

            btnKameraAcKapat.Text = "🎥 Kamerayı Başlat";
            btnKameraAcKapat.Location = new System.Drawing.Point(16, 410);
            btnKameraAcKapat.Size = new System.Drawing.Size(150, 38);
            btnKameraAcKapat.Click += BtnKameraAcKapat_Click;
            solKart.Controls.Add(btnKameraAcKapat);

            btnFotoCek.Text = "📷 Fotoğraf Çek";
            btnFotoCek.Location = new System.Drawing.Point(175, 410);
            btnFotoCek.Size = new System.Drawing.Size(150, 38);
            btnFotoCek.Enabled = false;
            btnFotoCek.Appearance.BackColor = Color.FromArgb(14, 165, 233);
            btnFotoCek.Appearance.ForeColor = Color.White;
            btnFotoCek.Appearance.Options.UseBackColor = true;
            btnFotoCek.Appearance.Options.UseForeColor = true;
            btnFotoCek.Click += BtnFotoCek_Click;
            solKart.Controls.Add(btnFotoCek);

            btnDosyadanSec.Text = "🖼️ Galeriden Seç";
            btnDosyadanSec.Location = new System.Drawing.Point(334, 410);
            btnDosyadanSec.Size = new System.Drawing.Size(150, 38);
            btnDosyadanSec.Click += BtnDosyadanSec_Click;
            solKart.Controls.Add(btnDosyadanSec);

            btnAnalizEt.Text = "✨ Yapay Zeka ile Görseli Tanı ve Analiz Et";
            btnAnalizEt.Location = new System.Drawing.Point(16, 462);
            btnAnalizEt.Size = new System.Drawing.Size(468, 46);
            btnAnalizEt.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnAnalizEt.Appearance.BackColor = Color.FromArgb(79, 70, 229);
            btnAnalizEt.Appearance.ForeColor = Color.White;
            btnAnalizEt.Appearance.Options.UseBackColor = true;
            btnAnalizEt.Appearance.Options.UseForeColor = true;
            btnAnalizEt.Click += BtnAnalizEt_Click;
            solKart.Controls.Add(btnAnalizEt);

            // SAĞ PANEL: AI TESPİT SONUÇLARI
            var sagKart = new PanelControl
            {
                Location = new System.Drawing.Point(532, 16),
                Size = new System.Drawing.Size(500, 550),
                BackColor = Color.White
            };
            Controls.Add(sagKart);

            sagKart.Controls.Add(new LabelControl
            {
                Text = "🍽️ Tespit Edilen Besinler ve Makro Analizi",
                Location = new System.Drawing.Point(16, 14),
                Appearance = { Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) }
            });

            lblDurum.Text = "Analiz bekleniyor...";
            lblDurum.Location = new System.Drawing.Point(16, 44);
            lblDurum.Appearance.Font = new Font("Segoe UI", 9.5f);
            lblDurum.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            sagKart.Controls.Add(lblDurum);

            gridSonuclar.Location = new System.Drawing.Point(16, 74);
            gridSonuclar.Size = new System.Drawing.Size(468, 375);
            gridSonuclar.MainView = gridViewSonuclar;
            gridViewSonuclar.OptionsView.ShowGroupPanel = false;
            gridViewSonuclar.OptionsBehavior.Editable = false; // Porsiyon, kayıt sonrası öğün düzenleme ekranında değiştirilebilir.
            sagKart.Controls.Add(gridSonuclar);

            btnKaydet.Text = "✅ Onayla ve Günlük Öğünlerime Ekle";
            btnKaydet.Location = new System.Drawing.Point(16, 462);
            btnKaydet.Size = new System.Drawing.Size(468, 46);
            btnKaydet.Enabled = false;
            btnKaydet.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnKaydet.Appearance.BackColor = Color.FromArgb(16, 185, 129);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };
            sagKart.Controls.Add(btnKaydet);

            _kameraTimer.Interval = 33; // ~30 FPS canlı akış
            _kameraTimer.Tick += KameraTimer_Tick;
        }

        private void BtnKameraAcKapat_Click(object? sender, EventArgs e)
        {
            if (!_kameraAcik)
            {
                try
                {
                    _capture = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                    if (!_capture.IsOpened())
                    {
                        _capture.Dispose();
                        _capture = new VideoCapture(0);
                    }

                    if (!_capture.IsOpened())
                    {
                        XtraMessageBox.Show("Bilgisayarda aktif bir kamera bulunamadı. 'Galeriden Seç' butonunu kullanabilirsiniz.", "Kamera Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SonuclariSifirla();
                    _aktifGoruntu?.Dispose();
                    _aktifGoruntu = null;
                    _kameraAcik = true;
                    _kameraTimer.Start();
                    btnKameraAcKapat.Text = "⏹️ Kamerayı Durdur";
                    btnFotoCek.Enabled = true;
                    lblDurum.Text = "Kamera aktif. Tabağı kadraja alıp 'Fotoğraf Çek' butonuna basın.";
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Kamera başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                KamerayiDurdur();
            }
        }

        private void KameraTimer_Tick(object? sender, EventArgs e)
        {
            if (_capture == null || !_capture.IsOpened()) return;

            using var frame = new Mat();
            if (_capture.Read(frame) && !frame.Empty())
            {
                Cv2.ImEncode(".jpg", frame, out byte[] buf);
                using var ms = new MemoryStream(buf);
                var eski = picKamera.Image;
                picKamera.Image = new Bitmap(ms);
                eski?.Dispose();
            }
        }

        private void BtnFotoCek_Click(object? sender, EventArgs e)
        {
            if (picKamera.Image == null) return;

            SonuclariSifirla();
            _aktifGoruntu?.Dispose();
            _aktifGoruntu = new Bitmap(picKamera.Image);
            KamerayiDurdur();
            picKamera.Image = new Bitmap(_aktifGoruntu);
            lblDurum.Text = "Fotoğraf yakalandı! Şimdi 'Yapay Zeka ile Görseli Tanı' butonuna basın.";
        }

        private void BtnDosyadanSec_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Yemek Fotoğrafı Seçin",
                Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var kaynak = new Bitmap(ofd.FileName);
                    KamerayiDurdur();
                    SonuclariSifirla();
                    _aktifGoruntu?.Dispose();
                    _aktifGoruntu = new Bitmap(kaynak);
                    var eski = picKamera.Image;
                    picKamera.Image = new Bitmap(_aktifGoruntu);
                    eski?.Dispose();
                    lblDurum.Text = "Fotoğraf yüklendi! Analiz için butona basabilirsiniz.";
                }
                catch (Exception) { XtraMessageBox.Show("Görsel açılamadı. Başka bir dosya seçin."); }
            }
        }

        private void SonuclariSifirla()
        {
            TespitEdilenOgunler = new List<AyristirilmisOgunDto>();
            gridSonuclar.DataSource = null;
            btnKaydet.Enabled = false;
        }

        private void KamerayiDurdur()
        {
            _kameraTimer.Stop();
            _kameraAcik = false;
            btnKameraAcKapat.Text = "🎥 Kamerayı Başlat";
            btnFotoCek.Enabled = false;

            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
        }

        private async void BtnAnalizEt_Click(object? sender, EventArgs e)
        {
            if (_aktifGoruntu == null && picKamera.Image != null)
            {
                _aktifGoruntu = new Bitmap(picKamera.Image);
                KamerayiDurdur();
            }

            if (_aktifGoruntu == null)
            {
                XtraMessageBox.Show("Lütfen önce kameradan fotoğraf çekin veya galeriden bir görsel seçin.", "Görsel Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SonuclariSifirla();
                btnAnalizEt.Enabled = false;
                btnKameraAcKapat.Enabled = false;
                btnFotoCek.Enabled = false;
                btnDosyadanSec.Enabled = false;
                btnAnalizEt.Text = "⏳ Gemini Vision Görseli Analiz Ediyor...";
                lblDurum.Text = "Yapay zeka tabaktaki yemekleri ve porsiyon gramajlarını hesaplıyor...";

                byte[] jpegBytes;
                using (var ms = new MemoryStream())
                {
                    // API hızını artırmak için görüntüyü en fazla 1024px genişliğe ölçekle
                    using var kucukResim = GoruntuOlcekle(_aktifGoruntu, 1024);
                    kucukResim.Save(ms, ImageFormat.Jpeg);
                    jpegBytes = ms.ToArray();
                }

                TespitEdilenOgunler = await _aiServisi.GorseldenOgunAyristirAsync(jpegBytes, "image/jpeg");

                if (!TespitEdilenOgunler.Any())
                {
                    lblDurum.Text = "Fotoğrafta tanımlanabilir bir yiyecek bulunamadı.";
                    gridSonuclar.DataSource = null;
                    btnKaydet.Enabled = false;
                    return;
                }

                gridSonuclar.DataSource = TespitEdilenOgunler;
                double toplamKcal = TespitEdilenOgunler.Sum(x => x.Kalori);
                lblDurum.Text = $"✅ {TespitEdilenOgunler.Count} besin tanındı! Toplam Tahmini Kalori: {toplamKcal} kcal";
                btnKaydet.Enabled = true;
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Analiz sırasında hata oluştu.";
                XtraMessageBox.Show($"Görsel Analiz Hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnalizEt.Enabled = true;
                btnKameraAcKapat.Enabled = true;
                btnDosyadanSec.Enabled = true;
                btnFotoCek.Enabled = _kameraAcik;
                btnAnalizEt.Text = "✨ Yapay Zeka ile Görseli Tanı ve Analiz Et";
            }
        }

        private static Bitmap GoruntuOlcekle(Bitmap orijinal, int maxGenislik)
        {
            if (orijinal.Width <= maxGenislik) return new Bitmap(orijinal);

            double oran = (double)maxGenislik / orijinal.Width;
            int yeniYukseklik = (int)(orijinal.Height * oran);
            var yeni = new Bitmap(maxGenislik, yeniYukseklik);
            using var g = Graphics.FromImage(yeni);
            g.DrawImage(orijinal, 0, 0, maxGenislik, yeniYukseklik);
            return yeni;
        }
    }
}