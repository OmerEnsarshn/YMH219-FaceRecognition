namespace YMH219.FaceRecognition;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Panel controlPanel = null!;
    private Button selectImageButton = null!;
    private Button startCameraButton = null!;
    private Button stopCameraButton = null!;
    private ComboBox labelComboBox = null!;
    private Label labelCaption = null!;
    private Label statusLabel = null!;
    private Label faceCountLabel = null!;
    private PictureBox previewBox = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        controlPanel = new Panel();
        selectImageButton = new Button();
        startCameraButton = new Button();
        stopCameraButton = new Button();
        labelComboBox = new ComboBox();
        labelCaption = new Label();
        statusLabel = new Label();
        faceCountLabel = new Label();
        previewBox = new PictureBox();
        headerPanel.SuspendLayout();
        controlPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)previewBox).BeginInit();
        SuspendLayout();
        headerPanel.BackColor = Color.FromArgb(24, 36, 64);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 82;
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(24, 12);
        titleLabel.Text = "OpenCV Yüz Algılama";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(190, 205, 230);
        subtitleLabel.Location = new Point(27, 52);
        subtitleLabel.Text = "Yerel görüntüler üzerinde yüz işaretleme ve etiketleme demonstrasyonu";
        controlPanel.BackColor = Color.FromArgb(241, 245, 249);
        controlPanel.Controls.Add(selectImageButton);
        controlPanel.Controls.Add(startCameraButton);
        controlPanel.Controls.Add(stopCameraButton);
        controlPanel.Controls.Add(labelCaption);
        controlPanel.Controls.Add(labelComboBox);
        controlPanel.Controls.Add(faceCountLabel);
        controlPanel.Controls.Add(statusLabel);
        controlPanel.Dock = DockStyle.Bottom;
        controlPanel.Height = 106;
        selectImageButton.Location = new Point(24, 17);
        selectImageButton.Size = new Size(142, 34);
        selectImageButton.Text = "Görüntü Seç";
        selectImageButton.Click += SelectImageButton_Click;
        startCameraButton.Location = new Point(176, 17);
        startCameraButton.Size = new Size(142, 34);
        startCameraButton.Text = "Kamerayı Başlat";
        startCameraButton.Click += StartCameraButton_Click;
        stopCameraButton.Enabled = false;
        stopCameraButton.Location = new Point(328, 17);
        stopCameraButton.Size = new Size(142, 34);
        stopCameraButton.Text = "Kamerayı Durdur";
        stopCameraButton.Click += StopCameraButton_Click;
        labelCaption.AutoSize = true;
        labelCaption.Location = new Point(500, 27);
        labelCaption.Text = "Yerel etiket:";
        labelComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        labelComboBox.Items.AddRange(new object[] { "Gönüllü 1", "Gönüllü 2" });
        labelComboBox.Location = new Point(580, 23);
        labelComboBox.Size = new Size(140, 28);
        faceCountLabel.AutoSize = true;
        faceCountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        faceCountLabel.Location = new Point(24, 66);
        faceCountLabel.Text = "Algılanan yüz: 0";
        statusLabel.AutoEllipsis = true;
        statusLabel.AutoSize = false;
        statusLabel.Location = new Point(165, 66);
        statusLabel.Size = new Size(555, 24);
        statusLabel.Text = "● Başlatılıyor...";
        previewBox.BackColor = Color.FromArgb(226, 232, 240);
        previewBox.Dock = DockStyle.Fill;
        previewBox.SizeMode = PictureBoxSizeMode.Zoom;
        previewBox.TabStop = false;
        BackColor = Color.FromArgb(226, 232, 240);
        ClientSize = new Size(760, 520);
        Controls.Add(previewBox);
        Controls.Add(controlPanel);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - OpenCV Yüz Tanıma";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        controlPanel.ResumeLayout(false);
        controlPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)previewBox).EndInit();
        ResumeLayout(false);
    }
}
