# YMH219-FaceRecognition

Windows Forms ile yazılmış bir **yüz tanıma uygulaması**. Kameradan ya da resimden yüzleri bulup dikdörtgenle işaretler; kişilerin örnek fotoğraflarıyla eğitilir ve tanıdığı yüzün üstüne kişinin adını ve güven skorunu yazar.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi.

## Ekran Görüntüleri

**Kameradan tanıma:** Kamera görüntüsünde yüz bulunmuş ve tanınmış

![Kameradan tanıma](docs/screenshots/kamera-tanima.png)

**Resimden tanıma:** Açılan bir fotoğraftaki yüz tanınmış

![Resimden tanıma](docs/screenshots/resimden-tanima.png)

## Özellikler

### Yüz Algılama
- **Kamerayı Başlat / Durdur:** Kamera görüntüsü saniyede yaklaşık 30 kare işlenir, bulunan her yüz dikdörtgenle işaretlenir.
- **Resim Aç (Tanı):** Seçilen bir fotoğraftaki yüzler bulunur ve tanınır. Kamera açıksa resim açılınca durdurulur.
- Durum çubuğunda kaç yüz bulunduğu ve tanıma sonuçları yazar.

### Kişi Ekleme (Eğitim)
- **Fotoğraflardan Ekle:** "Kişi adı" kutusuna yazılan isimle, seçilen fotoğraflardaki yüzler kaydedilir.
- **Klasörden Ekle:** Seçilen klasördeki her alt klasör bir kişi sayılır, klasör adı kişinin adı olur. Örnek: `yuzler\Ali\*.jpg`, `yuzler\Ayse\*.jpg`.
- **Kameradan Ekle:** Kameradaki o anki yüz, yazılan isimle kaydedilir. Farklı açılardan birkaç kez basmak tanımayı iyileştirir.
- Her örnek eklendikten sonra model kendiliğinden yeniden eğitilir. Sağdaki listede kişiler ve örnek sayıları görünür.
- Örnekler uygulamanın yanındaki `faces\<kişi adı>\` klasörüne 100x100 gri resim olarak kaydedilir. Uygulama yeniden açıldığında model bu örneklerle tekrar eğitilir.

### Tanıma ve Güven Skoru
- Tanınan yüzün üstüne **kişinin adı** ve **güven skoru** yazılır, dikdörtgen yeşil çizilir.
- Güven skoru LBPH algoritmasının verdiği **uzaklıktır: küçük olması daha emin olunduğu anlamına gelir.**
- Skor eşiğin (100) üstündeyse yüz **"Bilinmiyor"** olarak kırmızı dikdörtgenle gösterilir.

### Hata Yönetimi
Aşağıdaki durumlarda uygulama kapanmaz, kullanıcıya anlaşılır bir mesaj gösterir:

| Durum | Davranış |
|---|---|
| Yüz algılama dosyası (`haarcascade_frontalface_default.xml`) yok | Hata mesajı ve dosyanın aranan yolu; butonlar kapanır |
| Kamera açılamıyor (bağlı değil ya da başka uygulama kullanıyor) | "Kamera açılamadı…" uyarısı |
| Resim dosyası açılamıyor ya da bozuk | "Resim açılamadı." mesajı |
| Kişi adı boşken örnek eklenmeye çalışılıyor | "Önce kişinin adını yazın." uyarısı |
| Eklenen fotoğrafta yüz bulunamadı | Fotoğraf atlanır, atlanan dosyalar sonunda listelenir |
| Kamerada o an yüz yok | Durum çubuğunda "Kamerada yüz bulunamadı, örnek eklenmedi." |

## Nasıl Çalışıyor?

1. **Algılama (Haar cascade):** Resim gri tona çevrilir, en uzun kenarı 640 piksele küçültülür ve CLAHE (bölgesel histogram eşitleme) ile ışığı dengelenir. Sonra OpenCV'nin hazır `haarcascade_frontalface_default.xml` modeliyle yüzler aranır.
2. **Hazırlama:** Bulunan yüz kesilir, 100x100 boyutuna getirilir ve histogramı eşitlenir. Eğitimde ve tanımada aynı hazırlık yapılır.
3. **Tanıma (LBPH):** Local Binary Patterns Histograms algoritması her yüzün doku desenini çıkarır ve kayıtlı örneklerle karşılaştırır. En yakın kişi ve uzaklığı döner.

**Geliştirirken karşılaşılan sorunlar ve çözümleri:**
- **Kamerada yüz bulunamıyordu.** İlk sürümde algılamadan önce `EqualizeHist` kullanılıyordu. Bu yöntem bütün resme tek bir ayar uyguladığı için arkada parlak bir pencere varken yüz karanlıkta kalıyor ve hiç bulunamıyordu. Bölgesel çalışan CLAHE'ye geçince sorun çözüldü.
- **Yana eğik yüzler bulunamıyordu.** Haar cascade yalnız dik duran yüzleri bulur. Örnek eklerken yüz düz bulunamazsa resim ±15° ve ±25° döndürülüp tekrar aranır, en büyük yüz seçilir.
- **Büyük telefon fotoğraflarında yanlış algılama oluyordu** (perde, saç, göz yakın planı yüz sanılıyordu). Algılama küçültülmüş resimde yapılıyor; örnek eklerken resmin kısa kenarının %20'sinden küçük "yüzler" yanlış algılama sayılıp atlanıyor.
- **Türkçe karakterli yollar:** `Cv2.ImRead` "Masaüstü" gibi Türkçe harf içeren yolları açamadığı için dosyalar byte olarak okunup `Cv2.ImDecode` ile çözülüyor.
- **Türkçe isimler:** OpenCV'nin `PutText` fonksiyonu ş, ğ, ı harflerini yazamadığı için isimler GDI+ (`Graphics.DrawString`) ile çiziliyor.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Görüntü işleme:** OpenCvSharp (OpenCV'nin .NET sarmalayıcısı)

### NuGet Paketleri

| Paket | Sürüm | Ne için |
|---|---|---|
| [OpenCvSharp4.Windows](https://www.nuget.org/packages/OpenCvSharp4.Windows) | 4.14.0.20261127 | OpenCV ve Windows yerel kütüphaneleri (Haar cascade, LBPH) |
| [OpenCvSharp4.Extensions](https://www.nuget.org/packages/OpenCvSharp4.Extensions) | 4.14.0.20261127 | OpenCV `Mat` ile WinForms `Bitmap` arasında dönüşüm |

## Proje Yapısı

```
YMH219-FaceRecognition/
├── Program.cs                  Uygulamanın giriş noktası
├── MainForm.cs                 Arayüz mantığı: kamera, örnek ekleme, tanıma, çizim
├── MainForm.Designer.cs        Kontrollerin yerleşimi
├── CameraService.cs            Kamerayı açar/kapatır, kare okur
├── FaceDetector.cs             Haar cascade ile yüz bulma, yüzü kesip hazırlama, döndürerek arama
├── FaceDataStore.cs            Kişilerin yüz örneklerini diskte saklar ve yükler
├── FaceRecognizerService.cs    LBPH modelini eğitir, yüzün kime ait olduğunu tahmin eder
├── data/
│   └── haarcascade_frontalface_default.xml   OpenCV'nin hazır yüz algılama modeli
└── docs/screenshots/           README ekran görüntüleri
```

**Nesne yönelimli tasarım:**
- **Tek sorumluluk:** Kamera, algılama, örnek saklama ve tanıma ayrı sınıflarda. Form yalnızca bunları birbirine bağlar ve sonucu gösterir.
- **Kapsülleme:** `FaceRecognizerService` LBPH modelini ve kişi listesini içeride tutar; dışarıya yalnız `Train`, `Predict`, `IsTrained` açılır. `FaceDataStore` dosya yapısını gizler.
- **Kaynak yönetimi:** OpenCV nesneleri yönetilmeyen bellek kullandığı için `CameraService`, `FaceDetector` ve `FaceRecognizerService` `IDisposable` uygular, `Mat` nesneleri `using` ile serbest bırakılır.
- **Record:** Tanıma sonucu `RecognitionResult(Name, Distance)` record'u ile döner.

## Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya üstü, 64 bit
- .NET 10 SDK, ya da .NET masaüstü geliştirme iş yükü kurulu Visual Studio 2026
- Kamera (yalnız kamera özellikleri için; resimden tanıma kamerasız çalışır)

### 1. Projeyi indir
```powershell
git clone https://github.com/mhmdcngz/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
```

### 2. Çalıştır
Visual Studio'da `YMH219-FaceRecognition.slnx` dosyasını açıp **F5**'e bas, ya da komut satırından çalıştır:
```powershell
dotnet run
```
NuGet paketleri ilk derlemede kendiliğinden indirilir; yüz algılama dosyası exe'nin yanındaki `data` klasörüne kopyalanır.

### 3. Kullan
1. Her kişi için ayrı bir alt klasör aç ve içine o kişinin 5-10 fotoğrafını koy (yüz önden ve net, fotoğrafta tek kişi).
2. **Klasörden Ekle** ile bu klasörleri içeren ana klasörü seç. Ya da kişi adını yazıp **Fotoğraflardan Ekle** veya **Kameradan Ekle** kullan.
3. En az iki kişi eklendikten sonra **Kamerayı Başlat** ya da **Resim Aç (Tanı)** ile tanımayı dene.

Örnek yüzler repoya eklenmez; her kullanıcı kendi örneklerini ekler.

## Sınırlamalar

- **Haar cascade yalnız önden bakan yüzleri iyi bulur.** Profilden, çok eğik ya da elle kapatılmış yüzler bulunamayabilir. Örnek eklerken döndürerek arama bunu kısmen çözer, canlı tanımada döndürme yapılmaz.
- **LBPH ışığa ve açıya duyarlıdır.** Örnekler farklı ışık ve açılardan alınmazsa doğru kişi bile yüksek uzaklıkla "Bilinmiyor" çıkabilir. Telefonla çekilmiş, birbirinden çok farklı fotoğraflarda doğru kişinin uzaklığı 85-90 civarındaydı; eşik bu yüzden 100 seçildi. Eşik yükseldikçe tanımadığı birini tanıdığı biriyle karıştırma ihtimali artar.
- **Kişi sayısı az ve örnek sayısı düşük olduğunda** sonuçlar örneklerin kalitesine çok bağlıdır. Uygulama yalnız iki kişiyle denendi.
- **Yanlış algılama:** Karmaşık arka planda (perde, desenli kumaş) seyrek de olsa yüz olmayan bir bölge yüz sanılabilir.
- Uygulamanın tamamı tek bir geliştirme bilgisayarında ve tek bir kamerayla test edildi.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
