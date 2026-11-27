using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219.FaceRecognition;

public partial class Form1 : Form
{
    private readonly string cascadePath = Path.Combine(AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
    private CascadeClassifier? faceDetector;
    private VideoCapture? camera;
    private readonly System.Windows.Forms.Timer cameraTimer = new() { Interval = 33 };
    private Bitmap? displayedImage;

    public Form1()
    {
        InitializeComponent();
        cameraTimer.Tick += CameraTimer_Tick;
        FormClosing += Form1_FormClosing;
        labelComboBox.SelectedIndex = 0;
        LoadDetector();
    }

    private void LoadDetector()
    {
        try
        {
            if (!File.Exists(cascadePath))
            {
                SetStatus("Model dosyası bulunamadı. Models klasörünü kontrol edin.", Color.Firebrick);
                return;
            }

            faceDetector = new CascadeClassifier(cascadePath);
            if (faceDetector.Empty())
            {
                faceDetector.Dispose();
                faceDetector = null;
                SetStatus("Yüz algılama modeli yüklenemedi.", Color.Firebrick);
                return;
            }

            SetStatus("Hazır - kamera başlatabilir veya görüntü seçebilirsiniz.", Color.SeaGreen);
        }
        catch (Exception exception)
        {
            SetStatus($"Model yükleme hatası: {exception.Message}", Color.Firebrick);
        }
    }

    private void StartCameraButton_Click(object? sender, EventArgs e)
    {
        if (faceDetector is null)
        {
            SetStatus("Kamera başlatılamadı: yüz modeli hazır değil.", Color.Firebrick);
            return;
        }

        try
        {
            camera?.Dispose();
            camera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
            if (!camera.IsOpened())
            {
                camera.Dispose();
                camera = null;
                SetStatus("Kamera açılamadı. Kamera bağlantısını ve izinlerini kontrol edin.", Color.Firebrick);
                return;
            }

            cameraTimer.Start();
            startCameraButton.Enabled = false;
            stopCameraButton.Enabled = true;
            SetStatus("Kamera aktif - yerel yüz algılama yapılıyor.", Color.SeaGreen);
        }
        catch (Exception exception)
        {
            camera?.Dispose();
            camera = null;
            SetStatus($"Kamera hatası: {exception.Message}", Color.Firebrick);
        }
    }

    private void StopCameraButton_Click(object? sender, EventArgs e) => StopCamera("Kamera durduruldu.");

    private void StopCamera(string message)
    {
        cameraTimer.Stop();
        camera?.Release();
        camera?.Dispose();
        camera = null;
        startCameraButton.Enabled = true;
        stopCameraButton.Enabled = false;
        SetStatus(message, Color.DarkSlateBlue);
    }

    private void CameraTimer_Tick(object? sender, EventArgs e)
    {
        if (camera is null || !camera.IsOpened()) return;

        using var frame = new Mat();
        if (camera.Read(frame) && !frame.Empty()) ProcessFrame(frame);
    }

    private void SelectImageButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Yüz algılama görüntüsü seç",
            Filter = "Görüntüler|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var image = Cv2.ImRead(dialog.FileName, ImreadModes.Color);
            if (image.Empty())
            {
                SetStatus("Seçilen görüntü okunamadı.", Color.Firebrick);
                return;
            }

            StopCamera("Görüntü seçildi - kamera durduruldu.");
            ProcessFrame(image);
        }
        catch (Exception exception)
        {
            SetStatus($"Görüntü işleme hatası: {exception.Message}", Color.Firebrick);
        }
    }

    private void ProcessFrame(Mat frame)
    {
        if (faceDetector is null) return;

        using var gray = new Mat();
        using var output = frame.Clone();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);

        var faces = faceDetector.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
        var label = labelComboBox.SelectedItem?.ToString() ?? "Gönüllü 1";

        foreach (var face in faces)
        {
            Cv2.Rectangle(output, face, Scalar.LimeGreen, 3);
            Cv2.PutText(output, $"{label} (yerel demo)", new OpenCvSharp.Point(face.X, Math.Max(face.Y - 10, 24)), HersheyFonts.HersheySimplex, 0.7, Scalar.LimeGreen, 2);
        }

        ShowImage(output);
        faceCountLabel.Text = $"Algılanan yüz: {faces.Length}";
        SetStatus(faces.Length == 0 ? "Yüz algılanmadı. Görüntü açısını değiştirin." : $"{faces.Length} yüz algılandı - etiket: {label}", faces.Length == 0 ? Color.DarkGoldenrod : Color.SeaGreen);
    }

    private void ShowImage(Mat image)
    {
        var bitmap = BitmapConverter.ToBitmap(image);
        var oldImage = displayedImage;
        displayedImage = bitmap;
        previewBox.Image = displayedImage;
        oldImage?.Dispose();
    }

    private void SetStatus(string message, Color color)
    {
        statusLabel.Text = $"● {message}";
        statusLabel.ForeColor = color;
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCamera("Uygulama kapatıldı.");
        faceDetector?.Dispose();
        displayedImage?.Dispose();
    }
}
