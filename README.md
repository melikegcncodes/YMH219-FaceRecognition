# Melike’nin Yüz Atölyesi

YMH219 dersi için geliştirilen C# Windows Forms yüz algılama ve tanıma uygulaması. Kamera görüntüsü veya seçilen bir fotoğraf üzerinde yüzleri bulur; yerel örneklerle eğitilen LBPH modeliyle etiket tahmini yapar.

## Derlenmiş Release sürümü

**v1.0.0 · Windows · x64**: [Derlenmiş Release ZIP’ini indir](https://github.com/melikegcncodes/YMH219-FaceRecognition/releases/download/v1.0.0/YMH219-FaceRecognition-Release-Windows-x64.zip).

1. ZIP dosyasının tamamını bir klasöre çıkarın.
2. İçindeki `FaceRecognition.exe` dosyasını çalıştırın.
3. EXE ile birlikte gelen `.config`, DLL ve varsa `Models` klasörünü aynı dosya düzeninde tutun.

Gereksinimler: Windows ve **.NET Framework 4.7.2** veya uyumlu daha yeni sürümü. Hazır paketi çalıştırmak için Visual Studio kurulumu gerekmez.

[Sürüm ayrıntıları ve SHA-256 doğrulama dosyası](https://github.com/melikegcncodes/YMH219-FaceRecognition/releases/tag/v1.0.0).

## Teknolojiler

- C#, Windows Forms, .NET Framework 4.7.2, x64
- NuGet: `OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions` — üçü de `4.11.0.20250507`
- Yüz algılama: OpenCV Haar cascade
- Yüz tanıma: LBPHFaceRecognizer

## Kurulum ve çalıştırma

1. Depoyu indirip `FaceRecognition.slnx` dosyasını Visual Studio 2026’da açın. .NET masaüstü geliştirme araçları ve .NET Framework 4.7.2 hedefleme paketi kurulu olmalıdır. `.slnx` biçimini desteklemeyen bir Visual Studio sürümünde `FaceRecognition/FaceRecognition.csproj` doğrudan açılabilir.
2. NuGet paketlerini geri yükleyin. Debug ve Release için işlemci hedefi `x64`, `Prefer 32-bit` kapalıdır. Çözüm araç çubuğundaki `Any CPU` adı, proje dosyasındaki x64 işlemci hedefini değiştirmez.
3. Projeyi derleyip çalıştırın. `Models/haarcascade_frontalface_default.xml` derleme sırasında çıktı klasörüne kopyalanır; bu dosya olmadan algılama başlamaz.
4. **Kamera Başlat** ile görüntü alın veya **Görüntü Seç** ile JPG, PNG ya da BMP açın. Algılanan yüzler mavi çerçevelerle gösterilir. Kamera numarası varsayılan olarak 0’dır; kameranızın dizinine göre değiştirilebilir.
5. Örnek etiketi girin ve içinde tam bir yüz bulunan farklı görüntülerden her etiket için en az 5 örneği **Örneği Kaydet** ile ekleyin. Aynı kırpımın tekrar kaydedilmesi reddedilir. Föydeki kendi yüzünün farklı örnekleri seçeneği tek etiketle kullanılabilir; birden fazla gönüllüyle çalışırken her kişi için ayrı etiket kullanılır.
6. **Modeli Eğit**, ardından **Tanı** düğmesine basın. Eğitimde kullanılmayan farklı fotoğraflarla da deneyin. Eğitimden sonra kamera başlatıldığında gelen kareler de tanınır.
7. **Durdur** kamerayı bırakır. Yeni örnek eklendiğinde modelin yeniden eğitilmesi gerekir. Uygulamayı yeniden açınca örnekler okunur; tanıma için yeniden **Modeli Eğit** seçilir.

## Özellikler

- Kamera başlatma/durdurma ve dosyadan görüntü açma
- Yüz çerçeveleri, etiket tahmini ve ham uzaklık skoru
- Gri tonlu 128×128 yüz kırpımlarıyla LBPH eğitimi
- Yerel örnek kaydı, etiketlere göre örnek sayıları ve yeniden yükleme
- Eksik model, açılamayan kamera, bozuk dosya, yetersiz örnek ve görüntüde tam bir yüz bulunmaması için hata mesajları
- Arka planda kamera ve model işlemleri; kapanışta kamera ve görüntü kaynaklarının bırakılması
- Mavi butonlar ve kişiselleştirilmiş form tasarımı

## Ekran görüntüleri

Uygulama çalıştırılırken alınan aşağıdaki ekran görüntülerinde yüz gizliliği için kapatma uygulanmıştır. Tanıma etiketi, skor, örnek sayıları ve hata mesajları okunabilir bırakılmıştır.

![Yüz algılama, etiket tahmini ve uzaklık skoru](docs/tanima.png)

![Görüntüde tam olarak bir yüz bulunmadığında verilen örnek kaydetme uyarısı](docs/hata.png)

Tanıma ekranında iki etiket için toplam **17 örnek** görülür: **Melike 11**, **Talha 6**. Canlı kamera karesinde bir yüz işaretlenmiş, tahmin `Melike` ve uzaklık `68.2` olarak gösterilmiştir. İkinci görsel, örnek kaydı sırasında tam bir yüz bulunması kontrolünün hata mesajını gösterir. Canlı kamera kareleri değiştiğinden arka plandaki son gösterilen kare ile kaydetme anında denetlenen kare farklı olabilir.

## Kod düzeni ve kontroller

- `Form1.cs`: buton olayları, arayüz durumu, kamera döngüsü ve UI iş parçacığına güvenli geçiş.
- `YuzTanimaServisi.cs`: yüz algılama, görüntü hazırlama, örnek listesi, LBPH eğitimi ve tahmin. `KareSonucu`, ham görüntü ile gösterilen bitmap'in sahipliğini ve temizlenmesini bir arada tutar.
- Örnekler XML listesiyle saklanır; hatalı liste yerinde korunur. Başarısız kayıt yeni bir örnek eklemez. Aynı PNG kırpımı yeniden kaydedilmez.
- Kamera akışı iptal belirteciyle durdurulur. Görüntü, kamera ve model nesneleri `Dispose` ile serbest bırakılır.

30 Kasım 2026 tarihinde son kaynaklar Windows ortamında çözüm dosyasından **Release/x64 olarak 0 hata ve 0 uyarıyla** derlendi. Aynı servis kodu ile hazırlanan ayrı doğrulama projesinde 28 kontrol geçti: yerel OpenCV yükleme, XML/veri okuma, hatalı dosya ve örneklerin reddedilmesi, sentetik görüntülerle LBPH eğitimi/tahmini ve mavi butonların başlangıç durumu. Bu otomatik kontroller gerçek yüz tanıma doğruluğu ölçümü değildir. Gerçek kamera çalışması ve tanıma sonucu yukarıdaki kullanıcı ekran görüntülerinde gösterilmiştir.

Farklı bilgisayarda açıp çalıştırma denemesi de öğrenci tarafından tamamlanmış ve çalıştığı bildirilmiştir.

## Sınırlılıklar ve veri konumu

- Eğitim amaçlı yerel bir demodur. Yalnızca kendi yüzünüzün veya bu denemeye izin veren gönüllülerin görüntülerini kullanın.
- LBPH uzaklığı bir doğruluk yüzdesi değildir. Küçük değer daha yakın eşleşme anlamına gelir. Bu demoda 80 üzerindeki uzaklıklar `Bilinmiyor` olarak gösterilir; eşik bir doğruluk garantisi değildir ve farklı koşullarda ayarlanması gerekebilir.
- Işık, yüzün açısı, görüntü kalitesi ve örneklerin çeşitliliği sonucu etkiler. Eğitimdeki fotoğrafla elde edilen düşük skor, farklı fotoğraflarda aynı başarıyı garanti etmez.
- Örnekler `%LOCALAPPDATA%\YMH219-FaceRecognition\Ornekler` altında, etiket listesi aynı kökteki `ornekler.xml` içinde tutulur. Program örnekleri bir sunucuya yüklemez. Eğitim modeli bellekte tutulur.
- Örnek fotoğraflar depoya eklenmez. Ekran görüntülerini yayımlarken görüntüdeki kişilerin izni gözetilmelidir.
- Kamera erişimi Windows/Parallels kamera paylaşımına, sürücüye ve kamera izinlerine bağlıdır. Dosyadan görüntü seçme yolu kamera olmadan da kullanılabilir.
- Girdi görüntüleri en fazla 25 MB olabilir; büyük görüntüler uzun kenarı 1280 piksel olacak şekilde küçültülür. Bu demo en fazla 200 örnek tutar.

## Kaynaklar

- [OpenCvSharp](https://github.com/shimat/opencvsharp)
- [OpenCV LBPHFaceRecognizer belgesi](https://docs.opencv.org/4.x/df/d25/classcv_1_1face_1_1LBPHFaceRecognizer.html)
- [OpenCV 4.11.0 Haar cascade dosyası](https://github.com/opencv/opencv/blob/4.11.0/data/haarcascades/haarcascade_frontalface_default.xml) — dosyanın lisans açıklaması korunmuştur.

## Öğrenci

Melike Gücin — 240541081
