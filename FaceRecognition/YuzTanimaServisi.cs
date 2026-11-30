using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.Face;
using CvSize = OpenCvSharp.Size;
using CvRect = OpenCvSharp.Rect;

namespace FaceRecognition
{
    public sealed class OrnekKaydi
    {
        public string DosyaAdi { get; set; } = string.Empty;
        public string Etiket { get; set; } = string.Empty;
    }

    internal sealed class YuzSonucu
    {
        public string Etiket { get; set; }
        public double? Uzaklik { get; set; }
    }

    internal sealed class KareSonucu : IDisposable
    {
        public Mat HamKare { get; set; }
        public Bitmap Goruntu { get; set; }
        public List<YuzSonucu> Yuzler { get; } = new List<YuzSonucu>();
        public void Dispose()
        {
            Goruntu?.Dispose();
            HamKare?.Dispose();
        }
    }

    internal sealed class YuzTanimaServisi : IDisposable
    {
        internal const double UzaklikEsigi = 80;
        private readonly object kilit = new object();
        private readonly CascadeClassifier algilayici;
        private readonly string ornekKlasoru;
        private readonly string listeYolu;
        private List<OrnekKaydi> ornekler;
        private readonly Dictionary<int, string> etiketler = new Dictionary<int, string>();
        private LBPHFaceRecognizer model;
        private bool kapali;

        public YuzTanimaServisi(string algilayiciYolu, string veriKlasoru = null)
        {
            if (!File.Exists(algilayiciYolu))
                throw new FileNotFoundException("Yüz algılama modeli bulunamadı. Models klasörünü kontrol et.", algilayiciYolu);
            algilayici = new CascadeClassifier(algilayiciYolu);
            try
            {
                if (algilayici.Empty()) throw new InvalidDataException("Yüz algılama modeli okunamadı.");
                string kok = veriKlasoru ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-FaceRecognition");
                ornekKlasoru = Path.Combine(kok, "Ornekler");
                listeYolu = Path.Combine(kok, "ornekler.xml");
                ornekler = ListeyiOku();
            }
            catch
            {
                algilayici.Dispose();
                throw;
            }
        }

        public bool Egitildi { get { lock (kilit) return !kapali && model != null; } }
        public int OrnekSayisi { get { lock (kilit) return ornekler.Count; } }
        public string[] OrnekOzeti()
        {
            lock (kilit)
                return ornekler.GroupBy(o => o.Etiket).OrderBy(g => g.Key)
                    .Select(g => g.Key + " — " + g.Count() + " örnek").ToArray();
        }

        public Mat GoruntuOku(string yol)
        {
            FileInfo bilgi = new FileInfo(yol);
            if (!bilgi.Exists) throw new FileNotFoundException("Görüntü dosyası bulunamadı.", yol);
            if (bilgi.Length > 25 * 1024 * 1024) throw new InvalidDataException("En fazla 25 MB boyutunda bir görüntü seç.");
            Mat resim = Cv2.ImDecode(File.ReadAllBytes(yol), ImreadModes.Color);
            try
            {
                if (resim.Empty()) throw new InvalidDataException("Görüntü okunamadı. JPG, PNG veya BMP dosyası seç.");
                if (Math.Max(resim.Width, resim.Height) <= 1280) return resim;
                double oran = 1280.0 / Math.Max(resim.Width, resim.Height);
                Mat kucuk = new Mat();
                try
                {
                    Cv2.Resize(resim, kucuk, new CvSize(Math.Max(1, (int)(resim.Width * oran)), Math.Max(1, (int)(resim.Height * oran))));
                    resim.Dispose();
                    return kucuk;
                }
                catch { kucuk.Dispose(); throw; }
            }
            catch { resim.Dispose(); throw; }
        }

        public KareSonucu Isle(Mat kare, bool tani)
        {
            lock (kilit)
            {
                AcikMi();
                if (kare == null || kare.Empty()) throw new InvalidDataException("Önce bir görüntü seç veya kamerayı başlat.");
                tani = tani && model != null;
                CvRect[] yuzler = YuzleriBul(kare);
                KareSonucu sonuc = new KareSonucu();
                try
                {
                    sonuc.HamKare = kare.Clone();
                    sonuc.Goruntu = BitmapConverter.ToBitmap(kare);
                    using (Graphics cizim = Graphics.FromImage(sonuc.Goruntu))
                    using (Font yazi = new Font("Segoe UI", Math.Max(14, kare.Width / 70f), FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        foreach (CvRect alan in yuzler)
                        {
                            YuzSonucu tahmin = new YuzSonucu { Etiket = "Yüz algılandı" };
                            if (tani)
                            {
                                using (Mat yuz = YuzuHazirla(kare, alan)) tahmin = TahminEt(yuz);
                            }
                            sonuc.Yuzler.Add(tahmin);
                            Color renk = tahmin.Etiket == "Bilinmiyor" ? Color.DarkOrange : Color.DodgerBlue;
                            using (Pen kalem = new Pen(renk, 3)) cizim.DrawRectangle(kalem, alan.X, alan.Y, alan.Width, alan.Height);
                            string metin = tahmin.Etiket + (tahmin.Uzaklik.HasValue ? " / " + tahmin.Uzaklik.Value.ToString("0.0") : "");
                            SizeF boyut = cizim.MeasureString(metin, yazi);
                            float x = Math.Max(0, Math.Min(alan.X, kare.Width - boyut.Width));
                            float y = Math.Max(0, alan.Y - boyut.Height);
                            cizim.FillRectangle(Brushes.White, x, y, Math.Min(boyut.Width, kare.Width), boyut.Height);
                            using (Brush firca = new SolidBrush(renk)) cizim.DrawString(metin, yazi, firca, x, y);
                        }
                    }
                    return sonuc;
                }
                catch { sonuc.Dispose(); throw; }
            }
        }

        public void OrnekKaydet(Mat kare, string etiket)
        {
            lock (kilit)
            {
                AcikMi();
                etiket = EtiketiDogrula(etiket);
                if (ornekler.Count >= 200) throw new InvalidOperationException("Bu demo en fazla 200 örnek tutar.");
                if (kare == null || kare.Empty()) throw new InvalidDataException("Önce bir görüntü seç veya kamerayı başlat.");
                CvRect[] yuzler = YuzleriBul(kare);
                if (yuzler.Length != 1) throw new InvalidOperationException("Örnek kaydetmek için görüntüde tam olarak bir yüz bulunmalı.");
                Directory.CreateDirectory(ornekKlasoru);
                OrnekKaydi yeni = new OrnekKaydi { DosyaAdi = Guid.NewGuid().ToString("N") + ".png", Etiket = etiket };
                string yol = Path.Combine(ornekKlasoru, yeni.DosyaAdi);
                byte[] veri;
                using (Mat yuz = YuzuHazirla(kare, yuzler[0]))
                {
                    Cv2.ImEncode(".png", yuz, out veri);
                }
                foreach (OrnekKaydi kayit in ornekler)
                    if (File.ReadAllBytes(Path.Combine(ornekKlasoru, kayit.DosyaAdi)).SequenceEqual(veri))
                        throw new InvalidOperationException("Bu örnek zaten kaydedilmiş. Farklı bir fotoğraf veya poz kullan.");
                List<OrnekKaydi> aday = new List<OrnekKaydi>(ornekler) { yeni };
                try { File.WriteAllBytes(yol, veri); ListeyiKaydet(aday); }
                catch
                {
                    try { File.Delete(yol); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                    throw;
                }
                ornekler = aday;
                model?.Dispose();
                model = null;
                etiketler.Clear();
            }
        }

        public void ModeliEgit()
        {
            lock (kilit)
            {
                AcikMi();
                if (ornekler.Count == 0) throw new InvalidOperationException("Önce kendi yüzünün en az 5 farklı örneğini kaydet.");
                if (ornekler.GroupBy(o => o.Etiket).Any(g => g.Count() < 5))
                    throw new InvalidOperationException("Her etiket için en az 5 farklı örnek kaydet.");
                List<Mat> resimler = new List<Mat>();
                LBPHFaceRecognizer aday = null;
                try
                {
                    string[] adlar = ornekler.Select(o => o.Etiket).Distinct().OrderBy(x => x, StringComparer.Ordinal).ToArray();
                    List<int> kimlikler = new List<int>();
                    foreach (OrnekKaydi kayit in ornekler)
                    {
                        string yol = Path.Combine(ornekKlasoru, kayit.DosyaAdi);
                        if (!File.Exists(yol)) throw new FileNotFoundException("Kayıtlı bir örnek dosyası bulunamadı.", yol);
                        Mat yuz = Cv2.ImDecode(File.ReadAllBytes(yol), ImreadModes.Grayscale);
                        if (yuz.Empty() || yuz.Width != 128 || yuz.Height != 128)
                        {
                            yuz.Dispose();
                            throw new InvalidDataException("Kayıtlı bir yüz örneği bozuk veya boyutu uygun değil.");
                        }
                        resimler.Add(yuz);
                        kimlikler.Add(Array.IndexOf(adlar, kayit.Etiket));
                    }
                    aday = LBPHFaceRecognizer.Create();
                    aday.Train(resimler, kimlikler);
                    model?.Dispose();
                    model = aday;
                    aday = null;
                    etiketler.Clear();
                    for (int i = 0; i < adlar.Length; i++) etiketler.Add(i, adlar[i]);
                }
                finally
                {
                    aday?.Dispose();
                    foreach (Mat yuz in resimler) yuz.Dispose();
                }
            }
        }

        internal YuzSonucu TahminEt(Mat hazirYuz)
        {
            lock (kilit)
            {
                AcikMi();
                if (model == null) throw new InvalidOperationException("Önce modeli eğit.");
                int kimlik;
                double uzaklik;
                model.Predict(hazirYuz, out kimlik, out uzaklik);
                string ad;
                bool uygun = !double.IsNaN(uzaklik) && !double.IsInfinity(uzaklik) && uzaklik <= UzaklikEsigi && etiketler.TryGetValue(kimlik, out ad);
                return new YuzSonucu { Etiket = uygun ? etiketler[kimlik] : "Bilinmiyor", Uzaklik = uzaklik };
            }
        }

        private CvRect[] YuzleriBul(Mat kare)
        {
            using (Mat gri = new Mat())
            {
                Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gri, gri);
                return algilayici.DetectMultiScale(gri, 1.1, 5, HaarDetectionTypes.ScaleImage, new CvSize(50, 50));
            }
        }

        private static Mat YuzuHazirla(Mat kare, CvRect alan)
        {
            Mat sonuc = new Mat();
            try
            {
                using (Mat kirpim = new Mat(kare, alan))
                using (Mat gri = new Mat())
                {
                    Cv2.CvtColor(kirpim, gri, ColorConversionCodes.BGR2GRAY);
                    Cv2.Resize(gri, sonuc, new CvSize(128, 128));
                    Cv2.EqualizeHist(sonuc, sonuc);
                }
                return sonuc;
            }
            catch { sonuc.Dispose(); throw; }
        }

        private List<OrnekKaydi> ListeyiOku()
        {
            if (!File.Exists(listeYolu)) return new List<OrnekKaydi>();
            try
            {
                XmlReaderSettings ayarlar = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
                List<OrnekKaydi> liste;
                using (XmlReader okuyucu = XmlReader.Create(listeYolu, ayarlar))
                    liste = (List<OrnekKaydi>)new XmlSerializer(typeof(List<OrnekKaydi>)).Deserialize(okuyucu);
                if (liste == null || liste.Count > 200) throw new InvalidDataException("Örnek listesi geçersiz.");
                HashSet<string> dosyalar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (OrnekKaydi kayit in liste)
                {
                    Guid kimlik;
                    if (kayit == null || kayit.DosyaAdi == null || kayit.DosyaAdi.Length != 36 ||
                        !kayit.DosyaAdi.EndsWith(".png", StringComparison.Ordinal) ||
                        !Guid.TryParseExact(kayit.DosyaAdi.Substring(0, 32), "N", out kimlik) || !dosyalar.Add(kayit.DosyaAdi))
                        throw new InvalidDataException("Örnek listesindeki dosya adı geçersiz.");
                    kayit.Etiket = EtiketiDogrula(kayit.Etiket);
                }
                return liste;
            }
            catch (Exception hata) when (hata is InvalidOperationException || hata is XmlException || hata is ArgumentException)
            {
                throw new InvalidDataException("Örnek listesi okunamadı. Veri dosyası: " + listeYolu, hata);
            }
        }

        private void ListeyiKaydet(List<OrnekKaydi> liste)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(listeYolu));
            string gecici = listeYolu + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream akis = new FileStream(gecici, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    using (XmlWriter yazici = XmlWriter.Create(akis, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
                        new XmlSerializer(typeof(List<OrnekKaydi>)).Serialize(yazici, liste);
                    akis.Flush(true);
                }
                if (File.Exists(listeYolu)) File.Replace(gecici, listeYolu, null);
                else File.Move(gecici, listeYolu);
            }
            finally
            {
                try { if (File.Exists(gecici)) File.Delete(gecici); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        private static string EtiketiDogrula(string deger)
        {
            string ad = deger?.Trim();
            if (string.IsNullOrWhiteSpace(ad) || ad.Length > 32 || ad.Any(char.IsControl))
                throw new ArgumentException("Örnek etiketi 1–32 karakter olmalı ve kontrol karakteri içermemeli.");
            return ad;
        }

        private void AcikMi() { if (kapali) throw new ObjectDisposedException(nameof(YuzTanimaServisi)); }
        public void Dispose()
        {
            lock (kilit)
            {
                if (kapali) return;
                kapali = true;
                model?.Dispose();
                algilayici.Dispose();
            }
        }
    }
}
