using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Kişilerin yüz örneklerini diskte saklayan sınıf.
    // Yapı: faces/<kişi adı>/<rastgele ad>.png  (her dosya 100x100 gri bir yüz)
    public class FaceDataStore
    {
        // LBPH için bütün yüzlerin aynı boyutta olması gerekir.
        public static readonly OpenCvSharp.Size FaceSize = new OpenCvSharp.Size(100, 100);

        private readonly string rootFolder;

        public FaceDataStore(string rootFolder)
        {
            this.rootFolder = rootFolder;
            Directory.CreateDirectory(rootFolder);
        }

        // Kayıtlı kişilerin adlarını alfabetik sırayla döner.
        public List<string> GetPeople()
        {
            return Directory.GetDirectories(rootFolder)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrEmpty(name))
                .Select(name => name!)
                .OrderBy(name => name)
                .ToList();
        }

        public int CountSamples(string person)
        {
            string folder = Path.Combine(rootFolder, person);
            return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.png").Length : 0;
        }

        // Kırpılmış ve hazırlanmış bir yüzü kişinin klasörüne kaydeder.
        public void AddSample(string person, Mat face)
        {
            string folder = Path.Combine(rootFolder, person);
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".png");
            WriteImage(file, face);
        }

        // Eğitim için bütün örnekleri yükler. labels[i], people listesindeki sıradır.
        public (List<Mat> faces, List<int> labels, List<string> people) LoadAll()
        {
            var faces = new List<Mat>();
            var labels = new List<int>();
            List<string> people = GetPeople();

            for (int i = 0; i < people.Count; i++)
            {
                foreach (string file in Directory.GetFiles(Path.Combine(rootFolder, people[i]), "*.png"))
                {
                    Mat face = ReadImage(file, ImreadModes.Grayscale);
                    if (face.Empty())
                    {
                        face.Dispose();
                        continue;
                    }
                    faces.Add(face);
                    labels.Add(i);
                }
            }
            return (faces, labels, people);
        }

        // Kişi adını klasör adı olarak kullanılabilir hâle getirir.
        public static string CleanName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c.ToString(), "");
            return name.Trim();
        }

        // Cv2.ImRead/ImWrite Türkçe karakterli yollarda (ör. "Masaüstü") çalışmaz.
        // Bu yüzden dosya byte olarak okunup OpenCV'ye öyle veriliyor.
        public static Mat ReadImage(string path, ImreadModes mode = ImreadModes.Color)
        {
            byte[] bytes = File.ReadAllBytes(path);
            return Cv2.ImDecode(bytes, mode);
        }

        public static void WriteImage(string path, Mat image)
        {
            Cv2.ImEncode(".png", image, out byte[] bytes);
            File.WriteAllBytes(path, bytes);
        }
    }
}
