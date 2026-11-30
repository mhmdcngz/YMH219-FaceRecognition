using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Kamerayı açıp kapatan ve tek tek kare okuyan sınıf.
    public class CameraService : IDisposable
    {
        private VideoCapture? capture;

        public bool IsRunning => capture != null && capture.IsOpened();

        // Kamerayı açar. Açılamazsa false döner.
        public bool Start(int cameraIndex = 0)
        {
            Stop();
            // DSHOW: Windows'ta kameranın hızlı açılması için DirectShow kullanılır.
            capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!capture.IsOpened())
            {
                Stop();
                return false;
            }
            return true;
        }

        // Kameradan bir kare okur. Kare yoksa null döner.
        public Mat? ReadFrame()
        {
            if (!IsRunning)
                return null;

            var frame = new Mat();
            if (!capture!.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                return null;
            }
            return frame;
        }

        public void Stop()
        {
            capture?.Release();
            capture?.Dispose();
            capture = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
