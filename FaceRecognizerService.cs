using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    // Tanıma sonucu: kişinin adı (bilinmiyorsa null) ve LBPH uzaklığı.
    public record RecognitionResult(string? Name, double Distance);

    // LBPH (Local Binary Patterns Histograms) ile yüz tanıyan sınıf.
    public class FaceRecognizerService : IDisposable
    {
        // LBPH "güven" değeri aslında bir uzaklıktır: küçük olması daha emin olduğu anlamına gelir.
        // Bu eşiğin üstündeki sonuçlar "Bilinmiyor" sayılır.
        // 100 deneyerek seçildi: farklı telefon fotoğraflarında doğru kişinin uzaklığı 85-90 civarı çıktı.
        public double Threshold { get; set; } = 100;

        private LBPHFaceRecognizer? recognizer;
        private List<string> people = new List<string>();

        public bool IsTrained => recognizer != null;
        public int PeopleCount => people.Count;

        // Kayıtlı örneklerle modeli baştan eğitir. Örnek yoksa false döner.
        public bool Train(FaceDataStore store)
        {
            var (faces, labels, names) = store.LoadAll();
            try
            {
                if (faces.Count == 0)
                {
                    Reset();
                    return false;
                }

                var newRecognizer = LBPHFaceRecognizer.Create();
                newRecognizer.Train(faces, labels);

                recognizer?.Dispose();
                recognizer = newRecognizer;
                people = names;
                return true;
            }
            finally
            {
                foreach (Mat face in faces)
                    face.Dispose();
            }
        }

        // Hazırlanmış (100x100 gri) bir yüzün kime ait olduğunu tahmin eder.
        public RecognitionResult Predict(Mat face)
        {
            if (recognizer == null)
                return new RecognitionResult(null, double.MaxValue);

            recognizer.Predict(face, out int label, out double distance);

            bool known = label >= 0 && label < people.Count && distance <= Threshold;
            return new RecognitionResult(known ? people[label] : null, distance);
        }

        private void Reset()
        {
            recognizer?.Dispose();
            recognizer = null;
            people = new List<string>();
        }

        public void Dispose()
        {
            Reset();
        }
    }
}
