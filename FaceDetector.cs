using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Haar cascade ile bir görüntüdeki yüzleri bulan sınıf.
    public class FaceDetector : IDisposable
    {
        private readonly CascadeClassifier cascade;
        private readonly CLAHE clahe = Cv2.CreateCLAHE(clipLimit: 2.0, tileGridSize: new OpenCvSharp.Size(8, 8));

        public FaceDetector(string cascadePath)
        {
            if (!File.Exists(cascadePath))
                throw new FileNotFoundException("Yüz algılama dosyası bulunamadı.", cascadePath);

            cascade = new CascadeClassifier(cascadePath);
            if (cascade.Empty())
                throw new InvalidOperationException("Yüz algılama dosyası yüklenemedi.");
        }

        // Görüntüdeki yüzlerin konumlarını (dikdörtgen) döner.
        public Rect[] Detect(Mat image)
        {
            using var gray = ToGray(image);

            // Telefon fotoğrafları çok büyük (1000-2000 px). Büyük resimde hem algılama yavaş
            // hem de cilt/saç dokusu yanlış algılamaya yol açıyor; bu yüzden en uzun kenar 640 px'e küçültülür.
            double scale = Math.Min(1.0, MaxDetectSide / (double)Math.Max(gray.Width, gray.Height));
            using var small = new Mat();
            Cv2.Resize(gray, small, new OpenCvSharp.Size(0, 0), scale, scale, InterpolationFlags.Area);

            // Işık farklarını azaltmak için CLAHE (bölgesel histogram eşitleme).
            // Düz EqualizeHist bütün resme tek ayar uyguluyor; arkada parlak pencere varken
            // ayarı pencere belirliyor ve kamerada yüz hiç bulunamıyordu. CLAHE her bölgeyi ayrı düzeltir.
            clahe.Apply(small, small);

            Rect[] faces = cascade.DetectMultiScale(
                small,
                scaleFactor: 1.1,
                minNeighbors: 5,
                minSize: new OpenCvSharp.Size(60, 60));

            // Küçük resimde bulunan kutular asıl resmin boyutuna geri ölçeklenir.
            return faces.Select(r => new Rect(
                (int)(r.X / scale), (int)(r.Y / scale),
                (int)(r.Width / scale), (int)(r.Height / scale))).ToArray();
        }

        private const int MaxDetectSide = 640;

        // Renkli görüntüyü gri tona çevirir (algılama ve tanıma gri görüntüyle çalışır).
        public static Mat ToGray(Mat image)
        {
            if (image.Channels() == 1)
                return image.Clone();

            var gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        // Yüzü görüntüden kesip tanıma için hazırlar: gri, 100x100, histogram eşitlenmiş.
        // Eğitimde ve tanımada aynı hazırlık yapılmalı, yoksa sonuçlar tutmaz.
        public static Mat ExtractFace(Mat image, Rect face)
        {
            using var gray = ToGray(image);
            using var crop = new Mat(gray, face);
            var resized = new Mat();
            Cv2.Resize(crop, resized, FaceDataStore.FaceSize);
            Cv2.EqualizeHist(resized, resized);
            return resized;
        }

        // Haar cascade yalnız dik duran yüzleri bulur; baş yana eğikse yüz kaçırılır.
        // Bu yüzden örnek eklerken yüz düz bulunamazsa resim bu açılarla döndürülüp tekrar aranır.
        private static readonly double[] RetryAngles = { -15, 15, -25, 25 };

        // Örnek eklemek için resimdeki en büyük yüzü bulur ve hazırlanmış hâlini döner.
        // Hiçbir açıda yüz bulunamazsa null döner. foundAngle: yüzün bulunduğu açı.
        public Mat? FindFaceForSample(Mat image, out double foundAngle)
        {
            foundAngle = 0;
            double minWidth = MinSampleFaceRatio * Math.Min(image.Width, image.Height);
            Rect? straight = Largest(Detect(image));
            if (straight != null && straight.Value.Width >= minWidth)
                return ExtractFace(image, straight.Value);

            // Döndürülmüş resimlerde perde, gölge gibi küçük yanlış algılamalar olabiliyor.
            // İlk bulunana değil, bütün açılardaki en büyük yüze bakılır: gerçek yüz genelde en büyüğüdür.
            Rect? best = null;
            foreach (double angle in RetryAngles)
            {
                using Mat rotated = Rotate(image, angle);
                Rect? face = Largest(Detect(rotated));
                if (face != null && (best == null || Area(face.Value) > Area(best.Value)))
                {
                    best = face;
                    foundAngle = angle;
                }
            }

            // Örnek fotoğraflarında tek kişi ve yakın çekim yüz beklenir. Resmin kısa kenarının
            // %20'sinden küçük bir "yüz" büyük ihtimalle perde/gölge gibi yanlış algılamadır; atlanır.
            if (best == null || best.Value.Width < minWidth)
                return null;

            using Mat bestRotated = Rotate(image, foundAngle);
            return ExtractFace(bestRotated, best.Value);
        }

        private const double MinSampleFaceRatio = 0.20;

        private static int Area(Rect r) => r.Width * r.Height;

        // Resmi merkezinden verilen açı kadar döndürür (0 ise kopyasını döner).
        private static Mat Rotate(Mat image, double angle)
        {
            if (angle == 0)
                return image.Clone();

            var center = new Point2f(image.Width / 2f, image.Height / 2f);
            using Mat matrix = Cv2.GetRotationMatrix2D(center, angle, 1.0);
            var rotated = new Mat();
            Cv2.WarpAffine(image, rotated, matrix, image.Size());
            return rotated;
        }

        // Birden çok yüz varsa en büyüğünü seçer (örnek eklerken kullanılır).
        public static Rect? Largest(Rect[] faces)
        {
            if (faces.Length == 0)
                return null;
            return faces.OrderByDescending(f => f.Width * f.Height).First();
        }

        public void Dispose()
        {
            cascade.Dispose();
            clahe.Dispose();
        }
    }
}
