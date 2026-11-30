using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzTanimaServisi servis;
        private KareSonucu aktifKare;
        private CancellationTokenSource kameraIptal;
        private Task kameraGorevi;
        private int kameraNesli;
        private int kareBekliyor;
        private bool kameraCalisiyor;
        private bool islemVar;
        private volatile bool kapaniyor;
        private volatile bool taniAcik;
        private readonly ToolTip ipucu = new ToolTip();

        public Form1()
        {
            InitializeComponent();
            foreach (Button buton in new[] { btnKameraBaslat, btnKameraDurdur, btnGoruntuSec, btnOrnekKaydet, btnModelEgit, btnTani })
            {
                buton.BackColor = Color.SteelBlue;
                buton.ForeColor = Color.White;
                buton.UseVisualStyleBackColor = false;
                buton.FlatStyle = FlatStyle.Flat;
                buton.FlatAppearance.BorderColor = Color.White;
            }
            btnModelEgit.BackColor = Color.RoyalBlue;
            btnTani.BackColor = Color.RoyalBlue;
            txtEtiket.MaxLength = 32;
            lstOrnekler.Items.Clear();
            lstOrnekler.HorizontalScrollbar = true;
            lblDurum.AutoSize = false;
            lblDurum.Size = new System.Drawing.Size(1100, 45);
            lblTahmin.AutoSize = false;
            lblTahmin.Size = new System.Drawing.Size(340, 35);
            lblTahmin.AutoEllipsis = true;
            ipucu.SetToolTip(lblSkor, "Küçük uzaklık daha yakın eşleşmedir. Bu değer bir başarı yüzdesi değildir.");
            btnKameraBaslat.Click += KameraBaslat_Click;
            btnKameraDurdur.Click += KameraDurdur_Click;
            btnGoruntuSec.Click += GoruntuSec_Click;
            btnOrnekKaydet.Click += OrnekKaydet_Click;
            btnModelEgit.Click += ModelEgit_Click;
            btnTani.Click += Tani_Click;
            Shown += Form_Gosterildi;
            FormClosing += Form_Kapaniyor;
            DugmeleriGuncelle();
        }

        private async void Form_Gosterildi(object sender, EventArgs e)
        {
            islemVar = true;
            lblDurum.Text = "Durum — Yüz algılama modeli yükleniyor…";
            DugmeleriGuncelle();
            try
            {
                string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
                YuzTanimaServisi hazir = await Task.Run(() => new YuzTanimaServisi(yol));
                if (kapaniyor) { hazir.Dispose(); return; }
                servis = hazir;
                OrnekleriGuncelle();
                lblDurum.Text = "Durum — Hazır. Kamera başlatabilir veya görüntü seçebilirsin.";
                int sag = Controls.Cast<Control>().Max(k => k.Right);
                int alt = Controls.Cast<Control>().Max(k => k.Bottom);
                //ClientSize = new System.Drawing.Size(sag, alt);
                CenterToScreen();
            }
            catch (Exception hata) { if (!kapaniyor) HataGoster(hata); }
            finally { islemVar = false; if (!kapaniyor) DugmeleriGuncelle(); }
        }

        private async void KameraBaslat_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                await KamerayiDurdurAsync();
                int numara = (int)numKamera.Value;
                int nesil = ++kameraNesli;
                kameraIptal = new CancellationTokenSource();
                CancellationToken token = kameraIptal.Token;
                kameraCalisiyor = true;
                lblDurum.Text = "Durum — Kamera açılıyor…";
                kameraGorevi = Task.Run(() => KameraDongusu(numara, nesil, token));
            });
        }

        private void KameraDongusu(int numara, int nesil, CancellationToken token)
        {
            try
            {
                using (VideoCapture kamera = KameraAc(numara))
                using (Mat ham = new Mat())
                {
                    kamera.Set(VideoCaptureProperties.FrameWidth, 640);
                    kamera.Set(VideoCaptureProperties.FrameHeight, 480);
                    int basarisiz = 0;
                    while (!token.IsCancellationRequested)
                    {
                        if (!kamera.Read(ham) || ham.Empty())
                        {
                            if (++basarisiz >= 3) throw new IOException("Kameradan görüntü alınamıyor. Kamera bağlantısını kontrol et.");
                        }
                        else if (Interlocked.CompareExchange(ref kareBekliyor, 1, 0) == 0)
                        {
                            basarisiz = 0;
                            KareSonucu sonuc = null;
                            bool kuyrugaAlindi = false;
                            try
                            {
                                sonuc = servis.Isle(ham, taniAcik && servis.Egitildi);
                                KareSonucu teslim = sonuc;
                                kuyrugaAlindi = Arayuzda(() => KameraKaresiniGoster(teslim, nesil));
                                if (kuyrugaAlindi) sonuc = null;
                            }
                            finally
                            {
                                sonuc?.Dispose();
                                if (!kuyrugaAlindi) Interlocked.Exchange(ref kareBekliyor, 0);
                            }
                        }
                        if (token.WaitHandle.WaitOne(90)) break;
                    }
                }
            }
            catch (Exception hata)
            {
                if (!token.IsCancellationRequested)
                    Arayuzda(() => { if (!kapaniyor && nesil == kameraNesli) HataGoster(hata); });
            }
            finally
            {
                Arayuzda(() =>
                {
                    if (kapaniyor || nesil != kameraNesli) return;
                    kameraCalisiyor = false;
                    DugmeleriGuncelle();
                });
            }
        }

        private static VideoCapture KameraAc(int numara)
        {
            foreach (VideoCaptureAPIs api in new[] { VideoCaptureAPIs.DSHOW, VideoCaptureAPIs.MSMF })
            {
                VideoCapture kamera = new VideoCapture();
                try
                {
                    if (kamera.Open(numara, api) && kamera.IsOpened()) return kamera;
                }
                catch (OpenCVException) { }
                kamera.Dispose();
            }
            throw new InvalidOperationException("Kamera açılamadı. Kamera numarasını, Windows kamera iznini ve kameranın başka uygulamada kullanılıp kullanılmadığını kontrol et.");
        }

        private void KameraKaresiniGoster(KareSonucu sonuc, int nesil)
        {
            try
            {
                if (kapaniyor || nesil != kameraNesli) return;
                KareyiGoster(sonuc);
                sonuc = null;
                lblDurum.Text = "Durum — Kamera çalışıyor. Algılanan yüz: " + aktifKare.Yuzler.Count;
            }
            finally
            {
                sonuc?.Dispose();
                Interlocked.Exchange(ref kareBekliyor, 0);
            }
        }

        private async Task KamerayiDurdurAsync()
        {
            Task gorev = kameraGorevi;
            CancellationTokenSource iptal = kameraIptal;
            ++kameraNesli;
            iptal?.Cancel();
            if (gorev != null) await gorev;
            if (kameraGorevi == gorev)
            {
                kameraGorevi = null;
                kameraIptal = null;
                kameraCalisiyor = false;
            }
            iptal?.Dispose();
        }

        private async void KameraDurdur_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                await KamerayiDurdurAsync();
                if (!kapaniyor) lblDurum.Text = "Durum — Kamera durduruldu.";
            });
        }

        private async void GoruntuSec_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                await KamerayiDurdurAsync();
                if (kapaniyor) return;
                using (OpenFileDialog pencere = new OpenFileDialog())
                {
                    pencere.Filter = "Görüntüler|*.jpg;*.jpeg;*.png;*.bmp";
                    pencere.Title = "Yüz görüntüsü seç";
                    if (pencere.ShowDialog(this) != DialogResult.OK) return;
                    KareSonucu sonuc = await Task.Run(() =>
                    {
                        using (Mat resim = servis.GoruntuOku(pencere.FileName))
                            return servis.Isle(resim, taniAcik && servis.Egitildi);
                    });
                    if (kapaniyor) { sonuc.Dispose(); return; }
                    KareyiGoster(sonuc);
                    lblDurum.Text = "Durum — Görüntü açıldı. Algılanan yüz: " + sonuc.Yuzler.Count;
                }
            });
        }

        private async void OrnekKaydet_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                string etiket = txtEtiket.Text;
                using (Mat kopya = aktifKare.HamKare.Clone())
                    await Task.Run(() => servis.OrnekKaydet(kopya, etiket));
                if (kapaniyor) return;
                taniAcik = false;
                OrnekleriGuncelle();
                lblTahmin.Text = "Tahmin: Modeli eğit";
                lblSkor.Text = "Uzaklık skoru: —";
                lblDurum.Text = "Durum — Örnek kaydedildi. Her etiket için en az 5 farklı örnekten sonra modeli eğit.";
            });
        }

        private async void ModelEgit_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                await KamerayiDurdurAsync();
                if (kapaniyor) return;
                lblDurum.Text = "Durum — Model eğitiliyor…";
                await Task.Run(() => servis.ModeliEgit());
                if (kapaniyor) return;
                taniAcik = true;
                await GecerliKareyiIsleAsync();
                if (!kapaniyor) lblDurum.Text = "Durum — Model hazır. Tanı düğmesiyle veya kamerayı başlatarak deneyebilirsin.";
            });
        }

        private async void Tani_Click(object sender, EventArgs e)
        {
            await GuvenliIslem(async () =>
            {
                taniAcik = true;
                await GecerliKareyiIsleAsync();
                if (!kapaniyor) lblDurum.Text = "Durum — Tanıma tamamlandı. Küçük uzaklık daha yakın eşleşmedir.";
            });
        }

        private async Task GecerliKareyiIsleAsync()
        {
            if (aktifKare == null) return;
            KareSonucu sonuc;
            using (Mat kopya = aktifKare.HamKare.Clone())
                sonuc = await Task.Run(() => servis.Isle(kopya, true));
            if (kapaniyor) sonuc.Dispose();
            else KareyiGoster(sonuc);
        }

        private void KareyiGoster(KareSonucu sonuc)
        {
            KareSonucu eski = aktifKare;
            picGoruntu.Image = sonuc.Goruntu;
            aktifKare = sonuc;
            eski?.Dispose();
            lblTahmin.Text = "Tahmin: " + (sonuc.Yuzler.Count == 0 ? "Yüz bulunamadı" : string.Join(", ", sonuc.Yuzler.Select(y => y.Etiket).Distinct()));
            double? skor = sonuc.Yuzler.Select(y => y.Uzaklik).FirstOrDefault(u => u.HasValue);
            lblSkor.Text = "Uzaklık skoru: " + (skor.HasValue ? skor.Value.ToString("0.0") : "—");
            DugmeleriGuncelle();
        }

        private void OrnekleriGuncelle()
        {
            lstOrnekler.Items.Clear();
            lstOrnekler.Items.AddRange(servis.OrnekOzeti());
            lblOrnekSayisi.Text = "Kaydedilen örnek: " + servis.OrnekSayisi;
        }

        private async Task GuvenliIslem(Func<Task> islem)
        {
            if (islemVar || kapaniyor || servis == null) return;
            islemVar = true;
            DugmeleriGuncelle();
            try { await islem(); }
            catch (Exception hata) { if (!kapaniyor) HataGoster(hata); }
            finally { islemVar = false; if (!kapaniyor) DugmeleriGuncelle(); }
        }

        private void DugmeleriGuncelle()
        {
            if (kapaniyor) return;
            bool hazir = servis != null && !islemVar;
            btnKameraBaslat.Enabled = hazir && !kameraCalisiyor;
            btnKameraDurdur.Enabled = hazir && kameraCalisiyor;
            btnGoruntuSec.Enabled = hazir;
            btnOrnekKaydet.Enabled = hazir && aktifKare != null;
            btnModelEgit.Enabled = hazir && servis.OrnekSayisi > 0;
            btnTani.Enabled = hazir && aktifKare != null && servis.Egitildi;
            txtEtiket.Enabled = hazir;
            numKamera.Enabled = hazir && !kameraCalisiyor;
        }

        private void HataGoster(Exception hata)
        {
            Exception asil = hata.GetBaseException();
            string metin = asil is DllNotFoundException || asil is BadImageFormatException
                ? "OpenCV yüklenemedi. x64 hedefini ve üç OpenCvSharp paketinin kurulumunu kontrol et."
                : hata.Message;
            lblDurum.Text = "Durum — " + metin;
            MessageBox.Show(this, metin, "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Arayuzda(Action islem)
        {
            if (kapaniyor || IsDisposed || Disposing || !IsHandleCreated) return false;
            try { BeginInvoke(islem); return true; }
            catch (InvalidOperationException) when (kapaniyor || IsDisposed || Disposing || !IsHandleCreated) { return false; }
        }

        private void Form_Kapaniyor(object sender, FormClosingEventArgs e)
        {
            kapaniyor = true;
            ++kameraNesli;
            kameraIptal?.Cancel();
            picGoruntu.Image = null;
            aktifKare?.Dispose();
            aktifKare = null;
            ipucu.Dispose();
            YuzTanimaServisi kapatilacak = servis;
            CancellationTokenSource iptal = kameraIptal;
            if (kameraGorevi != null)
                kameraGorevi.ContinueWith(t => { kapatilacak?.Dispose(); iptal?.Dispose(); }, TaskScheduler.Default);
            else kapatilacak?.Dispose();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
