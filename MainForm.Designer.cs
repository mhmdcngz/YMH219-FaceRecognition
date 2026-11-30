namespace YMH219_FaceRecognition
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picView = new PictureBox();
            panelRight = new FlowLayoutPanel();
            btnStartCamera = new Button();
            btnStopCamera = new Button();
            btnOpenImage = new Button();
            lblPerson = new Label();
            txtPersonName = new TextBox();
            btnAddPhotos = new Button();
            btnAddFolder = new Button();
            btnAddFromCamera = new Button();
            lblModel = new Label();
            lstPeople = new ListBox();
            lblStatus = new Label();
            cameraTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picView).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();
            //
            // picView
            //
            picView.BackColor = Color.Black;
            picView.Dock = DockStyle.Fill;
            picView.Name = "picView";
            picView.SizeMode = PictureBoxSizeMode.Zoom;
            picView.TabStop = false;
            //
            // panelRight
            //
            panelRight.Controls.Add(btnStartCamera);
            panelRight.Controls.Add(btnStopCamera);
            panelRight.Controls.Add(btnOpenImage);
            panelRight.Controls.Add(lblPerson);
            panelRight.Controls.Add(txtPersonName);
            panelRight.Controls.Add(btnAddPhotos);
            panelRight.Controls.Add(btnAddFolder);
            panelRight.Controls.Add(btnAddFromCamera);
            panelRight.Controls.Add(lblModel);
            panelRight.Controls.Add(lstPeople);
            panelRight.Dock = DockStyle.Right;
            panelRight.FlowDirection = FlowDirection.TopDown;
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(10);
            panelRight.Width = 220;
            panelRight.WrapContents = false;
            //
            // btnStartCamera
            //
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new Size(190, 36);
            btnStartCamera.Text = "Kamerayı Başlat";
            btnStartCamera.UseVisualStyleBackColor = true;
            btnStartCamera.Click += btnStartCamera_Click;
            //
            // btnStopCamera
            //
            btnStopCamera.Enabled = false;
            btnStopCamera.Name = "btnStopCamera";
            btnStopCamera.Size = new Size(190, 36);
            btnStopCamera.Text = "Kamerayı Durdur";
            btnStopCamera.UseVisualStyleBackColor = true;
            btnStopCamera.Click += btnStopCamera_Click;
            //
            // btnOpenImage
            //
            btnOpenImage.Name = "btnOpenImage";
            btnOpenImage.Size = new Size(190, 36);
            btnOpenImage.Text = "Resim Aç (Tanı)";
            btnOpenImage.UseVisualStyleBackColor = true;
            btnOpenImage.Click += btnOpenImage_Click;
            //
            // lblPerson
            //
            lblPerson.AutoSize = true;
            lblPerson.Margin = new Padding(3, 18, 3, 3);
            lblPerson.Name = "lblPerson";
            lblPerson.Text = "Kişi adı:";
            //
            // txtPersonName
            //
            txtPersonName.Name = "txtPersonName";
            txtPersonName.Size = new Size(190, 23);
            //
            // btnAddPhotos
            //
            btnAddPhotos.Name = "btnAddPhotos";
            btnAddPhotos.Size = new Size(190, 36);
            btnAddPhotos.Text = "Fotoğraflardan Ekle";
            btnAddPhotos.UseVisualStyleBackColor = true;
            btnAddPhotos.Click += btnAddPhotos_Click;
            //
            // btnAddFolder
            //
            btnAddFolder.Name = "btnAddFolder";
            btnAddFolder.Size = new Size(190, 36);
            btnAddFolder.Text = "Klasörden Ekle";
            btnAddFolder.UseVisualStyleBackColor = true;
            btnAddFolder.Click += btnAddFolder_Click;
            //
            // btnAddFromCamera
            //
            btnAddFromCamera.Enabled = false;
            btnAddFromCamera.Name = "btnAddFromCamera";
            btnAddFromCamera.Size = new Size(190, 36);
            btnAddFromCamera.Text = "Kameradan Ekle";
            btnAddFromCamera.UseVisualStyleBackColor = true;
            btnAddFromCamera.Click += btnAddFromCamera_Click;
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Margin = new Padding(3, 18, 3, 3);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model: henüz örnek yok";
            //
            // lstPeople
            //
            lstPeople.IntegralHeight = false;
            lstPeople.Name = "lstPeople";
            lstPeople.Size = new Size(190, 150);
            lstPeople.TabStop = false;
            //
            // lblStatus
            //
            lblStatus.BorderStyle = BorderStyle.Fixed3D;
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(4, 0, 0, 0);
            lblStatus.Height = 26;
            lblStatus.Text = "Hazır";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cameraTimer
            //
            cameraTimer.Interval = 33;
            cameraTimer.Tick += cameraTimer_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Controls.Add(picView);
            Controls.Add(panelRight);
            Controls.Add(lblStatus);
            MinimumSize = new Size(800, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yüz Tanıma - Muhammed Cengiz";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)picView).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picView;
        private FlowLayoutPanel panelRight;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnOpenImage;
        private Label lblPerson;
        private TextBox txtPersonName;
        private Button btnAddPhotos;
        private Button btnAddFolder;
        private Button btnAddFromCamera;
        private Label lblModel;
        private ListBox lstPeople;
        private Label lblStatus;
        private System.Windows.Forms.Timer cameraTimer;
    }
}
