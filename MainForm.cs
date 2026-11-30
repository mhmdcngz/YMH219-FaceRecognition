using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class MainForm : Form
    {
        private readonly CameraService camera = new CameraService();
        private readonly FaceDataStore store = new FaceDataStore(Path.Combine(AppContext.BaseDirectory, "faces"));
        private readonly FaceRecognizerService recognizer = new FaceRecognizerService();
        private FaceDetector? detector;

        // Kameradan örnek eklemek için son okunan kare saklanır.
        private Mat? lastFrame;

        public MainForm()
        {
            InitializeComponent();
            LoadDetector();
            RetrainAndRefresh();
        }

        // Cascade dosyasını yükler; yoksa kullanıcıya hata gösterir.
        private void LoadDetector()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "data", "haarcascade_frontalface_default.xml");
            try
            {
                detector = new FaceDetector(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + path, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                foreach (Control c in panelRight.Controls)
                    c.Enabled = false;
                lblStatus.Text = "Yüz algılama dosyası yüklenemedi.";
            }
        }

        // ---------- Kamera ----------

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            if (!camera.Start())
            {
                MessageBox.Show("Kamera açılamadı. Kameranın bağlı olduğundan ve başka bir uygulamanın kullanmadığından emin olun.",
                    "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cameraTimer.Start();
            btnStartCamera.Enabled = false;
            btnStopCamera.Enabled = true;
            btnAddFromCamera.Enabled = true;
            lblStatus.Text = "Kamera açık";
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            StopCamera();
        }

        private void StopCamera()
        {
            cameraTimer.Stop();
            camera.Stop();
            btnStartCamera.Enabled = detector != null;
            btnStopCamera.Enabled = false;
            btnAddFromCamera.Enabled = false;
            lblStatus.Text = "Kamera kapalı";
        }

        // Her tick'te kameradan bir kare alınır, yüzler bulunup tanınır ve ekrana çizilir.
        private void cameraTimer_Tick(object sender, EventArgs e)
        {
            Mat? frame = camera.ReadFrame();
            if (frame == null)
                return;

            lastFrame?.Dispose();
            lastFrame = frame;
            ProcessAndShow(frame);
        }

        // ---------- Resimden tanıma ----------

        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Tanınacak resmi seç",
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            // Resim incelenirken kamera görüntüsü üstüne yazmasın.
            if (camera.IsRunning)
                StopCamera();

            using Mat? image = TryReadImage(dialog.FileName);
            if (image == null)
            {
                MessageBox.Show("Resim açılamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ProcessAndShow(image);
        }

        // ---------- Örnek ekleme ----------

        // Seçilen fotoğraflardaki yüzleri, yazılan kişi adıyla kaydeder.
        private void btnAddPhotos_Click(object sender, EventArgs e)
        {
            string? person = GetPersonName();
            if (person == null)
                return;

            using var dialog = new OpenFileDialog
            {
                Title = person + " için fotoğrafları seç",
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var (added, skipped) = AddPhotos(person, dialog.FileNames);
            FinishAdding($"{person}: {added} örnek eklendi", skipped);
        }

        // Seçilen klasördeki her alt klasörü bir kişi sayar (klasör adı = kişi adı).
        private void btnAddFolder_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Her kişi için bir alt klasör içeren klasörü seç (ör. yuzler\\Ali, yuzler\\Ayse)"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string[] personFolders = Directory.GetDirectories(dialog.SelectedPath);
            if (personFolders.Length == 0)
            {
                MessageBox.Show("Seçilen klasörde alt klasör yok. Her kişi için ayrı bir klasör açın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalAdded = 0;
            var skipped = new List<string>();
            foreach (string folder in personFolders)
            {
                string person = FaceDataStore.CleanName(Path.GetFileName(folder));
                if (person.Length == 0)
                    continue;

                string[] files = Directory.GetFiles(folder)
                    .Where(IsImageFile)
                    .ToArray();
                var (added, sk) = AddPhotos(person, files);
                totalAdded += added;
                skipped.AddRange(sk);
            }

            FinishAdding($"{personFolders.Length} klasörden {totalAdded} örnek eklendi", skipped);
        }

        // Kameradaki o anki en büyük yüzü örnek olarak kaydeder.
        private void btnAddFromCamera_Click(object sender, EventArgs e)
        {
            if (detector == null || lastFrame == null)
                return;

            string? person = GetPersonName();
            if (person == null)
                return;

            using Mat? prepared = detector.FindFaceForSample(lastFrame, out _);
            if (prepared == null)
            {
                lblStatus.Text = "Kamerada yüz bulunamadı, örnek eklenmedi.";
                return;
            }

            store.AddSample(person, prepared);
            RetrainAndRefresh();
            lblStatus.Text = $"{person}: kameradan 1 örnek eklendi ({store.CountSamples(person)} örnek)";
        }

        // Fotoğrafları tek tek açar, en büyük yüzü kesip kaydeder.
        // Yüz bulunamayan ya da açılamayan dosyaların adını döner.
        private (int added, List<string> skipped) AddPhotos(string person, IEnumerable<string> files)
        {
            int added = 0;
            var skipped = new List<string>();
            if (detector == null)
                return (added, skipped);

            Cursor = Cursors.WaitCursor;
            try
            {
                foreach (string file in files)
                {
                    using Mat? image = TryReadImage(file);
                    // Yüz düz bulunamazsa resim döndürülerek tekrar aranır (eğik baş için).
                    using Mat? prepared = image == null ? null : detector.FindFaceForSample(image, out _);
                    if (prepared == null)
                    {
                        skipped.Add(Path.GetFileName(file));
                        continue;
                    }

                    store.AddSample(person, prepared);
                    added++;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            return (added, skipped);
        }

        private void FinishAdding(string message, List<string> skipped)
        {
            RetrainAndRefresh();
            lblStatus.Text = message;

            if (skipped.Count > 0)
            {
                MessageBox.Show("Şu dosyalarda yüz bulunamadı ya da dosya açılamadı, atlandı:\n\n" +
                    string.Join("\n", skipped.Take(20)) + (skipped.Count > 20 ? "\n..." : ""),
                    "Atlanan dosyalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Metin kutusundaki adı döner; boşsa uyarır ve null döner.
        private string? GetPersonName()
        {
            string person = FaceDataStore.CleanName(txtPersonName.Text);
            if (person.Length == 0)
            {
                MessageBox.Show("Önce kişinin adını yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPersonName.Focus();
                return null;
            }
            return person;
        }

        // Örnekler değişince model yeniden eğitilir ve kişi listesi güncellenir.
        private void RetrainAndRefresh()
        {
            try
            {
                recognizer.Train(store);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lstPeople.Items.Clear();
            foreach (string person in store.GetPeople())
                lstPeople.Items.Add($"{person} ({store.CountSamples(person)} örnek)");

            lblModel.Text = recognizer.IsTrained
                ? $"Model: {recognizer.PeopleCount} kişi ile eğitildi"
                : "Model: henüz örnek yok";
        }

        // ---------- Algılama, tanıma ve çizim ----------

        // Görüntüdeki yüzleri bulur, model eğitildiyse tanır, sonucu PictureBox'ta gösterir.
        private void ProcessAndShow(Mat image)
        {
            if (detector == null)
                return;

            Rect[] faces = detector.Detect(image);
            var results = new List<(Rect face, string text, Color color)>();

            foreach (Rect face in faces)
            {
                if (!recognizer.IsTrained)
                {
                    results.Add((face, "", Color.LimeGreen));
                    continue;
                }

                using Mat prepared = FaceDetector.ExtractFace(image, face);
                RecognitionResult r = recognizer.Predict(prepared);
                string name = r.Name ?? "Bilinmiyor";
                Color color = r.Name != null ? Color.LimeGreen : Color.Red;
                results.Add((face, $"{name} ({r.Distance:0.0})", color));
            }

            ShowImage(image, results);

            if (faces.Length == 0)
                lblStatus.Text = "Yüz bulunamadı";
            else if (!recognizer.IsTrained)
                lblStatus.Text = $"{faces.Length} yüz bulundu (tanıma için önce örnek ekleyin)";
            else
                lblStatus.Text = $"{faces.Length} yüz: " + string.Join(", ", results.Select(x => x.text)) +
                    $"   |   Güven skoru = LBPH uzaklığı, düşük = daha emin, eşik {recognizer.Threshold}";
        }

        // Dikdörtgen ve isimleri GDI+ ile çiziyoruz; OpenCV'nin PutText'i Türkçe harfleri (ş, ğ, ı) yazamıyor.
        private void ShowImage(Mat image, List<(Rect face, string text, Color color)> results)
        {
            Bitmap bmp = BitmapConverter.ToBitmap(image);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                float fontSize = Math.Max(12, bmp.Width / 50f);
                using var font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                foreach (var (face, text, color) in results)
                {
                    using var pen = new Pen(color, Math.Max(2, bmp.Width / 300f));
                    g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);

                    if (text.Length == 0)
                        continue;

                    SizeF size = g.MeasureString(text, font);
                    float y = Math.Max(0, face.Y - size.Height);
                    using var back = new SolidBrush(color);
                    g.FillRectangle(back, face.X, y, size.Width, size.Height);
                    g.DrawString(text, font, Brushes.Black, face.X, y);
                }
            }

            // Eski resmi bellekten bırakmadan yenisini koyarsak bellek sürekli artar.
            Image? old = picView.Image;
            picView.Image = bmp;
            old?.Dispose();
        }

        // ---------- Yardımcılar ----------

        private static Mat? TryReadImage(string path)
        {
            try
            {
                Mat image = FaceDataStore.ReadImage(path);
                if (!image.Empty())
                    return image;
                image.Dispose();
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (OpenCVException) { }
            return null;
        }

        private static bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext is ".jpg" or ".jpeg" or ".png" or ".bmp";
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            cameraTimer.Stop();
            camera.Dispose();
            lastFrame?.Dispose();
            recognizer.Dispose();
            detector?.Dispose();
        }
    }
}
